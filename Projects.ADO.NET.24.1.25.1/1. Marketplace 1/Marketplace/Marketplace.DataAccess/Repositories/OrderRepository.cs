using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        public int AddOrderStatus(OrderStatusDto orderStatusDto)
        {
            var insertQuery = """
        insert into "OrderStatuses" ("OrderId", "StatusId", "Date")
        values (@orderId, @statusId, @date)
        returning "Id"
        """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("orderId", orderStatusDto.OrderId);
                    command.Parameters.AddWithValue("statusId", orderStatusDto.Status.Id);
                    command.Parameters.AddWithValue("date", orderStatusDto.Date);

                    var insertResult = command.ExecuteScalar();
                    return Convert.ToInt32(insertResult);
                }
            }

        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            var insertQuery = """
        insert into "OrderProducts" ("OrderId", "ProductId", "Count", "Price")
        values (@orderId, @productId, @count, @price)
        returning "Id"
        """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("orderId", orderProductDto.OrderId);
                    command.Parameters.AddWithValue("productId", orderProductDto.ProductId);
                    command.Parameters.AddWithValue("count", orderProductDto.Count);
                    command.Parameters.AddWithValue("price", orderProductDto.Price);

                    var insertResult = command.ExecuteScalar();
                    return Convert.ToInt32(insertResult);
                }
            }

        }

        public int CreateOrder(OrderDto orderDto)
        {
            var insertQuery = """
                insert into "Orders" ("ClientId", "Created", "TotalCost")
                values (@clientId, @created, @totalCost)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("clientId", orderDto.ClientId);
                    command.Parameters.AddWithValue("created", orderDto.CreatedAt);
                    command.Parameters.AddWithValue("totalCost", orderDto.TotalCost);

                    var insertResult = command.ExecuteScalar();
                    return (int)insertResult;
                }
            }
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            var deleteQuery = """
                delete from "OrderProducts"
                where "Id" = @orderProductId;
                """;
            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                using (var command = new NpgsqlCommand(deleteQuery, connection)
                {
                    CommandType = System.Data.CommandType.Text
                })
                {
                    command.Parameters.AddWithValue("orderProductId", orderProductId);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public OrderDto GetOrder(int orderId)
        {
            var selectQuery = """
                select
                    o."Id" "OrderId",
                    o."Created",
                    o."TotalCost",
                    c."Id" "ClientId",
                    c."Login",
                    c."FirstName",
                    c."LastName",
                    c."Address"
                from
                    "Orders" o
                    join "Clients" c on o."ClientId" = c."Id"
                where
                    o."Id" = @orderId
                """;

            // TODO: Добавить запросы на извлечение списка товаров и списка статусов

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                OrderDto result = null;

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("orderId", orderId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        result = new OrderDto
                        {
                            Id = reader.GetInt32(0),
                            CreatedAt = reader.GetDateTime(1).ToLocalTime(),
                            TotalCost = reader.GetDecimal(2),
                            ClientId = reader.GetInt32(3),
                            Client = new ClientDto
                            {
                                Id = reader.GetInt32(3),
                                Login = reader.GetString(4),
                                FirstName = reader.GetString(5),
                                LastName = reader.GetString(6),
                                Address = reader.GetString(7),
                            },
                            
                        };
                    }
                }

                // TODO: Добавить выборку списков товаров и статусов
                if (result is null) return null;
                result.Products = ReadOrderProducts(connection, orderId);
                result.Statuses = ReadOrderStatuses(connection, orderId);
                return result;
            }
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            var selectQuery = """
                select
                    o."Id" "OrderId",
                    o."Created",
                    o."TotalCost",
                    c."Id" "ClientId",
                    c."Login",
                    c."FirstName",
                    c."LastName",
                    c."Address"
                from
                    "Orders" o
                    join "Clients" c on o."ClientId" = c."Id"
                where
                    o."ClientId" = @clientId
                """;

            // TODO: Добавить запросы на извлечение списка товаров и списка статусов

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                var result = new List<OrderDto>();

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("clientId", clientId);

                    using (var reader = command.ExecuteReader())
                    {
                        while(reader.Read())
                            result.Add(new OrderDto
                            {
                                Id = reader.GetInt32(0),
                                CreatedAt = reader.GetDateTime(1).ToLocalTime(),
                                TotalCost = reader.GetDecimal(2),
                                ClientId = reader.GetInt32(3),
                                Client = new ClientDto
                                {
                                    Id = reader.GetInt32(3),
                                    Login = reader.GetString(4),
                                    FirstName = reader.GetString(5),
                                    LastName = reader.GetString(6),
                                    Address = reader.GetString(7),
                                },
                            });
                    }
                }

                // TODO: Добавить выборку списков товаров и статусов
                foreach(var order in result)
                {
                    order.Products = ReadOrderProducts(connection, order.Id);
                    order.Statuses = ReadOrderStatuses(connection, order.Id);
                }

                return result;
            }
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            var updateQuery = """
        update "Orders"
        set "ClientId" = @clientId,
            "Created" = @created,
            "TotalCost" = @totalCost
        where "Id" = @orderId
        """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(updateQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("orderId", orderDto.Id);
                    command.Parameters.AddWithValue("clientId", orderDto.ClientId);
                    command.Parameters.AddWithValue("created", orderDto.CreatedAt);
                    command.Parameters.AddWithValue("totalCost", orderDto.TotalCost);

                    return command.ExecuteNonQuery() > 0;
                }
            }

        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            var updateQuery = """
        update "OrderProducts"
        set "OrderId" = @orderId,
            "ProductId" = @productId,
            "Count" = @count,
            "Price" = @price
        where "Id" = @orderProductId
        """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(updateQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("orderProductId", orderProductDto.Id);
                    command.Parameters.AddWithValue("orderId", orderProductDto.OrderId);
                    command.Parameters.AddWithValue("productId", orderProductDto.ProductId);
                    command.Parameters.AddWithValue("count", orderProductDto.Count);
                    command.Parameters.AddWithValue("price", orderProductDto.Price);

                    return command.ExecuteNonQuery() > 0;
                }
            }

        }
        private static List<OrderProductDto> ReadOrderProducts(NpgsqlConnection connection, int orderId)
        {
            var query = """
        select "Id", "OrderId", "ProductId", "Count", "Price"
        from "OrderProducts"
        where "OrderId" = @orderId
        """;

            var products = new List<OrderProductDto>();

            using (var command = new NpgsqlCommand(query, connection) { CommandType = System.Data.CommandType.Text })
            {
                command.Parameters.AddWithValue("orderId", orderId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new OrderProductDto
                        {
                            Id = reader.GetInt32(0),
                            OrderId = reader.GetInt32(1),
                            ProductId = reader.GetInt32(2),
                            Count = reader.GetInt32(3),
                            Price = reader.GetDecimal(4),
                        });
                    }
                }
            }

            return products;
        }
        private static List<OrderStatusDto> ReadOrderStatuses(NpgsqlConnection connection, int orderId)
        {
            var query = """
        select os."Id", os."OrderId", s."Id", s."Status", s."OrderValue", os."Date"
        from "OrderStatuses" os
        join "Statuses" s on s."Id" = os."StatusId"
        where os."OrderId" = @orderId
        order by os."Date"
        """;

            var statuses = new List<OrderStatusDto>();

            using (var command = new NpgsqlCommand(query, connection) { CommandType = System.Data.CommandType.Text })
            {
                command.Parameters.AddWithValue("orderId", orderId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        statuses.Add(new OrderStatusDto
                        {
                            Id = reader.GetInt32(0),
                            OrderId = reader.GetInt32(1),
                            Status = new StatusDto
                            {
                                Id = reader.GetInt32(2),
                                StatusText = reader.GetString(3),
                                StatusValue = (OrderStatusEnum)reader.GetInt32(4),
                            },
                            Date = reader.GetDateTime(4).ToLocalTime(),
                        });
                    }
                }
            }

            return statuses;
        }
    }
}
