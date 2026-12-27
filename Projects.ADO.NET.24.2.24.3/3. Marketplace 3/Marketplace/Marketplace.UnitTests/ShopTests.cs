using Marketplace.Business.Services;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Dapper.Repositories;

namespace Marketplace.UnitTests;

[TestFixture]
public class ShopTests : DatabaseTests
{
    readonly ClientService clients = new(new ClientRepositoryDapper());
    readonly ProductService catalog = new(new ProductRepositoryDapper());
    readonly OrderService orders = new(new OrderRepositoryDapper());
    int client, other;

    [OneTimeSetUp]
    public void Start()
    {
        var count = catalog.GetAllProducts().Count();
        Marketplace.DataAccess.Dapper.Database.Initialize();
        Assert.That(catalog.GetAllProducts().Count(), Is.EqualTo(count));
        client = clients.GetByLogin("demo")!.Id;
        other = clients.GetByLogin("guest")!.Id;
    }

    int Add(int qty = 5, decimal price = 350m, int skip = 0) => catalog.CreateProduct(new Product
    {
        Name = "Test " + Guid.NewGuid().ToString("N")[..8], Description="Тест",
        Category = catalog.GetAllCategories().Skip(skip).First(),
        Prices = [new() { Price=price }],
        Counts = [new() { Count=qty, ChangeReason="Поставка" }]
    });

    static OrderProductDto Line(int id,int qty=1) => new() { ProductId=id, Count=qty, Price=350m };
    Product Get(int id) => catalog.GetProductById(id)!;

    [Test]
    public void RegisterAndUpdate()
    {
        string login=Guid.NewGuid().ToString("N");
        Assert.That(clients.GetByLogin(login),Is.Null);
        int id = clients.Create(new Client {Login=login,FirstName="Олег",LastName="Котов",Address="Город"});
        var c=clients.GetById(id)!;
        c.Address="Парк";
        Assert.That(clients.Update(c),Is.True);
        Assert.That(clients.GetByLogin(login)!.Address,Is.EqualTo("Парк"));
        Assert.That(clients.GetAll().Any(x=>x.Id==id),Is.True);
        Assert.That(clients.Delete(id),Is.True);
        Assert.That(clients.GetById(id),Is.Null);
    }

    [Test]
    public void FilterAndLatestValues()
    {
        int a=Add(), b=Add(9,729m,1);
        catalog.AddProductPrice(a,400);
        catalog.AddProductCount(a,2,"Проверка");
        var p=Get(a);
        Assert.That(p.CurrentPrice,Is.EqualTo(400));
        Assert.That(p.Stock,Is.EqualTo(2));
        Assert.That(Get(b).Stock,Is.EqualTo(9));
        Assert.That(catalog.GetProductsByCategory(p.Category.Id).Select(x=>x.Id),Does.Not.Contain(b));
    }

    [Test]
    public void AdminSaveIsAtomic()
    {
        var p = Get(Add());
        p.ExpectedStockId = p.LastCount!.Id;
        p.Name="Новая модель";
        p.Prices=[new() { Price=429.99m }];
        p.Counts=[new() { Count=4, ChangeReason="Коррекция" }];
        Assert.That(catalog.UpdateProduct(p),Is.True);
        Assert.That(Get(p.Id).CurrentPrice,Is.EqualTo(429.99m));
        Assert.That(Get(p.Id).Stock,Is.EqualTo(4));
        Assert.Throws<InvalidOperationException>(()=>catalog.UpdateProduct(p));
        Assert.That(catalog.DeleteProduct(p.Id),Is.True);
        Assert.That(catalog.GetProductById(p.Id),Is.Null);
    }

    [Test]
    public void TwoItemsAndStatusHistory()
    {
        int p=Add(), id=orders.Checkout(client,[Line(p,2)]);
        catalog.AddProductPrice(p,400);
        var order=orders.Details(client,id);
        Assert.That(order.Client.Login,Is.EqualTo("demo"));
        Assert.That(order.TotalCost,Is.EqualTo(700m));
        Assert.That(order.Products.Single().Price,Is.EqualTo(350m));
        Assert.That(Get(p).Stock,Is.EqualTo(3));
        Assert.That(catalog.DeleteProduct(p),Is.False);
        Assert.Throws<InvalidOperationException>(()=>orders.Details(other,id));
        Assert.That(orders.Mine(other).Any(o=>o.Id==id),Is.False);
        orders.Advance(id,OrderStatusEnum.Created);
        Assert.Throws<InvalidOperationException>(()=>orders.Advance(id,OrderStatusEnum.Created));
        orders.Advance(id,OrderStatusEnum.ProcessingSubmitted);
        Assert.That(orders.All().Single(o=>o.Id==id).Status.Select(s=>s.Status),
            Is.EqualTo(new[]{OrderStatusEnum.Created,OrderStatusEnum.ProcessingSubmitted,OrderStatusEnum.Approved}));
    }

    [Test]
    public void RollbackOnSecondItem()
    {
        int a=Add(), b=Add(0), before=orders.Mine(client).Count();
        Assert.Throws<InvalidOperationException>(()=>orders.Checkout(client,[Line(a),Line(b)]));
        Assert.That(Get(a).Stock,Is.EqualTo(5));
        Assert.That(orders.Mine(client).Count(),Is.EqualTo(before));
    }

    [Test]
    public void ChangedPriceNeedsConfirmation()
    {
        int p=Add();
        catalog.AddProductPrice(p,351m);
        Assert.Throws<InvalidOperationException>(()=>orders.Checkout(client,[Line(p)]));
        Assert.That(Get(p).Stock,Is.EqualTo(5));
    }

    [Test]
    public async Task LastItemCanOnlyBeSoldOnce()
    {
        int p=Add(1);
        var gate=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<bool> Buy(int buyer)
        {
            await gate.Task;
            try { orders.Checkout(buyer,[Line(p)]); return true; }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Недостаточно")) { return false; }
        }
        var a=Buy(client);
        var b=Buy(other);
        gate.SetResult();
        var results=await Task.WhenAll(a,b);
        Assert.That(results.Count(ok=>ok),Is.EqualTo(1));
        Assert.That(Get(p).Stock,Is.Zero);
    }
}

public class ValidationTests
{
    [TestCase(0)]
    [TestCase(-1)]
    public void RejectInvalidQuantity(int qty)
    {
        var service = new OrderService(new OrderRepositoryDapper());
        Assert.Throws<ArgumentException>(()=>service.Checkout(1,[new() { ProductId=1,Price=1,Count=qty }]));
    }

    [Test]
    public void EmptyCart()
    {
        var service = new OrderService(new OrderRepositoryDapper());
        Assert.Throws<ArgumentException>(()=>service.Checkout(1,[]));
    }

    [Test]
    public void EmptyHistoryMeansUnavailable() => Assert.That(new Product().Available,Is.False);
}
