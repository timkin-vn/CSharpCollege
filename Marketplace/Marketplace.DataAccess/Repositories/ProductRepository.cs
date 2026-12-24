using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAccess.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public int CreateProduct(ProductDto productDto)
        {
            var insertQuery = """
                insert into "Products" ("Name", "Description", "Sku", "Brand", "ImageUrl", "CategoryId")
                values (@name, @description, @sku, @brand, @imageUrl, @categoryId)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("name", (object)productDto.Name ?? DBNull.Value);
                    command.Parameters.AddWithValue("description", (object)productDto.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("sku", (object)productDto.Sku ?? DBNull.Value);
                    command.Parameters.AddWithValue("brand", (object)productDto.Brand ?? DBNull.Value);
                    command.Parameters.AddWithValue("imageUrl", (object)productDto.ImageUrl ?? DBNull.Value);
                    command.Parameters.AddWithValue("categoryId", productDto.Category.Id);

                    var insertResult = command.ExecuteScalar();
                    return (int)insertResult;
                }
            }
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            var insertQuery = """
                insert into "Categories" ("Name", "ParentId")
                values (@name, @parentId)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("name", category.Name);
                    command.Parameters.AddWithValue("parentId", (object)category.ParentId ?? DBNull.Value);

                    var newId = (int)command.ExecuteScalar();

                    return new ProductCategoryDto
                    {
                        Id = newId,
                        Name = category.Name,
                        ParentId = category.ParentId,
                    };
                }
            }
        }

        public bool DeleteProduct(int productId)
        {
            var deleteQuery = """delete from "Products" where "Id" = @productId""";

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(deleteQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("productId", productId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            var selectQuery = """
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
                order by p."Name"
                """;

            return QueryProducts(selectQuery);
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            var selectQuery = """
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
                where
                    p."CategoryId" = @categoryId
                order by p."Name"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("categoryId", categoryId);
                    return ReadProducts(command);
                }
            }
        }

        public IEnumerable<ProductDto> GetProductsByCategoryTree(int categoryId)
        {
            // Категория + все её подкатегории (2 уровня)
            var selectQuery = """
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
                where
                    p."CategoryId" = @categoryId
                    or c."ParentId" = @categoryId
                order by p."Name"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("categoryId", categoryId);
                    return ReadProducts(command);
                }
            }
        }

        public IEnumerable<ProductDto> SearchProducts(string query)
        {
            var selectQuery = """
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
                where
                    p."Name" ilike @pattern
                    or p."Sku" ilike @pattern
                    or p."Brand" ilike @pattern
                    or p."Description" ilike @pattern
                order by p."Name"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("pattern", $"%{query}%");
                    return ReadProducts(command);
                }
            }
        }

        public ProductDto GetProductById(int productId)
        {
            var selectQuery = """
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
                where
                    p."Id" = @productId
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("productId", productId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        var result = ReadProduct(reader);

                        // Цены и остатки (как было — TODO в оригинале)
                        result.Counts = new List<ProductCountDto>();
                        result.Prices = new List<ProductPriceDto>();

                        return result;
                    }
                }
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
                                ParentId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                            });
                        }
                    }
                }

                return result;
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

        public bool UpdateProduct(ProductDto productDto)
        {
            var updateQuery = """
                update "Products"
                set "Name" = @name,
                    "Description" = @description,
                    "Sku" = @sku,
                    "Brand" = @brand,
                    "ImageUrl" = @imageUrl,
                    "CategoryId" = @categoryId
                where "Id" = @id
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(updateQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("id", productDto.Id);
                    command.Parameters.AddWithValue("name", (object)productDto.Name ?? DBNull.Value);
                    command.Parameters.AddWithValue("description", (object)productDto.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("sku", (object)productDto.Sku ?? DBNull.Value);
                    command.Parameters.AddWithValue("brand", (object)productDto.Brand ?? DBNull.Value);
                    command.Parameters.AddWithValue("imageUrl", (object)productDto.ImageUrl ?? DBNull.Value);
                    command.Parameters.AddWithValue("categoryId", productDto.Category.Id);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            var updateQuery = """
                update "Categories"
                set "Name" = @name,
                    "ParentId" = @parentId
                where "Id" = @id
                returning "Id", "Name", "ParentId"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(updateQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("id", category.Id);
                    command.Parameters.AddWithValue("name", category.Name);
                    command.Parameters.AddWithValue("parentId", (object)category.ParentId ?? DBNull.Value);

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        return new ProductCategoryDto
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            ParentId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                        };
                    }
                }
            }
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            var insertQuery = """
                insert into "ProductPrices" ("ProductId", "Price", "Date")
                values (@productId, @price, @date)
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("productId", productPriceDto.ProductId);
                    command.Parameters.AddWithValue("price", productPriceDto.Price);
                    command.Parameters.AddWithValue("date", productPriceDto.Date);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool AddProductCount(ProductCountDto productCountDto)
        {
            var insertQuery = """
                insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
                values (@productId, @count, @date, @reason)
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("productId", productCountDto.ProductId);
                    command.Parameters.AddWithValue("count", productCountDto.Count);
                    command.Parameters.AddWithValue("date", productCountDto.Date);
                    command.Parameters.AddWithValue("reason", (object)productCountDto.ChangeReason ?? DBNull.Value);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        private IEnumerable<ProductDto> QueryProducts(string sql)
        {
            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                using (var command = new NpgsqlCommand(sql, connection) { CommandType = System.Data.CommandType.Text })
                {
                    return ReadProducts(command);
                }
            }
        }

        private List<ProductDto> ReadProducts(NpgsqlCommand command)
        {
            var result = new List<ProductDto>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    result.Add(ReadProduct(reader));
                }
            }

            foreach (var p in result)
            {
                p.Counts = new List<ProductCountDto>();
                p.Prices = new List<ProductPriceDto>();
            }

            return result;
        }

        private ProductDto ReadProduct(NpgsqlDataReader reader)
        {
            return new ProductDto
            {
                Id = reader.GetInt32(0),
                Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                Sku = reader.IsDBNull(3) ? null : reader.GetString(3),
                Brand = reader.IsDBNull(4) ? null : reader.GetString(4),
                ImageUrl = reader.IsDBNull(5) ? null : reader.GetString(5),
                Category = new ProductCategoryDto
                {
                    Id = reader.GetInt32(6),
                    Name = reader.IsDBNull(7) ? null : reader.GetString(7),
                    ParentId = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8),
                },
                Counts = new List<ProductCountDto>(),
                Prices = new List<ProductPriceDto>(),
            };
        }
    }
}
