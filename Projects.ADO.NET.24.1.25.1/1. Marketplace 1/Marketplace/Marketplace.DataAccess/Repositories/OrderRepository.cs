using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;

namespace Marketplace.DataAccess.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        public int AddOrderStatus(OrderStatusDto orderStatusDto)
        {
            const string query = """
        insert into "OrderStatuses" ("OrderId", "StatusId", "Date")
        values (@orderId, @statusId, @Date)
        returning "Id";
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("orderId", orderStatusDto.OrderId);
            command.Parameters.AddWithValue("statusId", orderStatusDto.Status.Id);
            command.Parameters.AddWithValue("Date", orderStatusDto.Date);

            return Convert.ToInt32(command.ExecuteScalar());

        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            const string query = """
        insert into "OrderProducts" ("OrderId", "ProductId", "Count", "Price")
        values (@orderId, @productId, @count, @price)
        returning "Id";
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("orderId", orderProductDto.OrderId);
            command.Parameters.AddWithValue("productId", orderProductDto.ProductId);
            command.Parameters.AddWithValue("count", orderProductDto.Count);
            command.Parameters.AddWithValue("price", orderProductDto.Price);

            return (int)command.ExecuteScalar();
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
            const string query = """
        delete from "OrderProducts"
        where "Id" = @orderProductId;
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("orderProductId", orderProductId);

            return command.ExecuteNonQuery() > 0;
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
                            }
                        };
                    }
                }

                // TODO: Добавить выборку списков товаров и статусов
                result.Statuses = ReadOrderStatuses(result.Id);
                result.Products = ReadOrderProducts(result.Id);
                return result;
            }
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            const string query = """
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

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("clientId", clientId);

            using var reader = command.ExecuteReader();
            var orders = new List<OrderDto>();

            while (reader.Read())
            {
                orders.Add(new OrderDto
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
                        Address = reader.IsDBNull(7) ? null : reader.GetString(7),
                    }
                });
            }
            foreach(var order in orders)
            {
                order.Statuses = ReadOrderStatuses(order.Id);
                order.Products = ReadOrderProducts(order.Id);
            }
            return orders;

        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            const string query = """
        update "Orders"
        set
            "ClientId" = @clientId,
            "Created" = @created,
            "TotalCost" = @totalCost
        where
            "Id" = @orderId;
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("clientId", orderDto.ClientId);
            command.Parameters.AddWithValue("created", orderDto.CreatedAt);
            command.Parameters.AddWithValue("totalCost", orderDto.TotalCost);
            command.Parameters.AddWithValue("orderId", orderDto.Id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            const string query = """
        update "OrderProducts"
        set
            "OrderId" = @orderId,
            "ProductId" = @productId,
            "Count" = @count,
            "Price" = @price
        where
            "Id" = @orderProductId;
        """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection) { CommandType = CommandType.Text };
            command.Parameters.AddWithValue("orderId", orderProductDto.OrderId);
            command.Parameters.AddWithValue("productId", orderProductDto.ProductId);
            command.Parameters.AddWithValue("count", orderProductDto.Count);
            command.Parameters.AddWithValue("price", orderProductDto.Price);
            command.Parameters.AddWithValue("orderProductId", orderProductDto.Id);

            return command.ExecuteNonQuery() > 0;
        }

        private static IEnumerable<OrderStatusDto> ReadOrderStatuses(int orderId)
        {
            const string query = """
                select os."Id" "OrderStatusId",
                os."OrderId",
                s."Id" "StatusId",
                s."Status",
                s."OrderValue",
                os."Date"
                from "OrderStatuses" os
                join "Statuses" s on s."Id" = os."StatusId"
                where os."OrderId" = @orderId
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(query, connection)
            {
                CommandType = CommandType.Text
            };
            command.Parameters.AddWithValue("orderId", orderId);
            using var reader = command.ExecuteReader();
            while(reader.Read())
            {
                yield return new OrderStatusDto
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    Status = new()
                    {
                        Id = reader.GetInt32(2),
                        StatusText = reader.GetString(3),
                        StatusValue = (OrderStatusEnum)reader.GetInt32(4)
                    },
                    Date = reader.GetDateTime(5).ToLocalTime(),
                };
            }
        }
        private static IEnumerable<OrderProductDto> ReadOrderProducts(int orderId)
        {
            const string query = """
                select op."Id" "OrderProductId",
                op."OrderId",
                op."ProductId",
                op."Price",
                op."Count"
                from "OrderProducts" op
                where op."OrderId" = @orderId
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()); connection.Open();
            using var command = new NpgsqlCommand(query, connection)
            {
                CommandType = CommandType.Text
            };
            command.Parameters.AddWithValue($"orderId", orderId);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                yield return new()
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    Price = reader.GetDecimal(3),
                    Count = reader.GetInt32(4)
                };
            }
        }

    }
}
