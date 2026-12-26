using Dapper;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class OrderRepositoryDapper : IOrderRepository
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
                values (@ClientId, @CreatedAt, @TotalCost)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.ExecuteScalar<int>(insertQuery, orderDto);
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
                var pc = connection.Query<OrderWithClient>(selectQuery, new { orderId, }).FirstOrDefault();
                if (pc == null)
                {
                    return null;
                }

                var result = ToDto(pc);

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

        private OrderDto ToDto(OrderWithClient oc)
        {
            return new OrderDto
            {
                Id = oc.OrderId,
                CreatedAt = oc.Created.ToLocalTime(),
                TotalCost = oc.TotalCost,
                ClientId = oc.ClientId,
                Client = new ClientDto
                {
                    Id = oc.ClientId,
                    Login = oc.Login,
                    FirstName = oc.FirstName,
                    LastName = oc.LastName,
                    Address = oc.Address,
                },
            };
        }

        private class OrderWithClient
        {
            public int OrderId { get; set; }

            public DateTime Created { get; set; }

            public decimal TotalCost { get; set; }

            public int ClientId { get; set; }

            public string Login { get; set; }

            public string FirstName { get; set; }

            public string LastName { get; set; }

            public string Address { get; set; }
        }
    }
}
