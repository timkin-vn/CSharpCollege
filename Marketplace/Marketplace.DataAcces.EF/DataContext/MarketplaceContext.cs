using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Helpers;
using Marketplace.DataAcces.EF.Entities;
using Marketplace.DataAccess.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAcces.EF.DataContext
{
    public class MarketplaceContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }

        public DbSet<ProductCategory> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<ProductCount> ProductCounts { get; set; }

        public DbSet<ProductPrice> ProductPrices { get; set; }

        public DbSet<Status> Statuses { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderProduct> OrderProducts { get; set; }

        public DbSet<OrderStatus> OrderStatuses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(ConnectionStringFactory.GetConnectionString());

            optionsBuilder.UseSeeding(Seed);

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");

            // Самоссылка категорий: родитель → подкатегории (2 уровня)
            modelBuilder.Entity<ProductCategory>()
                .HasOne(c => c.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Товар принадлежит категории (подкатегории)
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }

        private void Seed(DbContext context, bool _)
        {
            var ctx = (MarketplaceContext)context;

            // === Категории: 2 уровня (родитель → подкатегории) ===
            SeedCategories(ctx);

            // === Статусы заказов (как было) ===
            var statuses = new[]
            {
                OrderStatusEnum.Created,
                OrderStatusEnum.ProcessingSubmitted,
                OrderStatusEnum.Approved,
                OrderStatusEnum.InvoiceIssued,
                OrderStatusEnum.Paid,
                OrderStatusEnum.PaymentRefused,
                OrderStatusEnum.DeliveryScheduled,
                OrderStatusEnum.Delivering,
                OrderStatusEnum.Delivered,
                OrderStatusEnum.Canceled,
                OrderStatusEnum.Closed,
            };

            foreach (var status in statuses)
            {
                var gotStatus = ctx.Statuses.FirstOrDefault(s => s.Value == (int)status);
                if (gotStatus == null)
                {
                    gotStatus = new Status { Value = (int)status, };
                    ctx.Statuses.Add(gotStatus);
                }

                gotStatus.StatusDescription = EnumHelper.GetDescription(status);
            }

            ctx.SaveChanges();
        }

        private static void SeedCategories(MarketplaceContext ctx)
        {
            // Корневые категории маркетплейса
            var roots = new[]
            {
                "Электроника",
                "Бытовая техника",
                "Одежда и обувь",
                "Дом и сад",
                "Детские товары",
                "Красота и здоровье",
                "Спорт и отдых",
                "Книги и stationery",
                "Продукты питания",
                "Автотовары",
            };

            var rootEntities = new Dictionary<string, ProductCategory>();

            foreach (var name in roots)
            {
                var existing = ctx.Categories.FirstOrDefault(c => c.Name == name && c.ParentId == null);
                if (existing == null)
                {
                    existing = new ProductCategory { Name = name, ParentId = null };
                    ctx.Categories.Add(existing);
                    ctx.SaveChanges();
                }

                rootEntities[name] = existing;
            }

            // Подкатегории для каждой корневой категории
            var subcategories = new Dictionary<string, string[]>
            {
                ["Электроника"] = new[] { "Смартфоны", "Ноутбуки и компьютеры", "Телевизоры и аудио", "Фото и видео", "Игровые приставки", "Умный дом" },
                ["Бытовая техника"] = new[] { "Крупная техника", "Мелкая техника для кухни", "Климатическая техника", "Техника для дома" },
                ["Одежда и обувь"] = new[] { "Женская одежда", "Мужская одежда", "Детская одежда", "Обувь", "Аксессуары" },
                ["Дом и сад"] = new[] { "Мебель", "Декор и текстиль", "Сад и огород", "Инструменты", "Освещение" },
                ["Детские товары"] = new[] { "Игрушки", "Детское питание", "Коляски и автокресла", "Школьные принадлежности" },
                ["Красота и здоровье"] = new[] { "Косметика", "Парфюмерия", "Уход за волосами", "Медицинские товары" },
                ["Спорт и отдых"] = new[] { "Фитнес", "Туризм и кемпинг", "Велосипеды", "Единоборства" },
                ["Книги и stationery"] = new[] { "Художественная литература", "Нон-фикшн", "Учебная литература", "Канцтовары" },
                ["Продукты питания"] = new[] { "Бакалея", "Напитки", "Молочные продукты", "Мясо и рыба", "Сладости" },
                ["Автотовары"] = new[] { "Запчасти", "Масла и жидкости", "Шины и диски", "Автоэлектроника", "Аксессуары для авто" },
            };

            foreach (var kvp in subcategories)
            {
                var parent = rootEntities[kvp.Key];
                foreach (var subName in kvp.Value)
                {
                    var exists = ctx.Categories.Any(c => c.Name == subName && c.ParentId == parent.Id);
                    if (!exists)
                    {
                        ctx.Categories.Add(new ProductCategory { Name = subName, ParentId = parent.Id });
                    }
                }
            }

            ctx.SaveChanges();
        }
    }
}