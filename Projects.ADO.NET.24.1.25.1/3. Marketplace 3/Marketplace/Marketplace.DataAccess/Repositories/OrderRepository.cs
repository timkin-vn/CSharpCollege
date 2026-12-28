using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels.Enums;


namespace Marketplace.DataAccess.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        public int CreateOrder(OrderDto orderDto)
        {
            var insertQuery = """
                insert into "Orders" ("ClientId", "Created", "TotalCost")
                values (@clientId, @created, @totalCost)
                returning "Id"
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(insertQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("clientId", orderDto.ClientId);
            command.Parameters.AddWithValue("created", orderDto.CreatedAt);
            command.Parameters.AddWithValue("totalCost", orderDto.TotalCost);

            return (int)command.ExecuteScalar()!;
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            var updateQuery = """
                update "Orders"
                set
                    "ClientId" = @clientId,
                    "Created" = @created,
                    "TotalCost" = @totalCost
                where
                    "Id" = @orderId
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(updateQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("orderId", orderDto.Id);
            command.Parameters.AddWithValue("clientId", orderDto.ClientId);
            command.Parameters.AddWithValue("created", orderDto.CreatedAt);
            command.Parameters.AddWithValue("totalCost", orderDto.TotalCost);

            return command.ExecuteNonQuery() == 1;
        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            var insertQuery = """
                insert into "OrderProducts" ("OrderId", "ProductId", "Count", "Price")
                values (@orderId, @productId, @count, @price)
                returning "Id"
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(insertQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("orderId", orderProductDto.OrderId);
            command.Parameters.AddWithValue("productId", orderProductDto.ProductId);
            command.Parameters.AddWithValue("count", orderProductDto.Count);
            command.Parameters.AddWithValue("price", orderProductDto.Price);

            return (int)command.ExecuteScalar()!;
        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            var updateQuery = """
                update "OrderProducts"
                set
                    "ProductId" = @productId,
                    "Count" = @count,
                    "Price" = @price
                where
                    "Id" = @orderProductId
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(updateQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("orderProductId", orderProductDto.Id);
            command.Parameters.AddWithValue("productId", orderProductDto.ProductId);
            command.Parameters.AddWithValue("count", orderProductDto.Count);
            command.Parameters.AddWithValue("price", orderProductDto.Price);

            return command.ExecuteNonQuery() == 1;
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            var deleteQuery = """
                delete from "OrderProducts"
                where "Id" = @orderProductId
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(deleteQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("orderProductId", orderProductId);

            return command.ExecuteNonQuery() == 1;
        }

        public int AddOrderStatus(OrderStatusDto orderStatusDto)
        {
            if (orderStatusDto.Status == null)
            {
                throw new ArgumentException("Status must be set", nameof(orderStatusDto));
            }

            var insertQuery = """
                insert into "OrderStatuses" ("OrderId", "StatusId", "Date")
                values (@orderId, @statusId, @date)
                returning "Id"
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(insertQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("orderId", orderStatusDto.OrderId);
            command.Parameters.AddWithValue("statusId", orderStatusDto.Status.Id);
            command.Parameters.AddWithValue("date", orderStatusDto.Date);

            return (int)command.ExecuteScalar()!;
        }

        public OrderDto GetOrder(int orderId)
        {
            var orders = LoadOrders("""
                select
                    o."Id",
                    o."Created",
                    o."TotalCost",
                    c."Id",
                    c."Login",
                    c."FirstName",
                    c."LastName",
                    c."Address"
                from
                    "Orders" o
                    join "Clients" c on o."ClientId" = c."Id"
                where
                    o."Id" = @orderId
                """, ("orderId", orderId));

            return orders.FirstOrDefault()!;
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            return LoadOrders("""
                select
                    o."Id",
                    o."Created",
                    o."TotalCost",
                    c."Id",
                    c."Login",
                    c."FirstName",
                    c."LastName",
                    c."Address"
                from
                    "Orders" o
                    join "Clients" c on o."ClientId" = c."Id"
                where
                    o."ClientId" = @clientId
                order by o."Id"
                """, ("clientId", clientId));
        }

        private List<OrderDto> LoadOrders(string query, params (string Name, object Value)[] parameters)
        {
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            var orders = new List<OrderDto>();

            using (var command = new NpgsqlCommand(query, connection)
            {
                CommandType = System.Data.CommandType.Text
            })
            {
                foreach (var (name, value) in parameters)
                {
                    command.Parameters.AddWithValue(name, value);
                }

                using var reader = command.ExecuteReader();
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
                            Address = reader.GetString(7),
                        },
                        Products = new List<OrderProductDto>(),
                        Statuses = new List<OrderStatusDto>(),
                    });
                }
            }

            if (orders.Count == 0)
            {
                return orders;
            }

            var orderIds = orders.Select(o => o.Id).ToArray();

            var productsByOrder = LoadOrderProducts(orderIds, connection);
            var statusesByOrder = LoadOrderStatuses(orderIds, connection);

            foreach (var order in orders)
            {
                if (productsByOrder.TryGetValue(order.Id, out var products))
                {
                    order.Products = products;
                }

                if (statusesByOrder.TryGetValue(order.Id, out var statuses))
                {
                    order.Statuses = statuses;
                }
            }

            return orders;
        }

        private static Dictionary<int, List<OrderProductDto>> LoadOrderProducts(int[] orderIds, NpgsqlConnection connection)
        {
            var productsQuery = """
                select
                    op."Id",
                    op."OrderId",
                    op."ProductId",
                    op."Count",
                    op."Price",
                    p."Id",
                    p."Name",
                    p."Description",
                    c."Id",
                    c."Name"
                from
                    "OrderProducts" op
                    join "Products" p on op."ProductId" = p."Id"
                    join "Categories" c on p."CategoryId" = c."Id"
                where
                    op."OrderId" = any(@orderIds)
                order by op."Id"
                """;

            var result = new Dictionary<int, List<OrderProductDto>>();

            using var command = new NpgsqlCommand(productsQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("orderIds", orderIds);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var orderId = reader.GetInt32(1);
                var dto = new OrderProductDto
                {
                    Id = reader.GetInt32(0),
                    OrderId = orderId,
                    ProductId = reader.GetInt32(2),
                    Count = reader.GetInt32(3),
                    Price = reader.GetDecimal(4),
                    Product = new ProductDto
                    {
                        Id = reader.GetInt32(5),
                        Name = reader.GetString(6),
                        Description = reader.GetString(7),
                        Category = new ProductCategoryDto
                        {
                            Id = reader.GetInt32(8),
                            CategoryName = reader.GetString(9),
                        },
                        Prices = new List<ProductPriceDto>(),
                        Counts = new List<ProductCountDto>(),
                    }
                };

                if (!result.TryGetValue(orderId, out var list))
                {
                    list = new List<OrderProductDto>();
                    result[orderId] = list;
                }

                list.Add(dto);
            }

            return result;
        }

        private static Dictionary<int, List<OrderStatusDto>> LoadOrderStatuses(int[] orderIds, NpgsqlConnection connection)
        {
            var statusesQuery = """
                select
                    os."Id",
                    os."OrderId",
                    os."Date",
                    s."Id",
                    s."StatusText",
                    s."StatusValue"
                from
                    "OrderStatuses" os
                    join "Statuses" s on os."StatusId" = s."Id"
                where
                    os."OrderId" = any(@orderIds)
                order by os."Id"
                """;

            var result = new Dictionary<int, List<OrderStatusDto>>();

            using var command = new NpgsqlCommand(statusesQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("orderIds", orderIds);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var orderId = reader.GetInt32(1);
                var dto = new OrderStatusDto
                {
                    Id = reader.GetInt32(0),
                    OrderId = orderId,
                    Date = reader.GetDateTime(2).ToLocalTime(),
                    Status = new StatusDto
                    {
                        Id = reader.GetInt32(3),
                        StatusText = reader.GetString(4),
                        StatusValue = (OrderStatusEnum)reader.GetInt32(5),
                    }
                };

                if (!result.TryGetValue(orderId, out var list))
                {
                    list = new List<OrderStatusDto>();
                    result[orderId] = list;
                }

                list.Add(dto);
            }

            return result;
        }
    }
}