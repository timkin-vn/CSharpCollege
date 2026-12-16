using Dapper;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Dapper.Infrastructure;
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
            throw new NotImplementedException();
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            throw new NotImplementedException();
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            throw new NotImplementedException();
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
                return connection.ExecuteScalar<int>(insertQuery, FromDto(productDto));
            }
        }

        public bool DeleteProduct(int productId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            var selectQuery = """
                select
                    "Id",
                    "Name"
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
            throw new NotImplementedException();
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

            // TODO: Добавить запросы на извлечение списка цен и списка количества товаров

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return ToDto(connection.Query<ProductWithCategory>(selectQuery, new { productId, }).FirstOrDefault());
            }
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            throw new NotImplementedException();
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            throw new NotImplementedException();
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            throw new NotImplementedException();
        }

        private Product FromDto(ProductDto productDto)
        {
            return new Product
            {
                Id = productDto.Id,
                Name = productDto.Name,
                Description = productDto.Description,
                CategoryId = productDto.Category.Id,
            };
        }

        private ProductDto ToDto(ProductWithCategory pc)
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
                Category = new ProductCategoryDto
                {
                    Id = pc.CategoryId,
                    Name = pc.CategoryName,
                }
            };
        }

        private class Product
        {
            public int Id { get; set; }

            public string Name { get; set; }

            public string Description { get; set; }

            public int CategoryId { get; set; }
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
