using Dapper;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class OrderRepositoryDapper : IOrderRepository
    {
        public int AddOrderStatus(OrderStatusDto orderStatusDto)
        {
            var insertQuery = """
                insert into "OrderStatuses" ("OrderId", "StatusId", "Created")
                values (@OrderId, @StatusId, @Date)
                returning "Id"
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.ExecuteScalar<int>(insertQuery, new
            {
                orderStatusDto.OrderId,
                StatusId = orderStatusDto.Status.Id,
                orderStatusDto.Date
            });
        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            var insertQuery = """
                insert into "OrderProducts" ("OrderId", "ProductId", "Count", "Price")
                values (@OrderId, @ProductId, @Count, @Price)
                returning "Id"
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

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.ExecuteScalar<int>(insertQuery, new
            {
                ClientId = orderDto.Client?.Id ?? orderDto.ClientId,
                orderDto.CreatedAt,
                orderDto.TotalCost
            });
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            var deleteQuery = """delete from "OrderProducts" where "Id" = @orderProductId""";

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(deleteQuery, new { orderProductId }) > 0;
        }

        public OrderDto GetOrder(int orderId)
        {
            var selectQuery = """
                select o."Id" "OrderId", o."Created", o."TotalCost",
                       c."Id" "ClientId", c."Login", c."FirstName", c."LastName", c."Address"
                from "Orders" o join "Clients" c on o."ClientId" = c."Id"
                where o."Id" = @orderId
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            var oc = connection.Query<OrderWithClient>(selectQuery, new { orderId }).FirstOrDefault();
            if (oc == null) return null;

            var dto = ToDto(oc);
            FillOrderDetails(connection, dto);
            return dto;
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            var selectQuery = """
                select o."Id" "OrderId", o."Created", o."TotalCost",
                       c."Id" "ClientId", c."Login", c."FirstName", c."LastName", c."Address"
                from "Orders" o join "Clients" c on o."ClientId" = c."Id"
                where o."ClientId" = @clientId
                order by o."Created" desc
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            var rows = connection.Query<OrderWithClient>(selectQuery, new { clientId }).ToList();

            var result = new List<OrderDto>();
            foreach (var oc in rows)
            {
                var dto = ToDto(oc);
                FillOrderDetails(connection, dto);
                result.Add(dto);
            }
            return result;
        }

        public IEnumerable<OrderDto> GetAllOrders()
        {
            var selectQuery = """
                select o."Id" "OrderId", o."Created", o."TotalCost",
                       c."Id" "ClientId", c."Login", c."FirstName", c."LastName", c."Address"
                from "Orders" o join "Clients" c on o."ClientId" = c."Id"
                order by o."Created" desc
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            var rows = connection.Query<OrderWithClient>(selectQuery).ToList();

            var result = new List<OrderDto>();
            foreach (var oc in rows)
            {
                var dto = ToDto(oc);
                FillOrderDetails(connection, dto);
                result.Add(dto);
            }
            return result;
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            var updateQuery = """update "Orders" set "TotalCost" = @TotalCost where "Id" = @Id""";

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(updateQuery, orderDto) > 0;
        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            var updateQuery = """update "OrderProducts" set "Count" = @Count, "Price" = @Price where "Id" = @Id""";

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(updateQuery, orderProductDto) > 0;
        }

        private void FillOrderDetails(NpgsqlConnection connection, OrderDto dto)
        {
            var productsQuery = """
                select op."Id", op."OrderId", op."ProductId", op."Count", op."Price", p."Name" "ProductName"
                from "OrderProducts" op join "Products" p on op."ProductId" = p."Id"
                where op."OrderId" = @orderId
                """;

            var prodRows = connection.Query<OrderProductRow>(productsQuery, new { orderId = dto.Id }).ToList();
            dto.Products = prodRows.Select(r => new OrderProductDto
            {
                Id = r.Id,
                OrderId = r.OrderId,
                ProductId = r.ProductId,
                Count = r.Count,
                Price = r.Price,
                Product = new ProductDto { Id = r.ProductId, Name = r.ProductName }
            }).ToList();

            var statusQuery = """
                select os."Id", os."OrderId", os."Created", s."Id" "StatusId"
                from "OrderStatuses" os join "Statuses" s on os."StatusId" = s."Id"
                where os."OrderId" = @orderId
                order by os."Created" asc
                """;

            var statusRows = connection.Query<OrderStatusRow>(statusQuery, new { orderId = dto.Id }).ToList();
            dto.Statuses = statusRows.Select(r => new OrderStatusDto
            {
                Id = r.Id,
                OrderId = r.OrderId,
                Date = r.Created.ToLocalTime(),
                Status = new StatusDto { Id = r.StatusId }
            }).ToList();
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
                }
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

        private class OrderProductRow
        {
            public int Id { get; set; }
            public int OrderId { get; set; }
            public int ProductId { get; set; }
            public int Count { get; set; }
            public decimal Price { get; set; }
            public string ProductName { get; set; }
        }

        private class OrderStatusRow
        {
            public int Id { get; set; }
            public int OrderId { get; set; }
            public DateTime Created { get; set; }
            public int StatusId { get; set; }
        }
    }
}
