using Dapper;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class ProductRepositoryDapper : IProductRepository
    {
        public bool AddProductCount(ProductCountDto productCountDto)
        {
            var query = """
                insert into "ProductCounts" ("ProductId", "Count", "Date", "Reason")
                values (@ProductId, @Count, @Date, @Reason)
                on conflict ("ProductId") do update
                set "Count" = excluded."Count"
                set "Date" = excluded."Date"
                set "Reason" = excluded."Reason"
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(query, productCountDto) > 0;
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            var query = """
                insert into "ProductPrices" ("ProductId", "Price", "Date")
                values (@ProductId, @Price, @Date)
                on conflict ("ProductId") do update
                set "Price" = excluded."Price"
                set "Date" = excluded."Date"
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return (connection.Execute(query, productPriceDto) > 0;
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            var query = """
                insert into "Categories" ("Name")
                values (@categoryName)
                returning "Id", "Name" "CategoryName"
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.QuerySingle<ProductCategoryDto>(query, category);
        }

        public int CreateProduct(ProductDto productDto)
        {
            var insertQuery = """
                insert into "Products" ("Name", "Description", "CategoryId")
                values (@Name, @Description, @CategoryId)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.ExecuteScalar<int>(insertQuery, productDto);
            }
        }

        public bool DeleteProduct(int productId)
        {
            var query = """
                delete from "Products"
                where "Id" = @productId;
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(query, new
            {
                productId
            }) > 0;
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            var selectQuery = """
                select
                    "Id",
                    "Name" "CategoryName"
                from
                    "Categories"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Query<ProductCategoryDto>(selectQuery).ToList();
            }
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            var selectQuery = """
                select
                    p."Id" "ProductId",
                    p."Name" "ProductName",
                    p."Description",
                    c."Id" "CategoryId",
                    c."Name" "CategoryName"
                from
                    "Products" p
                    join "Categories" c on p."CategoryId" = c."Id"
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Query<ProductWithCategory>(selectQuery).Select(ToDto).ToList();
        }

        public ProductDto GetProductById(int productId)
        {
            var selectQuery = """
                select
                    p."Id" "ProductId",
                    p."Name" "ProductName",
                    p."Description",
                    c."Id" "CategoryId",
                    c."Name" "CategoryName"
                from
                    "Products" p
                    join "Categories" c on p."CategoryId" = c."Id"
                where
                    p."Id" = @productId
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                var pc = connection.Query<ProductWithCategory>(selectQuery, new { productId, }).FirstOrDefault();
                if (pc == null)
                {
                    return null;
                }

                return ToDto(pc);
            }
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            var selectQuery = """
                select
                    p."Id" "ProductId",
                    p."Name" "ProductName",
                    p."Description",
                    c."Id" "CategoryId",
                    c."Name" "CategoryName"
                from
                    "Products" p
                    join "Categories" c on p."CategoryId" = c."Id"
                where
                    c."Id" = @categoryId
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Query<ProductWithCategory>(selectQuery, new
            {
                categoryId
            }).Select(ToDto).ToList();
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            var updateQuery = """
                update "Categories"
                set "Name" = @CategoryName
                where "Id" = @Id
                returning "Id" "Name" "CategoryName"
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            var result = connection.QuerySingleOrDefault<ProductCategoryDto>(updateQuery, category);
            return result ?? throw new InvalidOperationException($"Category {category.Id} isn\'t found");
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            var query = """
                update "Products"
                set "Name = @Name,
                "Description" = @Description,
                "CategoryId" = @CategoryId
                where "Id" = @Id
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(query, productDto) > 0;
        }

        private ProductDto ToDto(ProductWithCategory pc)
        {
            return new ProductDto
            {
                Id = pc.ProductId,
                Name = pc.ProductName,
                Description = pc.Description,
                Category = new ProductCategoryDto
                {
                    Id = pc.CategoryId,
                    CategoryName = pc.CategoryName,
                },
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
