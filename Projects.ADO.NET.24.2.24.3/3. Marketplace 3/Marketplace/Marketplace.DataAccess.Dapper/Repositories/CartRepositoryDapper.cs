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
    public class CartRepositoryDapper : ICartRepository
    {
        private const string SelectItems = """
            select ci."ProductId", p."Name" "ProductName", ci."Price", ci."Count",
                coalesce((select x."Price" from "ProductPrices" x where x."ProductId" = p."Id"
                    order by x."Date" desc, x."Id" desc limit 1), 0) "CurrentPrice",
                coalesce((select x."Count" from "ProductCounts" x where x."ProductId" = p."Id"
                    order by x."Date" desc, x."Id" desc limit 1), 0) "Stock",
                (p."IsActive" and not p."IsDeleted" and c."IsActive") "IsAvailable"
            from "CartItems" ci
                join "Products" p on p."Id" = ci."ProductId"
                join "Categories" c on c."Id" = p."CategoryId"
            where ci."ClientId" = @clientId
            order by ci."AddedAt", ci."Id"
            """;

        private const string History = """
            insert into "CartPriceHistory" ("ClientId", "ProductId", "OldPrice", "NewPrice", "Date")
            values (@clientId, @productId, @oldPrice, @newPrice, now())
            """;

        private const string ItemFilter = """where "ClientId" = @clientId and "ProductId" = @productId""";

        public IReadOnlyList<CartItem> GetItems(int clientId)
        {
            using var db = Db.Open();
            return db.Query<CartItem>(SelectItems, new { clientId }).ToList();
        }

        public bool Add(int clientId, int productId, int count, decimal price)
        {
            using var db = Db.Open();
            using var tx = db.BeginTransaction();
            var oldPrice = db.ExecuteScalar<decimal?>(
                $"""select "Price" from "CartItems" {ItemFilter} for update""", new { clientId, productId }, tx);
            db.Execute("""
                insert into "CartItems" ("ClientId", "ProductId", "Price", "Count", "AddedAt")
                values (@clientId, @productId, @price, @count, now())
                on conflict ("ClientId", "ProductId")
                do update set "Count" = "CartItems"."Count" + excluded."Count", "Price" = excluded."Price"
                """, new { clientId, productId, price, count }, tx);

            var changed = oldPrice != null && oldPrice != price;
            if (changed)
            {
                db.Execute(History, new { clientId, productId, oldPrice, newPrice = price }, tx);
            }

            tx.Commit();
            return changed;
        }

        public void SetCount(int clientId, int productId, int count)
        {
            using var db = Db.Open();
            db.Execute($"""update "CartItems" set "Count" = @count {ItemFilter}""", new { clientId, productId, count });
        }

        public void Remove(int clientId, int productId)
        {
            using var db = Db.Open();
            db.Execute($"""delete from "CartItems" {ItemFilter}""", new { clientId, productId });
        }

        public void AcceptCurrentPrices(int clientId)
        {
            using var db = Db.Open();
            using var tx = db.BeginTransaction();
            foreach (var item in db.Query<CartItem>(SelectItems, new { clientId }, tx).Where(i => i.PriceChanged).ToList())
            {
                var p = new { clientId, productId = item.ProductId, oldPrice = item.Price, newPrice = item.CurrentPrice };
                db.Execute($"""update "CartItems" set "Price" = @newPrice {ItemFilter}""", p, tx);
                db.Execute(History, p, tx);
            }

            tx.Commit();
        }

        public int PlaceOrder(int clientId, string deliveryAddress, decimal expectedTotal)
        {
            using var db = Db.Open();
            using var tx = db.BeginTransaction();

            // Блокируем товары корзины, чтобы два заказа не списали один остаток дважды.
            db.Execute("""
                select "Id" from "Products"
                where "Id" in (select "ProductId" from "CartItems" where "ClientId" = @clientId)
                order by "Id" for update
                """, new { clientId }, tx);

            var items = db.Query<CartItem>(SelectItems, new { clientId }, tx).ToList();
            if (items.Count == 0)
            {
                throw new ServiceValidationException("Корзина пуста.");
            }

            var problems = items.Where(i => i.Warning.Length > 0).Select(i => $"{i.ProductName}: {i.Warning}").ToList();
            if (problems.Count > 0)
            {
                throw new ServiceValidationException(problems);
            }

            var percent = LoyaltyProgram.Percent(OrderWorkflowRepositoryDapper.RedeemedTotal(db, clientId, tx));
            var total = LoyaltyProgram.Total(items, percent);
            if (total != expectedTotal)
            {
                throw new ServiceValidationException("Корзина или скидка изменились. Проверьте заказ ещё раз.");
            }

            var orderId = db.ExecuteScalar<int>("""
                insert into "Orders" ("ClientId", "TotalCost", "CreatedAt", "DeliveryAddress")
                values (@clientId, @total, now(), @deliveryAddress) returning "Id"
                """, new { clientId, total, deliveryAddress }, tx);

            foreach (var item in items)
            {
                var discount = LoyaltyProgram.UnitDiscount(item.Price, percent);
                db.Execute("""
                    insert into "OrderProducts" ("OrderId", "ProductId", "Price", "Count", "Discount")
                    values (@orderId, @ProductId, @price, @Count, @discount);
                    insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
                    values (@ProductId, @left, now(), @reason)
                    """, new
                {
                    orderId, item.ProductId, price = item.Price - discount, item.Count, discount,
                    left = item.Stock - item.Count, reason = $"Заказ №{orderId}",
                }, tx);
            }

            OrderWorkflowRepositoryDapper.AddStatus(db, orderId, OrderStatusEnum.Created, tx);
            db.Execute("""delete from "CartItems" where "ClientId" = @clientId""", new { clientId }, tx);
            tx.Commit();
            return orderId;
        }
    }
}
