using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.DataContext;
using Marketplace.DataAcces.EF.Entities;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.DataAcces.EF.Repositories;

public class ProductRepositoryEF : IProductRepository
{
    public IEnumerable<ProductCategoryDto> GetAllCategories()
    {
        using var db = new MarketplaceContext();
        return db.Categories.OrderBy(c=>c.Name).Select(c=>new ProductCategoryDto { Id=c.Id,Name=c.Name }).ToList();
    }

    public ProductCategoryDto CreateCategory(ProductCategoryDto category)
    {
        using var db = new MarketplaceContext();
        var entity = new ProductCategory { Name=category.Name };
        db.Categories.Add(entity);
        db.SaveChanges();
        category.Id=entity.Id;
        return category;
    }

    public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
    {
        using var db = new MarketplaceContext();
        db.Categories.Single(c=>c.Id==category.Id).Name=category.Name;
        db.SaveChanges();
        return category;
    }

    public IEnumerable<ProductDto> GetAllProducts() => Load(0,0);
    public IEnumerable<ProductDto> GetProductsByCategory(int categoryId) => Load(0,categoryId);
    public ProductDto? GetProductById(int productId) => Load(productId,0).SingleOrDefault();

    private static List<ProductDto> Load(int id, int category)
    {
        using var db = new MarketplaceContext();
        var products = db.Products.AsNoTracking().Include(p=>p.Category)
            .Where(p=>(id==0 || p.Id==id) && (category==0 || p.CategoryId==category)).OrderBy(p=>p.Id).ToList();
        var ids = products.Select(p=>p.Id).ToArray();
        var prices = db.ProductPrices.AsNoTracking().Where(p=>ids.Contains(p.ProductId)).ToLookup(p=>p.ProductId);
        var counts = db.ProductCounts.AsNoTracking().Where(p=>ids.Contains(p.ProductId)).ToLookup(p=>p.ProductId);
        return products.Select(p=>new ProductDto
        {
            Id=p.Id, Name=p.Name, Description=p.Description,
            Category=new() { Id=p.CategoryId, Name=p.Category.Name },
            Prices=prices[p.Id].Select(x=>new ProductPriceDto { Id=x.Id, ProductId=p.Id, Price=x.Price, Date=x.Date.ToDateTime(TimeOnly.MinValue) }).ToList(),
            Counts=counts[p.Id].Select(x=>new ProductCountDto { Id=x.Id, ProductId=p.Id, Count=x.Count, Date=x.Date, ChangeReason=x.ChangeReason }).ToList()
        }).ToList();
    }

    internal static Product Lock(MarketplaceContext db,int id) =>
        db.Products.FromSqlInterpolated($"""SELECT * FROM "Products" WHERE "Id"={id} FOR UPDATE""")
            .AsEnumerable().SingleOrDefault() ?? throw new InvalidOperationException("Товар удалён.");

    public int CreateProduct(ProductDto product) => Save(product,true);
    public bool UpdateProduct(ProductDto product) => Save(product,false)!=0;

    static int Save(ProductDto p,bool create)
    {
        using var db = new MarketplaceContext();
        using var tx = db.Database.BeginTransaction();
        var product = create ? new Product() : Lock(db,p.Id);
        if (create) db.Products.Add(product);
        else if (p.ExpectedStockId.HasValue && p.ExpectedStockId != db.ProductCounts.Where(c=>c.ProductId==p.Id)
            .OrderByDescending(c=>c.Date).ThenByDescending(c=>c.Id).Select(c=>c.Id).FirstOrDefault())
            throw new InvalidOperationException("Остаток изменился. Обновите данные товара.");
        product.Name=p.Name;
        product.Description=p.Description;
        product.CategoryId=p.Category.Id;
        db.SaveChanges();
        foreach (var price in p.Prices)
            db.ProductPrices.Add(new ProductPrice { ProductId=product.Id,Price=price.Price,Date=DateOnly.FromDateTime(DateTime.UtcNow) });
        foreach (var count in p.Counts)
            db.ProductCounts.Add(new ProductCount { ProductId=product.Id,Count=count.Count,Date=DateTime.UtcNow,ChangeReason=count.ChangeReason });
        db.SaveChanges();
        tx.Commit();
        return product.Id;
    }

    public bool DeleteProduct(int productId)
    {
        using var db = new MarketplaceContext();
        using var tx = db.Database.BeginTransaction();
        var product = Lock(db,productId);
        if (db.OrderProducts.Any(x=>x.ProductId==productId)) return false;
        db.Products.Remove(product);
        db.SaveChanges();
        tx.Commit();
        return true;
    }

    public bool AddProductPrice(ProductPriceDto price)
    {
        using var db = new MarketplaceContext();
        using var tx = db.Database.BeginTransaction();
        Lock(db,price.ProductId);
        db.ProductPrices.Add(new ProductPrice { ProductId=price.ProductId,Price=price.Price,Date=DateOnly.FromDateTime(DateTime.UtcNow) });
        db.SaveChanges();
        tx.Commit();
        return true;
    }

    public bool AddProductCount(ProductCountDto count)
    {
        using var db = new MarketplaceContext();
        using var tx = db.Database.BeginTransaction();
        Lock(db,count.ProductId);
        db.ProductCounts.Add(new ProductCount { ProductId=count.ProductId,Count=count.Count,Date=DateTime.UtcNow,ChangeReason=count.ChangeReason });
        db.SaveChanges();
        tx.Commit();
        return true;
    }
}
