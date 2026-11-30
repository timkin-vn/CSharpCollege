using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public int CreateProduct(ProductDto productDto)
        {
            var insertQuery = """
                insert into "Products" ("Name", "Description", "CategoryId")
                values (@name, @description, @categoryId)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("name", productDto.Name);
                    command.Parameters.AddWithValue("description", productDto.Description);
                    command.Parameters.AddWithValue("categoryId", productDto.Category.Id);

                    var insertResult = command.ExecuteScalar();
                    return (int)insertResult;
                }
            }
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            throw new NotImplementedException();
        }

        public bool DeleteProduct(int productId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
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
                ProductDto result = null;

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("productId", productId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        result = new ProductDto
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.GetString(2),
                            Category = new ProductCategoryDto
                            {
                                Id = reader.GetInt32(3),
                                Name = reader.GetString(4),
                            }
                        };
                    }
                }

                // TODO: Добавить выборку списков цен и количества

                result.Counts = new List<ProductCountDto>();
                result.Prices = new List<ProductPriceDto>();

                return result;
            }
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
                var result = new List<ProductCategoryDto>();

                using (var command = new NpgsqlCommand(selectQuery, connection))
                {
                    command.CommandType = System.Data.CommandType.Text;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new ProductCategoryDto
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                            });
                        }
                    }
                }

                return result;
            }
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            throw new NotImplementedException();
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            throw new NotImplementedException();
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            throw new NotImplementedException();
        }

        public bool AddProductCount(ProductCountDto productCountDto)
        {
            throw new NotImplementedException();
        }
    }
}
