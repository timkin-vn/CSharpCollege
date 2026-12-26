using System.Data;
using Dapper;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using Marketplace.Common.Helpers;
using Marketplace.DataAccess.Dapper.Infrastructure;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class OrderRepositoryDapper : IOrderRepository
    {
        public int CreateOrder(OrderDto order)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<int>("""
                insert into "Orders" ("ClientId", "TotalCost", "CreatedAt", "DeliveryAddress")
                values (@clientId, @TotalCost, @createdAt, @address) returning "Id"
                """, new
            {
                clientId = order.Client.Id, order.TotalCost, createdAt = order.CreatedAt.ToUniversalTime(),
                address = order.DeliveryAddress ?? string.Empty,
            });
        }

        public bool UpdateOrder(OrderDto order)
        {
            using var db = Db.Open();
            return db.Execute(
                """update "Orders" set "TotalCost" = @TotalCost, "DeliveryAddress" = @address where "Id" = @Id""",
                new { order.Id, order.TotalCost, address = order.DeliveryAddress ?? string.Empty }) > 0;
        }

        public int AddProductToOrder(OrderProductDto line)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<int>("""
                insert into "OrderProducts" ("OrderId", "ProductId", "Price", "Count")
                values (@OrderId, @ProductId, @Price, @Count) returning "Id"
                """, line);
        }

        public bool UpdateOrderProduct(OrderProductDto line)
        {
            using var db = Db.Open();
            return db.Execute("""update "OrderProducts" set "Price" = @Price, "Count" = @Count where "Id" = @Id""", line) > 0;
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            using var db = Db.Open();
            return db.Execute("""delete from "OrderProducts" where "Id" = @orderProductId""", new { orderProductId }) > 0;
        }

        public int AddOrderStatus(OrderStatusDto status)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<int>("""
                insert into "OrderStatuses" ("OrderId", "StatusId", "Date")
                select @OrderId, "Id", @date from "Statuses" where "Value" = @value order by "Id" limit 1
                returning "Id"
                """, new { status.OrderId, date = status.Date.ToUniversalTime(), value = (int)status.Status });
        }

        public OrderDto GetOrder(int orderId) => Load("""o."Id" = @id""", orderId).FirstOrDefault()!;

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId) => Load("""o."ClientId" = @id""", clientId);

        // condition задаётся только константами внутри слоя, значение передаётся параметром.
        internal static List<OrderDto> Load(string condition, int id)
        {
            using var db = Db.Open();
            var orders = db.Query<OrderDto, ClientDto, OrderDto>($"""
                select o."Id", o."TotalCost", o."CreatedAt", o."DeliveryAddress", i."IssuedAt" "InvoiceIssuedAt", i."PaidAt",
                    c."Id", c."Login", c."FirstName", c."LastName", c."Address"
                from "Orders" o
                    join "Clients" c on c."Id" = o."ClientId"
                    left join "Invoices" i on i."OrderId" = o."Id"
                where {condition}
                order by o."CreatedAt" desc, o."Id" desc
                """, (o, c) =>
            {
                o.Client = c;
                return o;
            }, new { id }, splitOn: "Id").ToList();

            foreach (var order in orders)
            {
                order.CreatedAt = order.CreatedAt.ToLocalTime();
                order.InvoiceIssuedAt = order.InvoiceIssuedAt?.ToLocalTime();
                order.PaidAt = order.PaidAt?.ToLocalTime();
                order.Products = db.Query<OrderProductDto>("""
                    select op."Id", op."OrderId", op."ProductId", p."Name" "ProductName", op."Price", op."Count", op."Discount"
                    from "OrderProducts" op join "Products" p on p."Id" = op."ProductId"
                    where op."OrderId" = @Id order by op."Id"
                    """, new { order.Id }).ToList();
                var last = db.ExecuteScalar<int?>("""
                    select s."Value" from "OrderStatuses" os join "Statuses" s on s."Id" = os."StatusId"
                    where os."OrderId" = @Id order by os."Date" desc, os."Id" desc limit 1
                    """, new { order.Id });
                order.CurrentStatus = (OrderStatusEnum)(last ?? (int)OrderStatusEnum.Created);
                order.StatusName = EnumHelper.GetDescription(order.CurrentStatus);
            }

            return orders;
        }
    }
}
