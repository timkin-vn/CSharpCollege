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
        public bool AddProductCount(ProductCountDto productCountDto)
        {
            var insertQuery = """
                insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
                values (@productId, @count, @date, @changeReason)
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("productId", productCountDto.ProductId);
                    command.Parameters.AddWithValue("count", productCountDto.Count);
                    command.Parameters.AddWithValue("date", productCountDto.Date);
                    command.Parameters.AddWithValue("changeReason", productCountDto.ChangeReason);

                    var count = command.ExecuteNonQuery();
                    return count == 1;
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

                    var count = command.ExecuteNonQuery();
                    return count == 1;
                }
            }
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            throw new NotImplementedException();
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
            var productsQuery = """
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

            return LoadProductsWithDetails(productsQuery, null);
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

            return LoadProductsWithDetails(selectQuery, productId).FirstOrDefault();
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

            return LoadProductsWithDetails(selectQuery, null, categoryId);
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            throw new NotImplementedException();
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            throw new NotImplementedException();
        }

        // Загружает товары вместе с категорией, ценами и остатками
        // Цены и остатки подтягиваются отдельными запросами и группируются по ProductId
        private List<ProductDto> LoadProductsWithDetails(
            string productsQuery,
            int? productId = null,
            int? categoryId = null)
        {
            var products = new List<ProductDto>();
            var pricesByProductId = new Dictionary<int, List<ProductPriceDto>>();
            var countsByProductId = new Dictionary<int, List<ProductCountDto>>();

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                // Товары + категории
                using (var command = new NpgsqlCommand(productsQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    if (productId.HasValue)
                        command.Parameters.AddWithValue("productId", productId.Value);
                    if (categoryId.HasValue)
                        command.Parameters.AddWithValue("categoryId", categoryId.Value);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var product = new ProductDto
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Description = reader.GetString(2),
                                Category = new ProductCategoryDto
                                {
                                    Id = reader.GetInt32(3),
                                    CategoryName = reader.GetString(4),
                                },
                                Prices = new List<ProductPriceDto>(),
                                Counts = new List<ProductCountDto>(),
                            };

                            products.Add(product);
                            pricesByProductId[product.Id] = new List<ProductPriceDto>();
                            countsByProductId[product.Id] = new List<ProductCountDto>();
                        }
                    }
                }

                if (products.Count == 0)
                {
                    return products;
                }

                // Цены
                var pricesQuery = productId.HasValue
                    ? """
                      select "Id", "ProductId", "Price", "Date"
                      from "ProductPrices"
                      where "ProductId" = @productId
                      """
                    : categoryId.HasValue
                        ? """
                          select pp."Id", pp."ProductId", pp."Price", pp."Date"
                          from "ProductPrices" pp
                          join "Products" p on pp."ProductId" = p."Id"
                          where p."CategoryId" = @categoryId
                          """
                        : """
                          select "Id", "ProductId", "Price", "Date"
                          from "ProductPrices"
                          """;

                using (var command = new NpgsqlCommand(pricesQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    if (productId.HasValue)
                        command.Parameters.AddWithValue("productId", productId.Value);
                    if (categoryId.HasValue)
                        command.Parameters.AddWithValue("categoryId", categoryId.Value);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var dto = new ProductPriceDto
                            {
                                Id = reader.GetInt32(0),
                                ProductId = reader.GetInt32(1),
                                Price = reader.GetDecimal(2),
                                Date = reader.GetDateTime(3),
                            };

                            if (pricesByProductId.TryGetValue(dto.ProductId, out var list))
                                list.Add(dto);
                        }
                    }
                }

                // Остатки
                var countsQuery = productId.HasValue
                    ? """
                      select "Id", "ProductId", "Count", "Date", "ChangeReason"
                      from "ProductCounts"
                      where "ProductId" = @productId
                      """
                    : categoryId.HasValue
                        ? """
                          select pc."Id", pc."ProductId", pc."Count", pc."Date", pc."ChangeReason"
                          from "ProductCounts" pc
                          join "Products" p on pc."ProductId" = p."Id"
                          where p."CategoryId" = @categoryId
                          """
                        : """
                          select "Id", "ProductId", "Count", "Date", "ChangeReason"
                          from "ProductCounts"
                          """;

                using (var command = new NpgsqlCommand(countsQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    if (productId.HasValue)
                        command.Parameters.AddWithValue("productId", productId.Value);
                    if (categoryId.HasValue)
                        command.Parameters.AddWithValue("categoryId", categoryId.Value);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var dto = new ProductCountDto
                            {
                                Id = reader.GetInt32(0),
                                ProductId = reader.GetInt32(1),
                                Count = reader.GetInt32(2),
                                Date = reader.GetDateTime(3),
                                ChangeReason = reader.GetString(4),
                            };

                            if (countsByProductId.TryGetValue(dto.ProductId, out var list))
                                list.Add(dto);
                        }
                    }
                }

                // Прикрепляем цены и остатки к товарам
                foreach (var product in products)
                {
                    product.Prices = pricesByProductId[product.Id];
                    product.Counts = countsByProductId[product.Id];
                }
            }

            return products;
        }
    }
}