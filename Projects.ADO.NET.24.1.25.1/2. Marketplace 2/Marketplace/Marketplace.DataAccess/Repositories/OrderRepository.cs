using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System.Collections.Generic;

namespace Marketplace.DataAccess.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        public int AddOrderStatus(OrderStatusDto orderStatusDto)
        {
            var query = """insert into "OrderStatuses" ("OrderId", "StatusId", "Created") values (@orderId, @statusId, @created) returning "Id" """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("orderId", orderStatusDto.OrderId);
            command.Parameters.AddWithValue("statusId", orderStatusDto.Status.Id);
            command.Parameters.AddWithValue("created", orderStatusDto.Date);
            return (int)command.ExecuteScalar();
        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            var query = """insert into "OrderProducts" ("OrderId", "ProductId", "Count", "Price") values (@orderId, @productId, @count, @price) returning "Id" """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("orderId", orderProductDto.OrderId);
            command.Parameters.AddWithValue("productId", orderProductDto.ProductId);
            command.Parameters.AddWithValue("count", orderProductDto.Count);
            command.Parameters.AddWithValue("price", orderProductDto.Price);
            return (int)command.ExecuteScalar();
        }

        public int CreateOrder(OrderDto orderDto)
        {
            var query = """insert into "Orders" ("ClientId", "Created", "TotalCost") values (@clientId, @created, @totalCost) returning "Id" """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("clientId", orderDto.ClientId);
            command.Parameters.AddWithValue("created", orderDto.CreatedAt);
            command.Parameters.AddWithValue("totalCost", orderDto.TotalCost);
            return (int)command.ExecuteScalar();
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            var query = """delete from "OrderProducts" where "Id" = @id""";
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("id", orderProductId);
            return command.ExecuteNonQuery() == 1;
        }

        public OrderDto GetOrder(int orderId)
        {
            var query = """
                select o."Id", o."Created", o."TotalCost", c."Id", c."Login", c."FirstName", c."LastName", c."Address"
                from "Orders" o join "Clients" c on o."ClientId" = c."Id"
                where o."Id" = @orderId
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            OrderDto result = null;

            using (var command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("orderId", orderId);
                using var reader = command.ExecuteReader();
                if (!reader.Read()) return null;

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

            result.Products = GetOrderProducts(connection, orderId);
            result.Statuses = GetOrderStatuses(connection, orderId);
            return result;
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            var query = """select "Id", "ClientId", "Created", "TotalCost" from "Orders" where "ClientId" = @clientId order by "Created" desc""";
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            var result = new List<OrderDto>();

            using (var command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("clientId", clientId);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new OrderDto
                    {
                        Id = reader.GetInt32(0),
                        ClientId = reader.GetInt32(1),
                        CreatedAt = reader.GetDateTime(2).ToLocalTime(),
                        TotalCost = reader.GetDecimal(3)
                    });
                }
            }

            foreach (var order in result)
            {
                order.Products = GetOrderProducts(connection, order.Id);
                order.Statuses = GetOrderStatuses(connection, order.Id);
            }
            return result;
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            var query = """update "Orders" set "TotalCost" = @totalCost where "Id" = @id""";
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("id", orderDto.Id);
            command.Parameters.AddWithValue("totalCost", orderDto.TotalCost);
            return command.ExecuteNonQuery() == 1;
        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            var query = """update "OrderProducts" set "Count" = @count, "Price" = @price where "Id" = @id""";
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("id", orderProductDto.Id);
            command.Parameters.AddWithValue("count", orderProductDto.Count);
            command.Parameters.AddWithValue("price", orderProductDto.Price);
            return command.ExecuteNonQuery() == 1;
        }

        private List<OrderProductDto> GetOrderProducts(NpgsqlConnection connection, int orderId)
        {
            var query = """
                select op."Id", op."OrderId", op."ProductId", op."Count", op."Price", p."Name"
                from "OrderProducts" op join "Products" p on op."ProductId" = p."Id"
                where op."OrderId" = @orderId
                """;
            var list = new List<OrderProductDto>();
            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("orderId", orderId);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new OrderProductDto
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    Count = reader.GetInt32(3),
                    Price = reader.GetDecimal(4),
                    Product = new ProductDto { Id = reader.GetInt32(2), Name = reader.GetString(5) }
                });
            }
            return list;
        }

        private List<OrderStatusDto> GetOrderStatuses(NpgsqlConnection connection, int orderId)
        {
            var query = """
                select os."Id", os."OrderId", os."Created", s."Id", s."Name"
                from "OrderStatuses" os join "Statuses" s on os."StatusId" = s."Id"
                where os."OrderId" = @orderId order by os."Created" asc
                """;
            var list = new List<OrderStatusDto>();
            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("orderId", orderId);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new OrderStatusDto
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    Date = reader.GetDateTime(2).ToLocalTime(),
                    Status = new StatusDto { Id = reader.GetInt32(3) }

                });
            }
            return list;
        }
        
        public IEnumerable<OrderDto> GetAllOrders()
        {
            var query = """select "Id", "ClientId", "Created", "TotalCost" from "Orders" order by "Created" desc""";
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            var result = new List<OrderDto>();

            using (var command = new NpgsqlCommand(query, connection))
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new OrderDto
                    {
                        Id = reader.GetInt32(0),
                        ClientId = reader.GetInt32(1),
                        CreatedAt = reader.GetDateTime(2).ToLocalTime(),
                        TotalCost = reader.GetDecimal(3)
                    });
                }
            }

            foreach (var order in result)
            {
                order.Products = GetOrderProducts(connection, order.Id);
                order.Statuses = GetOrderStatuses(connection, order.Id);
            }
            return result;
        }

    }
}
