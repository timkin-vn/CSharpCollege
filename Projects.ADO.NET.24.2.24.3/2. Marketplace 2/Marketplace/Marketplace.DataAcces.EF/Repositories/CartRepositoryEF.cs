using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.DataContext;
using Marketplace.DataAcces.EF.Entities;
using Microsoft.EntityFrameworkCore;
using ProductCount = Marketplace.DataAcces.EF.Entities.ProductCount;
using ProductPrice = Marketplace.DataAcces.EF.Entities.ProductPrice;
using ProductImage = Marketplace.DataAcces.EF.Entities.ProductImage;
using ProductCharacteristic = Marketplace.DataAcces.EF.Entities.ProductCharacteristic;
using Client = Marketplace.DataAcces.EF.Entities.Client;
using Product = Marketplace.DataAcces.EF.Entities.Product;
using ProductCategory = Marketplace.DataAcces.EF.Entities.ProductCategory;
using Order = Marketplace.DataAcces.EF.Entities.Order;
using OrderProduct = Marketplace.DataAcces.EF.Entities.OrderProduct;
using OrderStatus = Marketplace.DataAcces.EF.Entities.OrderStatus;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Exceptions;

namespace Marketplace.DataAcces.EF.Repositories
{
    public class CartRepositoryEF : ICartRepository
    {
        public IReadOnlyList<Common.BusinessModels.CartItem> GetItems(int clientId)
        {
            using var db = new MarketplaceContext();
            return Read(db, clientId);
        }

        public bool Add(int clientId, int productId, int count, decimal price)
        {
            using var db = new MarketplaceContext();
            var item = Find(db, clientId, productId);
            var changed = false;
            if (item == null)
            {
                db.CartItems.Add(new Entities.CartItem
                {
                    ClientId = clientId, ProductId = productId, Count = count, Price = price, AddedAt = DateTime.UtcNow,
                });
            }
            else
            {
                changed = item.Price != price;
                if (changed)
                {
                    AddHistory(db, clientId, productId, item.Price, price);
                }

                item.Price = price;
                item.Count += count;
            }

            db.SaveChanges();
            return changed;
        }

        public void SetCount(int clientId, int productId, int count)
        {
            using var db = new MarketplaceContext();
            var item = Find(db, clientId, productId);
            if (item != null)
            {
                item.Count = count;
                db.SaveChanges();
            }
        }

        public void Remove(int clientId, int productId)
        {
            using var db = new MarketplaceContext();
            var item = Find(db, clientId, productId);
            if (item != null)
            {
                db.CartItems.Remove(item);
                db.SaveChanges();
            }
        }

        public void AcceptCurrentPrices(int clientId)
        {
            using var db = new MarketplaceContext();
            foreach (var changed in Read(db, clientId).Where(i => i.PriceChanged))
            {
                var item = Find(db, clientId, changed.ProductId)!;
                AddHistory(db, clientId, changed.ProductId, item.Price, changed.CurrentPrice);
                item.Price = changed.CurrentPrice;
            }

            db.SaveChanges();
        }

        public int PlaceOrder(int clientId, string deliveryAddress, decimal expectedTotal)
        {
            using var db = new MarketplaceContext();
            using var transaction = db.Database.BeginTransaction();

            // Блокируем товары корзины, чтобы два заказа не списали один остаток дважды.
            db.Database.ExecuteSql($"""
                select "Id" from public."Products"
                where "Id" in (select "ProductId" from public."CartItems" where "ClientId" = {clientId})
                order by "Id" for update
                """);

            var items = Read(db, clientId);
            if (items.Count == 0)
            {
                throw new ServiceValidationException("Корзина пуста.");
            }

            var problems = items.Where(i => i.Warning.Length > 0).Select(i => $"{i.ProductName}: {i.Warning}").ToList();
            if (problems.Count > 0)
            {
                throw new ServiceValidationException(problems);
            }

            var total = items.Sum(i => i.Total);
            if (total != expectedTotal)
            {
                throw new ServiceValidationException("Корзина изменилась. Проверьте заказ ещё раз.");
            }

            var created = (int)OrderStatusEnum.Created;
            var status = db.Statuses.FirstOrDefault(s => s.Value == created)
                ?? new Status { Value = created, StatusDescription = "Создан" };
            var now = DateTime.UtcNow;
            var order = new Order
            {
                ClientId = clientId,
                TotalCost = total,
                CreatedAt = now,
                DeliveryAddress = deliveryAddress,
                Products = items.Select(i => new OrderProduct { ProductId = i.ProductId, Price = i.Price, Count = i.Count }).ToList(),
                Statuses = new List<OrderStatus> { new OrderStatus { Status = status, Date = now } },
            };
            db.Orders.Add(order);
            db.SaveChanges();

            db.ProductCounts.AddRange(items.Select(i => new ProductCount
            {
                ProductId = i.ProductId, Count = i.Stock - i.Count, Date = now, ChangeReason = $"Заказ №{order.Id}",
            }));
            db.CartItems.RemoveRange(db.CartItems.Where(c => c.ClientId == clientId));
            db.SaveChanges();

            transaction.Commit();
            return order.Id;
        }

        private static Entities.CartItem? Find(MarketplaceContext db, int clientId, int productId) =>
            db.CartItems.FirstOrDefault(i => i.ClientId == clientId && i.ProductId == productId);

        private static void AddHistory(MarketplaceContext db, int clientId, int productId, decimal oldPrice, decimal newPrice) =>
            db.CartPriceHistory.Add(new CartPriceHistory
            {
                ClientId = clientId, ProductId = productId, OldPrice = oldPrice, NewPrice = newPrice, Date = DateTime.UtcNow,
            });

        private static List<Common.BusinessModels.CartItem> Read(MarketplaceContext db, int clientId)
        {
            var items = db.CartItems.Include(i => i.Product).ThenInclude(p => p.Category)
                .Where(i => i.ClientId == clientId).OrderBy(i => i.AddedAt).ThenBy(i => i.Id).ToList();

            return items.Select(i => new Common.BusinessModels.CartItem
            {
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                Price = i.Price,
                Count = i.Count,
                CurrentPrice = db.ProductPrices.Where(x => x.ProductId == i.ProductId)
                    .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id).Select(x => x.Price).FirstOrDefault(),
                Stock = db.ProductCounts.Where(x => x.ProductId == i.ProductId)
                    .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id).Select(x => x.Count).FirstOrDefault(),
                IsAvailable = i.Product.IsActive && !i.Product.IsDeleted && i.Product.Category.IsActive,
            }).ToList();
        }
    }
}
