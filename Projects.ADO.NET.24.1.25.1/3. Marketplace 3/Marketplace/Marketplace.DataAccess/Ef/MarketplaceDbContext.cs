using Marketplace.DataAccess.Ef.Entities;
using Marketplace.DataAccess.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Marketplace.DataAccess.Ef
{
    public class MarketplaceDbContext : DbContext
    {
        public DbSet<OrderEntity> Orders { get; set; } = null!;
        public DbSet<OrderProductEntity> OrderProducts { get; set; } = null!;
        public DbSet<OrderStatusEntity> OrderStatuses { get; set; } = null!;
        public DbSet<StatusEntity> Statuses { get; set; } = null!;
        public DbSet<ClientEntity> Clients { get; set; } = null!;
        public DbSet<ProductEntity> Products { get; set; } = null!;
        public DbSet<ProductCategoryEntity> Categories { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(ConnectionStringFactory.GetConnectionString());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderEntity>(e =>
            {
                e.ToTable("Orders");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
                e.Property(x => x.ClientId).HasColumnName("ClientId");
                e.Property(x => x.Created).HasColumnName("Created");
                e.Property(x => x.TotalCost).HasColumnName("TotalCost");

                e.HasOne(x => x.Client).WithMany().HasForeignKey(x => x.ClientId);
                e.HasMany(x => x.Products).WithOne().HasForeignKey(p => p.OrderId);
                e.HasMany(x => x.Statuses).WithOne().HasForeignKey(s => s.OrderId);
            });

            modelBuilder.Entity<OrderProductEntity>(e =>
            {
                e.ToTable("OrderProducts");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
                e.Property(x => x.OrderId).HasColumnName("OrderId");
                e.Property(x => x.ProductId).HasColumnName("ProductId");
                e.Property(x => x.Count).HasColumnName("Count");
                e.Property(x => x.Price).HasColumnName("Price");

                e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
            });

            modelBuilder.Entity<OrderStatusEntity>(e =>
            {
                e.ToTable("OrderStatuses");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
                e.Property(x => x.OrderId).HasColumnName("OrderId");
                e.Property(x => x.StatusId).HasColumnName("StatusId");
                e.Property(x => x.Date).HasColumnName("Date");

                e.HasOne(x => x.Status).WithMany().HasForeignKey(x => x.StatusId);
            });

            modelBuilder.Entity<StatusEntity>(e =>
            {
                e.ToTable("Statuses");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("Id");
                e.Property(x => x.StatusText).HasColumnName("StatusText");
                e.Property(x => x.StatusValue).HasColumnName("StatusValue").HasConversion<int>();
            });

            modelBuilder.Entity<ClientEntity>(e =>
            {
                e.ToTable("Clients");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("Id");
                e.Property(x => x.Login).HasColumnName("Login");
                e.Property(x => x.FirstName).HasColumnName("FirstName");
                e.Property(x => x.LastName).HasColumnName("LastName");
                e.Property(x => x.Address).HasColumnName("Address");
            });

            modelBuilder.Entity<ProductEntity>(e =>
            {
                e.ToTable("Products");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("Id");
                e.Property(x => x.Name).HasColumnName("Name");
                e.Property(x => x.Description).HasColumnName("Description");
                e.Property(x => x.CategoryId).HasColumnName("CategoryId");

                e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId);
            });

            modelBuilder.Entity<ProductCategoryEntity>(e =>
            {
                e.ToTable("Categories");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("Id");
                e.Property(x => x.Name).HasColumnName("Name");
            });
        }
    }
}