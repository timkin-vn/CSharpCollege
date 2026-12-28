using Dapper;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class ProductRepositoryDapper : IProductRepository
    {
        public bool AddProductCount(ProductCountDto productCountDto)
        {
            var insertQuery = """
                insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
                values (@ProductId, @Count, @Date, @ChangeReason)
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(insertQuery, new
            {
                productCountDto.ProductId,
                productCountDto.Count,
                productCountDto.Date,
                ChangeReason = productCountDto.ChangeReason ?? "Изменение остатка"
            }) > 0;
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            var insertQuery = """
                insert into "ProductPrices" ("ProductId", "Price", "Date")
                values (@ProductId, @Price, @Date)
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(insertQuery, productPriceDto) > 0;
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            var insertQuery = """insert into "Categories" ("Name") values (@CategoryName) returning "Id" """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            category.Id = connection.ExecuteScalar<int>(insertQuery, category);
            return category;
        }

        public int CreateProduct(ProductDto productDto)
        {
            var insertQuery = """
                insert into "Products" ("Name", "Description", "CategoryId")
                values (@Name, @Description, @CategoryId)
                returning "Id"
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.ExecuteScalar<int>(insertQuery, new
            {
                productDto.Name,
                productDto.Description,
                CategoryId = productDto.Category.Id
            });
        }

        public bool DeleteProduct(int productId)
        {
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var transaction = connection.BeginTransaction();

            connection.Execute("""delete from "ProductPrices" where "ProductId" = @productId""", new { productId }, transaction);
            connection.Execute("""delete from "ProductCounts" where "ProductId" = @productId""", new { productId }, transaction);
            int deleted = connection.Execute("""delete from "Products" where "Id" = @productId""", new { productId }, transaction);

            transaction.Commit();
            return deleted > 0;
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            var selectQuery = """select "Id", "Name" "CategoryName" from "Categories" """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Query<ProductCategoryDto>(selectQuery).ToList();
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            var selectQuery = """
                select p."Id" "ProductId", p."Name" "ProductName", p."Description",
                       c."Id" "CategoryId", c."Name" "CategoryName"
                from "Products" p join "Categories" c on p."CategoryId" = c."Id"
                """;

            return LoadProductsWithDetails(selectQuery);
        }

        public ProductDto GetProductById(int productId)
        {
            var selectQuery = """
                select p."Id" "ProductId", p."Name" "ProductName", p."Description",
                       c."Id" "CategoryId", c."Name" "CategoryName"
                from "Products" p join "Categories" c on p."CategoryId" = c."Id"
                where p."Id" = @productId
                """;

            return LoadProductsWithDetails(selectQuery, productId: productId).FirstOrDefault();
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            var selectQuery = """
                select p."Id" "ProductId", p."Name" "ProductName", p."Description",
                       c."Id" "CategoryId", c."Name" "CategoryName"
                from "Products" p join "Categories" c on p."CategoryId" = c."Id"
                where p."CategoryId" = @categoryId
                """;

            return LoadProductsWithDetails(selectQuery, categoryId: categoryId);
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            var updateQuery = """update "Categories" set "Name" = @CategoryName where "Id" = @Id""";

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(updateQuery, category) > 0 ? category : null;
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            var updateQuery = """
                update "Products"
                set "Name" = @Name, "Description" = @Description, "CategoryId" = @CategoryId
                where "Id" = @Id
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(updateQuery, new
            {
                productDto.Id,
                productDto.Name,
                productDto.Description,
                CategoryId = productDto.Category.Id
            }) > 0;
        }

        private List<ProductDto> LoadProductsWithDetails(string query, int? productId = null, int? categoryId = null)
        {
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            var rows = connection.Query<ProductWithCategory>(query, new { productId, categoryId }).ToList();
            if (!rows.Any()) return new List<ProductDto>();

            var allPrices = connection.Query<ProductPriceDto>("""select "Id", "ProductId", "Price", "Date" from "ProductPrices" order by "Id" """).ToList();
            var allCounts = connection.Query<ProductCountDto>("""select "Id", "ProductId", "Count", "Date", "ChangeReason" from "ProductCounts" order by "Id" """).ToList();

            var result = new List<ProductDto>();
            foreach (var r in rows)
            {
                var dto = ToDto(r);
                dto.Prices = allPrices.Where(p => p.ProductId == dto.Id).ToList();
                dto.Counts = allCounts.Where(c => c.ProductId == dto.Id).ToList();
                result.Add(dto);
            }
            return result;
        }

        private ProductDto ToDto(ProductWithCategory pc)
        {
            return new ProductDto
            {
                Id = pc.ProductId,
                Name = pc.ProductName,
                Description = pc.Description,
                Category = new ProductCategoryDto { Id = pc.CategoryId, CategoryName = pc.CategoryName }
            };
        }

        private class ProductWithCategory
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string Description { get; set; }
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
        }
    }
}
