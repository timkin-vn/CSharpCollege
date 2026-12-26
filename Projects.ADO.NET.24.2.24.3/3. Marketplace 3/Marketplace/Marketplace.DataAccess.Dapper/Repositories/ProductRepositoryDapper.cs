using System.Data;
using Dapper;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using Marketplace.DataAccess.Dapper.Infrastructure;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class ProductRepositoryDapper : IProductRepository
    {
        public int CreateProduct(ProductDto product)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<int>("""
                insert into "Products" ("Name", "Sku", "Description", "CategoryId", "IsActive")
                values (@Name, @Sku, @Description, @CategoryId, @IsActive) returning "Id"
                """, Parameters(product));
        }

        public bool UpdateProduct(ProductDto product)
        {
            using var db = Db.Open();
            return db.Execute("""
                update "Products" set "Name" = @Name, "Sku" = @Sku, "Description" = @Description,
                    "CategoryId" = @CategoryId, "IsActive" = @IsActive, "UpdatedAt" = now()
                where "Id" = @Id and not "IsDeleted"
                """, Parameters(product)) > 0;
        }

        public bool DeleteProduct(int productId) => Execute("""
            delete from "Products" where "Id" = @productId
                and not exists (select 1 from "OrderProducts" where "ProductId" = @productId)
            """, new { productId });

        public bool SoftDeleteProduct(int productId) => Execute(
            """update "Products" set "IsDeleted" = true, "IsActive" = false, "UpdatedAt" = now() where "Id" = @productId""",
            new { productId });

        public bool SetProductActive(int productId, bool isActive) => Execute(
            """update "Products" set "IsActive" = @isActive, "UpdatedAt" = now() where "Id" = @productId""",
            new { productId, isActive });

        public bool IsProductInOrders(int productId)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<bool>(
                """select exists(select 1 from "OrderProducts" where "ProductId" = @productId)""", new { productId });
        }

        public bool SkuExists(string sku, int excludeProductId)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<bool>(
                """select exists(select 1 from "Products" where lower("Sku") = lower(@sku) and "Id" <> @excludeProductId)""",
                new { sku, excludeProductId });
        }

        public IEnumerable<ProductDto> GetAllProducts() => GetProducts(new ProductFilter());

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId) =>
            GetProducts(new ProductFilter { CategoryId = categoryId });

        public IEnumerable<ProductDto> GetProducts(ProductFilter filter)
        {
            var where = new List<string> { """not p."IsDeleted" """ };
            var parameters = new DynamicParameters();
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                where.Add("""
                    (strpos(lower(p."Name"), lower(@search)) > 0 or strpos(lower(p."Sku"), lower(@search)) > 0
                     or strpos(lower(p."Description"), lower(@search)) > 0)
                    """);
                parameters.Add("search", filter.Search);
            }

            if (filter.CategoryId != null)
            {
                where.Add("""p."CategoryId" = @categoryId""");
                parameters.Add("categoryId", filter.CategoryId.Value);
            }

            if (filter.IsActive != null)
            {
                where.Add("""p."IsActive" = @isActive""");
                parameters.Add("isActive", filter.IsActive.Value);
            }

            IEnumerable<ProductDto> result = Load(string.Join(" and ", where), parameters);
            if (filter.OnlyLowStock)
            {
                result = result.Where(p => Stock(p) <= filter.LowStockThreshold);
            }

            // Цена и остаток берутся из истории, поэтому сортировка выполняется в памяти.
            Func<ProductDto, IComparable> key = filter.SortBy switch
            {
                ProductSortField.Name => p => p.Name,
                ProductSortField.Sku => p => p.Sku,
                ProductSortField.Price => p => p.Prices.FirstOrDefault()?.Price ?? 0m,
                ProductSortField.Count => p => Stock(p),
                ProductSortField.CreatedAt => p => p.CreatedAt,
                _ => p => p.UpdatedAt,
            };
            return (filter.Descending ? result.OrderByDescending(key) : result.OrderBy(key)).ThenBy(p => p.Id).ToList();
        }

        public ProductDto? GetProductById(int productId) =>
            Load("""p."Id" = @productId""", new DynamicParameters(new { productId })).FirstOrDefault();

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            using var db = Db.Open();
            return db.Query<ProductCategoryDto>("""select "Id", "Name" from "Categories" order by "SortOrder", "Name" """).ToList();
        }

        public bool AddProductPrice(ProductPriceDto price) => Execute(
            """insert into "ProductPrices" ("ProductId", "Price", "Date") values (@ProductId, @Price, @day::date)""",
            new { price.ProductId, price.Price, day = price.Date.ToString("yyyy-MM-dd") });

        public bool AddProductCount(ProductCountDto count) => Execute("""
            insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
            values (@ProductId, @Count, @date, @reason)
            """, new { count.ProductId, count.Count, date = count.Date.ToUniversalTime(), reason = count.ChangeReason ?? string.Empty });

        private static object Parameters(ProductDto p) =>
            new { p.Id, p.Name, p.Sku, p.Description, CategoryId = p.Category.Id, p.IsActive };

        private static bool Execute(string sql, object parameters)
        {
            using var db = Db.Open();
            return db.Execute(sql, parameters) > 0;
        }

        private static int Stock(ProductDto p) => p.Counts.FirstOrDefault()?.Count ?? 0;

        // Товары с категорией; истории цен и остатков идут от свежих записей к старым.
        private static List<ProductDto> Load(string where, DynamicParameters parameters)
        {
            using var db = Db.Open();
            var products = db.Query<ProductDto, ProductCategoryDto, ProductDto>($"""
                select p."Id", p."Name", p."Sku", p."Description", p."IsActive", p."CreatedAt", p."UpdatedAt",
                    c."Id", c."Name"
                from "Products" p join "Categories" c on c."Id" = p."CategoryId"
                where {where}
                """, (p, c) =>
            {
                p.Category = c;
                p.CreatedAt = p.CreatedAt.ToLocalTime();
                p.UpdatedAt = p.UpdatedAt.ToLocalTime();
                return p;
            }, parameters, splitOn: "Id").ToList();

            var ids = new { ids = products.Select(p => p.Id).ToArray() };
            var prices = db.Query<ProductPriceDto>("""
                select "Id", "ProductId", "Price", "Date"::timestamp "Date" from "ProductPrices"
                where "ProductId" = any(@ids) order by "Date" desc, "Id" desc
                """, ids).ToLookup(x => x.ProductId);
            var counts = db.Query<ProductCountDto>("""
                select "Id", "ProductId", "Count", "Date", "ChangeReason" from "ProductCounts"
                where "ProductId" = any(@ids) order by "Date" desc, "Id" desc
                """, ids).ToList();
            counts.ForEach(x => x.Date = x.Date.ToLocalTime());

            foreach (var product in products)
            {
                product.Prices = prices[product.Id].ToList();
                product.Counts = counts.Where(x => x.ProductId == product.Id).ToList();
            }

            return products;
        }
    }
}
