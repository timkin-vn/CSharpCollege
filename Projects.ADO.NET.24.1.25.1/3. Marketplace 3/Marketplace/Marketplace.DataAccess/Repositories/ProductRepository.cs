using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;

namespace Marketplace.DataAccess.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public bool AddProductCount(ProductCountDto productCountDto)
        {
            const string query = """
        insert into "ProductCounts" ("ProductId", "Count", "Reason", "Date")
        values (@productId, @count, @Reason, @Date) returning "Id";
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("productId", productCountDto.ProductId);
            command.Parameters.AddWithValue("count", productCountDto.Count);
            command.Parameters.AddWithValue("Date", productCountDto.Date);
            command.Parameters.AddWithValue("Reason", productCountDto.ChangeReason);
            return command.ExecuteNonQuery() > 0;
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            const string query = """
        insert into "ProductPrices" ("ProductId", "Price", "Date")
        values (@productId, @price, @date);
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("productId", productPriceDto.ProductId);
            command.Parameters.AddWithValue("price", productPriceDto.Price);
            command.Parameters.AddWithValue("date", productPriceDto.Date);

            return command.ExecuteNonQuery() > 0;
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            const string query = """
        insert into "Categories" ("Name")
        values (@name)
        returning "Id";
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("name", category.CategoryName);

            category.Id = Convert.ToInt32(command.ExecuteScalar());
            return category;

        }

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

        public bool DeleteProduct(int productId)
        {
            const string query = """
        delete from "Products"
        where "Id" = @productId;
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("productId", productId);

            return command.ExecuteNonQuery() > 0;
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
            const string query = """
        select
            p."Id" "ProductId",
            p."Name" "ProductName",
            p."Description",
            c."Id" "CategoryId",
            c."Name" "CategoryName"
        from
            "Products" p
            join "Categories" c on p."CategoryId" = c."Id";
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            var products = new List<ProductDto>();
            using (var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text })
            {

                using var reader = command.ExecuteReader();
                

                while (reader.Read())
                {
                    products.Add(new ProductDto
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Category = new ProductCategoryDto
                        {
                            Id = reader.GetInt32(3),
                            CategoryName = reader.GetString(4),
                        },
                        Counts = new List<ProductCountDto>(),
                        Prices = new List<ProductPriceDto>(),
                    });
                }
                
            }
            foreach (var product in products)
            {
                product.Counts = GetCounts(connection, product.Id);
                product.Prices = GetPrices(connection, product.Id);
            }
            return products;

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
                                CategoryName = reader.GetString(4),
                            }
                        };
                    }
                }

                // TODO: Добавить выборку списков цен и количества

                result.Counts = GetCounts(connection, productId);
                result.Prices = GetPrices(connection, productId);

                return result;
            }
        }
        private IEnumerable<ProductPriceDto> GetPrices(NpgsqlConnection connection, int productId)
        {
            var result = new List<ProductPriceDto>();
            const string pricesQuery = """
    select
        pp."Id" "ProductPriceId",
        pp."Price",
        pp."Date"
    from
        "ProductPrices" pp
    where
        pp."ProductId" = @productId
    order by
        pp."Id";
    """;
            using var command = new NpgsqlCommand(pricesQuery, connection)
            {
                CommandType = CommandType.Text
            };
            command.Parameters.AddWithValue("productId", productId);
            using (var reader = command.ExecuteReader())
            {
                while(reader.Read())
                {
                    result.Add(new ProductPriceDto
                    {
                        Id = (int)reader.GetInt32(0),
                        ProductId = productId,
                        Price = reader.GetDecimal(1),
                        Date = reader.GetDateTime(2).ToLocalTime(),
                    });
                }
            }
            return result;
        }
        private IEnumerable<ProductCountDto> GetCounts(NpgsqlConnection connection, int productId)
        {
            var result = new List<ProductCountDto>();
            const string pricesQuery = """
    select
        pc."Id" "ProductCountId",
        pc."Count",
        pc."Date"
    from
        "ProductCounts" pc
    where
        pc."ProductId" = @productId
    order by
        pc."Id";
    """;
            using var command = new NpgsqlCommand(pricesQuery, connection)
            {
                CommandType = CommandType.Text
            };
            command.Parameters.AddWithValue("productId", productId);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    result.Add(new ProductCountDto
                    {
                        Id = (int)reader.GetInt32(0),
                        ProductId = productId,
                        Count = reader.GetInt32(1),
                        Date = reader.GetDateTime(2).ToLocalTime(),
                    });
                }
            }
            return result;
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            const string query = """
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
            c."Id" = @categoryId;
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("categoryId", categoryId);

            using var reader = command.ExecuteReader();
            var products = new List<ProductDto>();

            while (reader.Read())
            {
                products.Add(new ProductDto
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Category = new ProductCategoryDto
                    {
                        Id = reader.GetInt32(3),
                        CategoryName = reader.GetString(4),
                    },
                    Counts = new List<ProductCountDto>(),
                    Prices = new List<ProductPriceDto>(),
                });
            }

            return products;
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            const string query = """
        update "Categories"
        set "Name" = @name
        where "Id" = @categoryId;
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("name", category.CategoryName);
            command.Parameters.AddWithValue("categoryId", category.Id);

            if (command.ExecuteNonQuery() > 0)
            {
                return category;
            }

            return null;
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            const string query = """
        update "Products"
        set
            "Name" = @name,
            "Description" = @description,
            "CategoryId" = @categoryId
        where
            "Id" = @productId;
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("name", productDto.Name);
            command.Parameters.AddWithValue("description", productDto.Description ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("categoryId", productDto.Category.Id);
            command.Parameters.AddWithValue("productId", productDto.Id);

            return command.ExecuteNonQuery() > 0;
        }
    }
}
