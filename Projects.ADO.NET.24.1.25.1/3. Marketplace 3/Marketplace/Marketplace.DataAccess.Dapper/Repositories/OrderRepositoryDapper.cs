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
            var insertQuery  ="""
                insert into "OrderStatuses" ("OrderId", "StatusId", "Date")
                values (@orderId, @statusId, @date) returning "Id";

                """;
            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.ExecuteScalar<int>(insertQuery, orderStatusDto);
            }
        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            var insertQuery = """
                insert into "OrderProducts" ("OrderId", "ProductId", "Count", "Price")
                values (@orderId, @productId, @count, @price) returning "Id";

                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.ExecuteScalar<int>(insertQuery, orderProductDto);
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
            var deleteQuery = """
                delete from "OrderProducts"
                where "Id" = @orderProductId
                """;
            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Execute(deleteQuery, new { orderProductId }) > 0;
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
            var productsQuery = """
                select op."Id", op."OrderId", p."Name", p."Description", op."Count", op."Price"
                from "OrderProducts" op
                join "Products" p on op."ProductId" = p."Id"
                where op."OrderId" = @orderId;
                """;
            var statusesQuery = """
                select "Id", "OrderId", "StatusId", "Date"
                from "OrderStatuses"
                where "OrderId" = @orderId
                order by "Date" asc;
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
                var products = connection.Query<OrderProductsWithName>(productsQuery, new
                {
                    orderId
                });
                if (products == null) return null;
                var statuses = connection.Query<OrderStatusDto>(statusesQuery, new
                {
                    orderId
                });
                if (statuses == null) return null;
                var result = ToDto(pc);

                result.Products = products.Select(ToDto).ToList();
                result.Statuses = statuses.ToList();
                // TODO: Добавить выборку списков товаров и статусов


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
            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                var rows = connection.Query<OrderWithClient>(selectQuery, new
                {
                    clientId
                });
                return rows.Select(ToDto).ToList();
            }
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            var updateQuery = """
                update "Orders"
                set "ClientId" = @ClientId,
                "Created" = @clientId,
                "TotalCost" = @totalCost
                where "Id" = @Id;
                """;
            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Execute(updateQuery, orderDto) > 0;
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
                """;
            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Execute(updateQuery, orderProductDto) > 0;
            }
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
        private OrderProductDto ToDto(OrderProductsWithName p, int orderId) => new OrderProductDto
        {
            Id = p.OrderProductId,
            OrderId = orderId,
            ProductId= p.ProductId,
            Count = p.Count,
            Price = p.Price,
            
        };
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
        private class OrderProductsWithName
        {
            public int OrderProductId { get; set; }
            public int ProductId { get; set; }
            public int Count { get; set; }
            public decimal Price { get; set; }
            public string Name { get; set; }
            public string Decription { get; set; }
        }
    }
}
