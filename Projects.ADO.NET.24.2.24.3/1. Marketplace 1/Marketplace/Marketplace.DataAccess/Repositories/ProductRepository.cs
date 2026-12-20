using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;

namespace Marketplace.DataAccess.Repositories;

public class ProductRepository : IProductRepository
{
    public IEnumerable<ProductCategoryDto> GetAllCategories()
    {
        using var db = new Session();
        return db.Query<ProductCategoryDto>("""SELECT "Id","Name" FROM "Categories" ORDER BY "Name" """, new { },
            r => new ProductCategoryDto { Id=r.GetInt32(0), Name=r.GetString(1) });
    }

    public ProductCategoryDto CreateCategory(ProductCategoryDto category)
    {
        using var db = new Session();
        category.Id = db.Scalar("""INSERT INTO "Categories" ("Name") VALUES (@Name) RETURNING "Id" """, new { category.Name });
        return category;
    }

    public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
    {
        using var db = new Session();
        if (db.Run("""UPDATE "Categories" SET "Name"=@Name WHERE "Id"=@Id""", category) == 0)
            throw new InvalidOperationException("Категория не найдена.");
        return category;
    }

    public IEnumerable<ProductDto> GetAllProducts() => Load(0,0);
    public IEnumerable<ProductDto> GetProductsByCategory(int categoryId) => Load(0,categoryId);
    public ProductDto? GetProductById(int productId) => Load(productId,0).SingleOrDefault();

    private sealed class ProductRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
    }

    private static List<ProductDto> Load(int id, int category)
    {
        using var db = new Session();
        var rows = db.Query<ProductRow>("""
            SELECT p."Id",p."Name",p."Description",p."CategoryId",c."Name" AS "CategoryName"
            FROM "Products" p JOIN "Categories" c ON p."CategoryId"=c."Id"
            WHERE (@id=0 OR p."Id"=@id) AND (@category=0 OR p."CategoryId"=@category)
            ORDER BY p."Id"
            """, new { id, category },
            r => new ProductRow { Id=r.GetInt32(0), Name=r.GetString(1), Description=r.GetString(2), CategoryId=r.GetInt32(3), CategoryName=r.GetString(4) });
        if (rows.Count == 0) return [];
        var args = new { ids = rows.Select(p => p.Id).ToArray() };
        var prices = db.Query<ProductPriceDto>("""
            SELECT "Id","ProductId","Price","Date"::timestamp AS "Date"
            FROM "ProductPrices" WHERE "ProductId"=ANY(@ids)
            """, args,
            r => new ProductPriceDto { Id=r.GetInt32(0), ProductId=r.GetInt32(1), Price=r.GetDecimal(2), Date=r.GetDateTime(3) }).ToLookup(p => p.ProductId);
        var counts = db.Query<ProductCountDto>("""
            SELECT "Id","ProductId","Count","Date","ChangeReason"
            FROM "ProductCounts" WHERE "ProductId"=ANY(@ids)
            """, args,
            r => new ProductCountDto { Id=r.GetInt32(0), ProductId=r.GetInt32(1), Count=r.GetInt32(2), Date=r.GetDateTime(3), ChangeReason=r.GetString(4) }).ToLookup(p => p.ProductId);
        return rows.Select(r => new ProductDto
        {
            Id=r.Id, Name=r.Name, Description=r.Description,
            Category=new() { Id=r.CategoryId, Name=r.CategoryName },
            Prices=prices[r.Id], Counts=counts[r.Id]
        }).ToList();
    }

    public int CreateProduct(ProductDto product) => Save(product, true);
    public bool UpdateProduct(ProductDto product) => Save(product, false) != 0;

    private static int Save(ProductDto p, bool create)
    {
        using var db = new Session(true);
        var args = new { p.Name, p.Description, CategoryId=p.Category.Id, p.Id };
        int id = p.Id;
        if (create)
            id = db.Scalar("""
                INSERT INTO "Products" ("Name","Description","CategoryId")
                VALUES (@Name,@Description,@CategoryId) RETURNING "Id"
                """, args);
        else
        {
            db.LockProduct(id);
            if (p.ExpectedStockId.HasValue && p.ExpectedStockId != db.Scalar("""
                SELECT "Id" FROM "ProductCounts" WHERE "ProductId"=@id ORDER BY "Date" DESC,"Id" DESC LIMIT 1
                """, new { id }))
                throw new InvalidOperationException("Остаток изменился. Обновите данные товара.");
            db.Run("""
                UPDATE "Products" SET "Name"=@Name,"Description"=@Description,"CategoryId"=@CategoryId WHERE "Id"=@Id
                """, args);
        }
        foreach (var price in p.Prices) db.Price(id,price.Price);
        foreach (var count in p.Counts) db.Stock(id,count.Count,count.ChangeReason);
        db.Commit();
        return id;
    }

    public bool DeleteProduct(int productId)
    {
        using var db = new Session(true);
        db.LockProduct(productId);
        var removed = db.Run("""
            DELETE FROM "Products" WHERE "Id"=@productId
            AND NOT EXISTS (SELECT FROM "OrderProducts" WHERE "ProductId"=@productId)
            """, new { productId }) == 1;
        db.Commit();
        return removed;
    }

    public bool AddProductPrice(ProductPriceDto price)
    {
        using var db = new Session(true);
        db.LockProduct(price.ProductId);
        db.Price(price.ProductId,price.Price);
        db.Commit();
        return true;
    }

    public bool AddProductCount(ProductCountDto count)
    {
        using var db = new Session(true);
        db.LockProduct(count.ProductId);
        db.Stock(count.ProductId,count.Count,count.ChangeReason);
        db.Commit();
        return true;
    }
}
