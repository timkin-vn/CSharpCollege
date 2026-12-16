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
            throw new NotImplementedException();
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

                return result;
            }
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            throw new NotImplementedException();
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
