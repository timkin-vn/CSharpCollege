using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Marketplace.DataAccess.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private string ConnectionString = ConnectionStringFactory.GetConnectionString();
        public bool AddProductCount(ProductCountDto productCountDto)
        {
            var insertQuery = """
                insert into  "ProductCounts" ("ProductId", "Count", "Date", "Reason")
                values (@productId, @count, @date, @changeReason);
                """;
            using(var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using(var command = new NpgsqlCommand(insertQuery, connection)
                {
                    CommandType = System.Data.CommandType.Text
                })
                {
                    command.Parameters.AddWithValue("productId", productCountDto.ProductId);
                    command.Parameters.AddWithValue("count", productCountDto.Count);
                    command.Parameters.AddWithValue("date", productCountDto.Date);
                    command.Parameters.AddWithValue("changeRrason", productCountDto.ChangeReason);
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            var insertQuery = """
                insert into "ProductPrices" ("ProductId", "Price", "Date") values (@productId, @price, @date);
                """;
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand(insertQuery, connection)
                {
                    CommandType = System.Data.CommandType.Text
                })
                {
                    command.Parameters.AddWithValue("productId", productPriceDto.ProductId);
                    command.Parameters.AddWithValue("price", productPriceDto.Price);
                    command.Parameters.AddWithValue("date", productPriceDto.Date);
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            var insertQuery = """
                insert into "Categories" ("Name") values (@name) returning "Id";
                """;
            using(var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using(var command = new NpgsqlCommand(insertQuery, connection)
                {
                    CommandType = System.Data.CommandType.Text
                })
                {
                    var insertId = (int)command.ExecuteScalar();
                    return new ProductCategoryDto
                    {
                        Id = insertId,
                        CategoryName = category.CategoryName
                    };
                }
            }
        }

        public int CreateProduct(ProductDto productDto)
        {
            var insertQuery = """
                insert into "Products" ("Name", "Description", "CategoryId")
                values (@name, @description, @categoryId)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionString))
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

        public bool DeleteProduct(int productId)
        {
            var deleteQuery = """
                delete from "Products" where "Id" = @productId;
                """;
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using(var command = new NpgsqlCommand(deleteQuery, connection)
                {
                    CommandType = System.Data.CommandType.Text
                })
                {
                    command.Parameters.AddWithValue("productId", productId);
                    return command.ExecuteNonQuery() == 1;
                }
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

            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                var result = new List<ProductCategoryDto>();

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new ProductCategoryDto
                            {
                                Id = reader.GetInt32(0),
                                CategoryName = reader.GetString(1),
                            });
                        }
                    }
                }

                return result;
            }
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            var query = """
                select p."Id",
                p."Name",
                p."Description",
                c."Id" "CategoryId",
                c."Name" "CategoryName"
                from "Products" p
                join "Categories" c on c."Id" = p."CategoryId";
                """;
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                var result = new List<ProductDto>();
                using (var command = new NpgsqlCommand(query, connection)
                {
                    CommandType = CommandType.Text
                })
                {
                    using(var reader = command.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            result.Add(new ProductDto
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Description = reader.GetString(2),
                                Category = new ProductCategoryDto
                                {
                                    Id = reader.GetInt32(3),
                                    CategoryName = reader.GetString(4),
                                }
                            });
                        }
                    }
                }
                foreach (var product in result)
                {
                    product.Prices = GetProductPrices(connection, product.Id);
                    product.Counts = GetProductCounts(connection, product.Id);
                }
                return result;
            }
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

            using (var connection = new NpgsqlConnection(ConnectionString))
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
                                CategoryName = reader.GetString(4),
                            }
                        };
                    }
                }

                // TODO: Добавить выборку списков цен и количества

                result.Counts = GetProductCounts(connection, productId);
                result.Prices = GetProductPrices(connection, productId);

                return result;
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
                    p."CategoryId" = @categoryId
                """;

            // TODO: Добавить запросы на извлечение списка цен и списка количества товаров

            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                var result = new List<ProductDto>();

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("categoryId", categoryId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new ProductDto
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Description = reader.GetString(2),
                                Category = new ProductCategoryDto
                                {
                                    Id = reader.GetInt32(3),
                                    CategoryName = reader.GetString(4),
                                }
                            });
                        }
                    }
                    foreach(var product in result)
                    {
                        product.Counts = GetProductCounts(connection, product.Id);
                        product.Prices = GetProductPrices(connection, product.Id);
                    }
                }
                return result;
            }
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            var updateQuery = """
                update "Categories"
                set "Name" = @name;
                where "Id" = @id;
                """;
            using(var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using(var command = new NpgsqlCommand(updateQuery, connection)
                {
                    CommandType = CommandType.Text,
                })
                {
                    command.Parameters.AddWithValue("name", category.CategoryName);
                    command.Parameters.AddWithValue("id", category.Id);
                    return command.ExecuteNonQuery() == 1 ? category : null;
                }
            }
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            var updateQuery = """
                update "Products" set "Name" = @name, "Description" = @description, "CategoryId" = @categoryId where "Id" = @productId;
                """;
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand(updateQuery, connection)
                {
                    CommandType = System.Data.CommandType.Text
                })
                {
                    command.Parameters.AddWithValue("name", productDto.Name);
                    command.Parameters.AddWithValue("description", productDto.Description);
                    command.Parameters.AddWithValue("categoryId", productDto.Category.Id);
                    command.Parameters.AddWithValue("productId", productDto.Id);
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }
        private static IEnumerable<ProductCountDto> GetProductCounts(NpgsqlConnection connection, int productId)
        {
            var query = """
                select "Id", "ProductId", "Count", "Date", "Reason" from "ProductCounts" where "ProductId" = @productId;
                """;
            var result = new List<ProductCountDto>();
            using (var command = new NpgsqlCommand(query, connection)
            {
                CommandType = System.Data.CommandType.Text
            })
            {
                command.Parameters.AddWithValue("productId", productId);
                using (var reader = command.ExecuteReader())
                {
                    while(reader.Read()) result.Add(
                        new ProductCountDto { 
                            Id = reader.GetInt32(0),
                            ProductId = reader.GetInt32(1),
                            Count = reader.GetInt32(2),
                            Date = reader.GetDateTime(3),
                            ChangeReason = reader.GetString(4)
                        }
                    );
                }
            }
            return result;
        }
        private static IEnumerable<ProductPriceDto> GetProductPrices(NpgsqlConnection connection, int productId)
        {
            var query = """
                select "Id", "ProductId", "Price", "Date" from "ProductCounts" where "ProductId" = @productId;
                """;
            var result = new List<ProductPriceDto>();
            using (var command = new NpgsqlCommand(query, connection)
            {
                CommandType = System.Data.CommandType.Text
            })
            {
                command.Parameters.AddWithValue("productId", productId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read()) result.Add(
                        new ProductPriceDto
                        {
                            Id = reader.GetInt32(0),
                            ProductId = reader.GetInt32(1),
                            Price = reader.GetDecimal(2),
                            Date = reader.GetDateTime(3),   
                        }
                    );
                }
            }
            return result;
        }
    }
}
