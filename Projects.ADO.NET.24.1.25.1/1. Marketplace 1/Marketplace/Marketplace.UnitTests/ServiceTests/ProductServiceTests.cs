using Marketplace.Business.Services;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using Marketplace.UnitTests.TestDoubles;

namespace Marketplace.UnitTests.ServiceTests;

public class ProductServiceTests
{
    private class FakeProductRepository : IProductRepository
    {
        public List<ProductDto> Items { get; } = new();

        public bool InOrders { get; set; }

        public bool SoftDeleted { get; private set; }

        public bool HardDeleted { get; private set; }

        public List<ProductPriceDto> AddedPrices { get; } = new();

        public IEnumerable<ProductCategoryDto> GetAllCategories() => new List<ProductCategoryDto>();

        public IEnumerable<ProductDto> GetAllProducts() => Items;

        public IEnumerable<ProductDto> GetProducts(ProductFilter filter) => Items;

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId) => Items;

        public ProductDto? GetProductById(int productId) => Items.FirstOrDefault(p => p.Id == productId);

        public int CreateProduct(ProductDto productDto)
        {
            productDto.Id = Items.Count + 1;
            Items.Add(productDto);
            return productDto.Id;
        }

        public bool UpdateProduct(ProductDto productDto) => true;

        public bool DeleteProduct(int productId) => HardDeleted = true;

        public bool SoftDeleteProduct(int productId) => SoftDeleted = true;

        public bool SetProductActive(int productId, bool isActive) => true;

        public bool IsProductInOrders(int productId) => InOrders;

        public bool SkuExists(string sku, int excludeProductId) =>
            Items.Any(p => p.Id != excludeProductId && string.Equals(p.Sku, sku, StringComparison.OrdinalIgnoreCase));

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            AddedPrices.Add(productPriceDto);
            return true;
        }

        public bool AddProductCount(ProductCountDto productCountDto) => true;
    }

    private static ProductService CreateService(FakeProductRepository repo, bool admin = true) =>
        new(repo, admin ? FakeAdminRepository.SignedInSession() : FakeAdminRepository.AnonymousSession());

    private static Product NewProduct(string sku = "PHONE-001") => new()
    {
        Name = "Смартфон",
        Sku = sku,
        Category = new ProductCategory { Id = 1, Name = "Телефоны" },
        Prices = new List<ProductPrice> { new() { Price = 1000m } },
        Counts = new List<ProductCount> { new() { Count = 10 } },
    };

    [Test]
    public void Create_ValidProduct_ReturnsId()
    {
        var service = CreateService(new FakeProductRepository());

        Assert.That(service.CreateProduct(NewProduct()), Is.EqualTo(1));
    }

    [Test]
    public void Create_DuplicateSku_Throws()
    {
        var service = CreateService(new FakeProductRepository());
        service.CreateProduct(NewProduct("ABC-1"));

        Assert.Throws<ServiceValidationException>(() => service.CreateProduct(NewProduct("abc-1")));
    }

    [Test]
    public void Create_InvalidSku_Throws()
    {
        var service = CreateService(new FakeProductRepository());

        Assert.Throws<ServiceValidationException>(() => service.CreateProduct(NewProduct("не латиница")));
    }

    [Test]
    public void Create_NegativeStock_Throws()
    {
        var service = CreateService(new FakeProductRepository());
        var product = NewProduct();
        product.Counts = new List<ProductCount> { new() { Count = -1 } };

        Assert.Throws<ServiceValidationException>(() => service.CreateProduct(product));
    }

    [Test]
    public void Create_ZeroPrice_Throws()
    {
        var service = CreateService(new FakeProductRepository());
        var product = NewProduct();
        product.Prices = new List<ProductPrice> { new() { Price = 0m } };

        Assert.Throws<ServiceValidationException>(() => service.CreateProduct(product));
    }

    [Test]
    public void Delete_ProductInOrders_OnlyDeactivates()
    {
        var repo = new FakeProductRepository { InOrders = true };
        var service = CreateService(repo);
        var id = service.CreateProduct(NewProduct());

        var result = service.DeleteProduct(id);

        Assert.That(result, Is.EqualTo(ProductDeleteResult.Deactivated));
        Assert.That(repo.SoftDeleted, Is.True);
        Assert.That(repo.HardDeleted, Is.False);
    }

    [Test]
    public void Delete_ProductNotInOrders_RemovesIt()
    {
        var repo = new FakeProductRepository();
        var service = CreateService(repo);
        var id = service.CreateProduct(NewProduct());

        Assert.That(service.DeleteProduct(id), Is.EqualTo(ProductDeleteResult.Deleted));
        Assert.That(repo.HardDeleted, Is.True);
    }

    [Test]
    public void Update_UnchangedPrice_DoesNotAddPriceHistory()
    {
        var repo = new FakeProductRepository();
        var service = CreateService(repo);
        var id = service.CreateProduct(NewProduct());
        repo.Items[0].Prices = new List<ProductPriceDto> { new() { Id = 1, ProductId = id, Price = 1000m, Date = DateTime.Now } };
        repo.AddedPrices.Clear();

        var update = NewProduct();
        update.Id = id;
        service.UpdateProduct(update);

        Assert.That(repo.AddedPrices, Is.Empty);
    }

    [Test]
    public void Create_WithoutAdminRights_Throws()
    {
        var service = CreateService(new FakeProductRepository(), admin: false);

        Assert.Throws<UnauthorizedAccessException>(() => service.CreateProduct(NewProduct()));
    }
}
