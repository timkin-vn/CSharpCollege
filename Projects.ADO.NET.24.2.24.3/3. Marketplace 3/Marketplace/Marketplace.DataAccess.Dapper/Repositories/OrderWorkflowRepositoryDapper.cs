using System.Data;
using Dapper;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using Marketplace.DataAccess.Dapper.Infrastructure;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class OrderWorkflowRepositoryDapper : IOrderWorkflowRepository
    {
        public IReadOnlyList<OrderDto> GetAll() => OrderRepositoryDapper.Load("""o."Id" > @id""", 0);

        public decimal GetRedeemedTotal(int clientId)
        {
            using var db = Db.Open();
            return RedeemedTotal(db, clientId);
        }

        public void Transition(int orderId, IReadOnlyCollection<OrderStatusEnum> from,
            IReadOnlyList<OrderStatusEnum> to, bool returnStock)
        {
            using var db = Db.Open();
            using var tx = db.BeginTransaction();

            // Блокировка заказа не даёт выполнить одно действие дважды.
            var total = db.ExecuteScalar<decimal?>(
                """select "TotalCost" from "Orders" where "Id" = @orderId for update""", new { orderId }, tx)
                ?? throw new ServiceValidationException("Заказ не найден.");
            var last = db.ExecuteScalar<int?>("""
                select s."Value" from "OrderStatuses" os join "Statuses" s on s."Id" = os."StatusId"
                where os."OrderId" = @orderId order by os."Date" desc, os."Id" desc limit 1
                """, new { orderId }, tx);
            if (!from.Contains((OrderStatusEnum)(last ?? (int)OrderStatusEnum.Created)))
            {
                throw new ServiceValidationException("Статус заказа уже изменился. Обновите страницу.");
            }

            foreach (var status in to)
            {
                AddStatus(db, orderId, status, tx);
            }

            if (to.Contains(OrderStatusEnum.InvoiceIssued))
            {
                db.Execute("""insert into "Invoices" ("OrderId", "Amount", "IssuedAt") values (@orderId, @total, now())""",
                    new { orderId, total }, tx);
            }

            if (to.Contains(OrderStatusEnum.Paid))
            {
                db.Execute("""update "Invoices" set "PaidAt" = now() where "OrderId" = @orderId""", new { orderId }, tx);
            }

            if (returnStock)
            {
                // Отмена или отказ: товары возвращаются на склад.
                db.Execute("""
                    select "Id" from "Products"
                    where "Id" in (select "ProductId" from "OrderProducts" where "OrderId" = @orderId)
                    order by "Id" for update
                    """, new { orderId }, tx);
                db.Execute("""
                    insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
                    select l."ProductId",
                        coalesce((select x."Count" from "ProductCounts" x where x."ProductId" = l."ProductId"
                            order by x."Date" desc, x."Id" desc limit 1), 0) + l.quantity,
                        now(), @reason
                    from (select "ProductId", sum("Count")::int quantity from "OrderProducts"
                          where "OrderId" = @orderId group by "ProductId") l
                    """, new { orderId, reason = $"Возврат по заказу №{orderId}" }, tx);
            }

            tx.Commit();
        }

        internal static void AddStatus(IDbConnection db, int orderId, OrderStatusEnum status, IDbTransaction tx) =>
            db.Execute("""
                insert into "OrderStatuses" ("OrderId", "StatusId", "Date")
                select @orderId, "Id", clock_timestamp() from "Statuses" where "Value" = @value order by "Id" limit 1
                """, new { orderId, value = (int)status }, tx);

        // Выкуп = сумма оплаченных заказов.
        internal static decimal RedeemedTotal(IDbConnection db, int clientId, IDbTransaction? tx = null) =>
            db.ExecuteScalar<decimal>("""
                select coalesce(sum(o."TotalCost"), 0) from "Orders" o
                    join "Invoices" i on i."OrderId" = o."Id"
                where o."ClientId" = @clientId and i."PaidAt" is not null
                """, new { clientId }, tx);
    }
}
