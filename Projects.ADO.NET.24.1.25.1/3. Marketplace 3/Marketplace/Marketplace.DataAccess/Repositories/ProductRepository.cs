using Dapper;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;

namespace Marketplace.DataAccess.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private static NpgsqlConnection CreateConnection()
            => new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());

        public bool AddProductCount(ProductCountDto productCountDto)
        {
            const string sql = """
                insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
                values (@ProductId, @Count, @Date, @ChangeReason)
                """;

            using var connection = CreateConnection();
            return connection.Execute(sql, productCountDto) == 1;
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            const string sql = """
                insert into "ProductPrices" ("ProductId", "Price", "Date")
                values (@ProductId, @Price, @Date)
                """;

            using var connection = CreateConnection();
            return connection.Execute(sql, productPriceDto) == 1;
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            const string sql = """
                insert into "Categories" ("Name")
                values (@CategoryName)
                returning "Id"
                """;

            using var connection = CreateConnection();
            category.Id = connection.ExecuteScalar<int>(sql, category);
            return category;
        }

        public int CreateProduct(ProductDto productDto)
        {
            const string sql = """
                insert into "Products" ("Name", "Description", "CategoryId")
                values (@Name, @Description, @CategoryId)
                returning "Id"
                """;

            using var connection = CreateConnection();
            return connection.ExecuteScalar<int>(sql, new
            {
                productDto.Name,
                productDto.Description,
                CategoryId = productDto.Category.Id,
            });
        }

        public bool DeleteProduct(int productId)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                connection.Execute("""delete from "ProductPrices" where "ProductId" = @productId""",
                    new { productId }, transaction);
                connection.Execute("""delete from "ProductCounts" where "ProductId" = @productId""",
                    new { productId }, transaction);
                var deleted = connection.Execute("""delete from "Products" where "Id" = @productId""",
                    new { productId }, transaction);

                transaction.Commit();
                return deleted == 1;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            const string sql = """
                select "Id", "Name" as "CategoryName"
                from "Categories"
                """;

            using var connection = CreateConnection();
            return connection.Query<ProductCategoryDto>(sql).ToList();
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            const string sql = """
                select
                    p."Id", p."Name", p."Description",
                    c."Id" as "CategoryId", c."Name" as "CategoryName"
                from "Products" p
                join "Categories" c on p."CategoryId" = c."Id"
                """;

            return LoadProductsWithDetails(sql);
        }

        public ProductDto GetProductById(int productId)
        {
            const string sql = """
                select
                    p."Id", p."Name", p."Description",
                    c."Id" as "CategoryId", c."Name" as "CategoryName"
                from "Products" p
                join "Categories" c on p."CategoryId" = c."Id"
                where p."Id" = @productId
                """;

            return LoadProductsWithDetails(sql, new { productId }).FirstOrDefault()!;
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            const string sql = """
                select
                    p."Id", p."Name", p."Description",
                    c."Id" as "CategoryId", c."Name" as "CategoryName"
                from "Products" p
                join "Categories" c on p."CategoryId" = c."Id"
                where p."CategoryId" = @categoryId
                """;

            return LoadProductsWithDetails(sql, new { categoryId });
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            const string sql = """
                update "Categories"
                set "Name" = @CategoryName
                where "Id" = @Id
                """;

            using var connection = CreateConnection();
            return connection.Execute(sql, category) == 1 ? category : null!;
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            const string sql = """
                update "Products"
                set "Name" = @Name,
                    "Description" = @Description,
                    "CategoryId" = @CategoryId
                where "Id" = @Id
                """;

            using var connection = CreateConnection();
            return connection.Execute(sql, new
            {
                productDto.Id,
                productDto.Name,
                productDto.Description,
                CategoryId = productDto.Category.Id,
            }) == 1;
        }

        private List<ProductDto> LoadProductsWithDetails(string productsSql, object? parameters = null)
        {
            using var connection = CreateConnection();

            var productRows = connection.Query<ProductRow>(productsSql, parameters).ToList();
            if (productRows.Count == 0)
                return new List<ProductDto>();

            var productIds = productRows.Select(p => p.Id).ToArray();

            var prices = connection.Query<ProductPriceDto>(
                """
                select "Id", "ProductId", "Price", "Date"
                from "ProductPrices"
                where "ProductId" = any(@productIds)
                order by "Id"
                """,
                new { productIds }).ToList();

            var counts = connection.Query<ProductCountDto>(
                """
                select "Id", "ProductId", "Count", "Date", "ChangeReason"
                from "ProductCounts"
                where "ProductId" = any(@productIds)
                order by "Id"
                """,
                new { productIds }).ToList();

            var pricesByProduct = prices.GroupBy(p => p.ProductId)
                .ToDictionary(g => g.Key, g => g.ToList());
            var countsByProduct = counts.GroupBy(c => c.ProductId)
                .ToDictionary(g => g.Key, g => g.ToList());

            return productRows.Select(row => new ProductDto
            {
                Id = row.Id,
                Name = row.Name,
                Description = row.Description,
                Category = new ProductCategoryDto
                {
                    Id = row.CategoryId,
                    CategoryName = row.CategoryName,
                },
                Prices = pricesByProduct.GetValueOrDefault(row.Id, new List<ProductPriceDto>()),
                Counts = countsByProduct.GetValueOrDefault(row.Id, new List<ProductCountDto>()),
            }).ToList();
        }

        private class ProductRow
        {
            public int Id { get; set; }
            public string Name { get; set; } = null!;
            public string Description { get; set; } = null!;
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = null!;
        }
    }
}