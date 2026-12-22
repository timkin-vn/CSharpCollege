using Dapper;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Dapper.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class ProductRepositoryDapper : IProductRepository
    {
        public bool AddProductCount(ProductCountDto productCountDto)
        {
            var query = """
                insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
                values (@ProductId, @Count, @Date, @ChangeReason)
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Execute(query, productCountDto) > 0;
            }
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            var query = """
                insert into "ProductPrices" ("ProductId", "Price", "Date")
                values (@ProductId, @Price, @Date)
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Execute(query, productPriceDto) > 0;
            }
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            var query = """
                insert into "Categories" ("Name", "ParentId")
                values (@Name, @ParentId)
                returning "Id", "Name", "ParentId"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.QuerySingle<ProductCategoryDto>(query, category);
            }
        }

        public int CreateProduct(ProductDto productDto)
        {
            var insertQuery = """
                insert into "Products" ("Name", "Description", "Sku", "Brand", "ImageUrl", "CategoryId")
                values (@Name, @Description, @Sku, @Brand, @ImageUrl, @CategoryId)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.ExecuteScalar<int>(insertQuery, new
                {
                    Name = productDto.Name,
                    Description = productDto.Description,
                    Sku = productDto.Sku,
                    Brand = productDto.Brand,
                    ImageUrl = productDto.ImageUrl,
                    CategoryId = productDto.Category.Id,
                });
            }
        }

        public bool DeleteProduct(int productId)
        {
            var query = """delete from "Products" where "Id" = @productId""";

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Execute(query, new { productId }) > 0;
            }
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            var selectQuery = """
                select
                    "Id",
                    "Name",
                    "ParentId"
                from
                    "Categories"
                order by "ParentId" nulls first, "Name"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Query<ProductCategoryDto>(selectQuery).ToList();
            }
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            var selectQuery = ProductsSelect + " order by p.\"Name\"";

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return MapProducts(connection.Query<ProductWithCategory>(selectQuery).ToList());
            }
        }

        public ProductDto GetProductById(int productId)
        {
            var selectQuery = ProductsSelect + " where p.\"Id\" = @productId";

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                var pc = connection.Query<ProductWithCategory>(selectQuery, new { productId }).FirstOrDefault();
                return ToDto(pc);
            }
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            var selectQuery = ProductsSelect + " where p.\"CategoryId\" = @categoryId order by p.\"Name\"";

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return MapProducts(connection.Query<ProductWithCategory>(selectQuery, new { categoryId }).ToList());
            }
        }

        public IEnumerable<ProductDto> GetProductsByCategoryTree(int categoryId)
        {
            var selectQuery = ProductsSelect + """
                 where p."CategoryId" = @categoryId
                    or c."ParentId" = @categoryId
                 order by p."Name"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return MapProducts(connection.Query<ProductWithCategory>(selectQuery, new { categoryId }).ToList());
            }
        }

        public IEnumerable<ProductDto> SearchProducts(string query)
        {
            var selectQuery = ProductsSelect + """
                 where p."Name" ilike @pattern
                    or p."Sku" ilike @pattern
                    or p."Brand" ilike @pattern
                    or p."Description" ilike @pattern
                 order by p."Name"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return MapProducts(connection.Query<ProductWithCategory>(selectQuery, new { pattern = $"%{query}%" }).ToList());
            }
        }

        public IEnumerable<ProductCategoryDto> GetCategoryTree()
        {
            var all = GetAllCategories().ToList();

            var roots = all.Where(c => c.ParentId == null).ToList();
            foreach (var root in roots)
            {
                root.Children = all.Where(c => c.ParentId == root.Id).ToList();
            }

            return roots;
        }

        public IEnumerable<ProductCategoryDto> GetSubcategories(int parentCategoryId)
        {
            return GetAllCategories().Where(c => c.ParentId == parentCategoryId).ToList();
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            var query = """
                update "Categories"
                set "Name" = @Name,
                    "ParentId" = @ParentId
                where "Id" = @Id
                returning "Id", "Name", "ParentId"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.QuerySingle<ProductCategoryDto>(query, category);
            }
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            var query = """
                update "Products"
                set "Name" = @Name,
                    "Description" = @Description,
                    "Sku" = @Sku,
                    "Brand" = @Brand,
                    "ImageUrl" = @ImageUrl,
                    "CategoryId" = @CategoryId
                where "Id" = @Id
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Execute(query, new
                {
                    Id = productDto.Id,
                    Name = productDto.Name,
                    Description = productDto.Description,
                    Sku = productDto.Sku,
                    Brand = productDto.Brand,
                    ImageUrl = productDto.ImageUrl,
                    CategoryId = productDto.Category.Id,
                }) > 0;
            }
        }

        private const string ProductsSelect = """
            select
                p."Id" "ProductId",
                p."Name" "ProductName",
                p."Description",
                p."Sku",
                p."Brand",
                p."ImageUrl",
                c."Id" "CategoryId",
                c."Name" "CategoryName",
                c."ParentId" "CategoryParentId"
            from
                "Products" p
                join "Categories" c on p."CategoryId" = c."Id"
            """;

        private static List<ProductDto> MapProducts(List<ProductWithCategory> items)
        {
            return items.Select(ToDto).ToList();
        }

        private static ProductDto ToDto(ProductWithCategory pc)
        {
            if (pc == null)
            {
                return null;
            }

            return new ProductDto
            {
                Id = pc.ProductId,
                Name = pc.ProductName,
                Description = pc.Description,
                Sku = pc.Sku,
                Brand = pc.Brand,
                ImageUrl = pc.ImageUrl,
                Category = new ProductCategoryDto
                {
                    Id = pc.CategoryId,
                    Name = pc.CategoryName,
                    ParentId = pc.CategoryParentId,
                },
                Counts = new List<ProductCountDto>(),
                Prices = new List<ProductPriceDto>(),
            };
        }

        private class ProductWithCategory
        {
            public int ProductId { get; set; }

            public string ProductName { get; set; }

            public string Description { get; set; }

            public string Sku { get; set; }

            public string Brand { get; set; }

            public string ImageUrl { get; set; }

            public int CategoryId { get; set; }

            public string CategoryName { get; set; }

            public int? CategoryParentId { get; set; }
        }
    }
}