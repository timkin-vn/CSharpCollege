using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Helpers;
using Marketplace.DataAcces.EF.Entities;
using Marketplace.DataAccess.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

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
            base.OnModelCreating(modelBuilder);
        }

        private void Seed(DbContext context, bool _)
        {
            var ctx = (MarketplaceContext)context;
            var categoryNames = new[]
            {
                "Мобильные телефоны",
                "Ноутбуки",
                "Телевизоры",
                "Холодильники",
                "Кондиционеры",
                "Наушники"
            };

            foreach (var categoryName in categoryNames)
            {
                var category = ctx.Categories.FirstOrDefault(pc => pc.Name == categoryName);
                if (category != null)
                {
                    continue;
                }

                ctx.Categories.Add(new ProductCategory { Name = categoryName, });
            }

            ctx.SaveChanges();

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
    }
}
