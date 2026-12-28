using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Helpers;
using Marketplace.DataAccess.EF.Entities;
using Marketplace.DataAccess.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.DataAccess.EF.DataContext
{
    public class CranberriesContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }

        public DbSet<ProductCategory> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<ProductCount> ProductCounts { get; set; }

        public DbSet<ProductPrice> ProductPrices { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderProduct> OrderProducts { get; set; }

        public DbSet<OrderStatus> OrderStatuses { get; set; }

        public DbSet<Status> Statuses { get; set; }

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
        private void Seed(DbContext dbContext, bool _)
        {
            var context = (CranberriesContext)dbContext;
            var statuses = Enum.GetValues<OrderStatusEnum>();

            foreach (var status in statuses)
            {
                var gotStatus = context.Statuses.FirstOrDefault(s => s.Value == (int)status);
                if(gotStatus == null)
                {
                    gotStatus = new Status
                    {
                        Value = (int)status
                    };
                    context.Statuses.Add(gotStatus);
                }
                gotStatus.StatusDescription = EnumHelper.GetDescription(status);
            }
            context.SaveChanges();
        }
    }
}
