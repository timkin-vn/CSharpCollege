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
            throw new NotImplementedException();
        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            throw new NotImplementedException();
        }

        public int CreateOrder(OrderDto orderDto)
        {
            var insertOrderQuery = """
                insert into "Orders" ("ClientId", "Date", "TotalCost")
                values (@clientId, @date, @totalCost)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertOrderQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("clientId", orderDto.Client.Id);
                    command.Parameters.AddWithValue("date", orderDto.CreatedAt);
                    command.Parameters.AddWithValue("totalCost", orderDto.TotalCost);

                    var insertResult = command.ExecuteScalar();
                    return (int)insertResult;
                }
            }
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            throw new NotImplementedException();
        }

        public OrderDto GetOrder(int orderId) => ReadOrders("o.\"Id\" = @id", orderId).FirstOrDefault();

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId) => ReadOrders("o.\"ClientId\" = @id", clientId);

        // condition — только константы из двух методов выше, значение передаётся параметром.
        private static List<OrderDto> ReadOrders(string condition, int id)
        {
            var query = $"""
                select
                    o."Id", o."Date", o."TotalCost", o."DeliveryAddress", o."Status",
                    c."Id", c."Login", c."FirstName", c."LastName", c."Address"
                from
                    "Orders" o
                    join "Clients" c on o."ClientId" = c."Id"
                where
                    {condition}
                order by o."Date" desc, o."Id" desc
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            var result = new List<OrderDto>();
            using (var command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("id", id);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var status = (OrderStatusEnum)reader.GetInt32(4);
                    result.Add(new OrderDto
                    {
                        Id = reader.GetInt32(0),
                        CreatedAt = reader.GetDateTime(1),
                        TotalCost = reader.GetDecimal(2),
                        DeliveryAddress = reader.GetString(3),
                        StatusName = status == OrderStatusEnum.Created ? "Создан" : status.ToString(),
                        Client = new ClientDto
                        {
                            Id = reader.GetInt32(5),
                            Login = reader.GetString(6),
                            FirstName = reader.GetString(7),
                            LastName = reader.GetString(8),
                            Address = reader.GetString(9),
                        },
                    });
                }
            }

            foreach (var order in result)
            {
                using var command = new NpgsqlCommand("""
                    select op."Id", op."ProductId", p."Name", op."Price", op."Count"
                    from "OrderProducts" op join "Products" p on p."Id" = op."ProductId"
                    where op."OrderId" = @id order by op."Id"
                    """, connection);
                command.Parameters.AddWithValue("id", order.Id);
                using var reader = command.ExecuteReader();
                var products = new List<OrderProductDto>();
                while (reader.Read())
                {
                    products.Add(new OrderProductDto
                    {
                        Id = reader.GetInt32(0),
                        OrderId = order.Id,
                        ProductId = reader.GetInt32(1),
                        ProductName = reader.GetString(2),
                        Price = reader.GetDecimal(3),
                        Count = reader.GetInt32(4),
                    });
                }

                order.Products = products;
            }

            return result;
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            throw new NotImplementedException();
        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            throw new NotImplementedException();
        }
    }
}
