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

        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<ProductCharacteristic> ProductCharacteristics { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<CartPriceHistory> CartPriceHistory { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(ConnectionStringFactory.GetConnectionString());

            optionsBuilder.UseSeeding(Seed);

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");

            // Значения по умолчанию нужны, чтобы после миграции старые строки остались активными.
            modelBuilder.Entity<ProductCategory>().Property(c => c.IsActive).HasDefaultValue(true).HasSentinel(true);
            modelBuilder.Entity<Product>().Property(p => p.IsActive).HasDefaultValue(true).HasSentinel(true);
            modelBuilder.Entity<Product>().Property(p => p.CreatedAt).HasDefaultValueSql("now()");
            modelBuilder.Entity<Product>().Property(p => p.UpdatedAt).HasDefaultValueSql("now()");
            modelBuilder.Entity<Client>().Property(c => c.Email).HasDefaultValue("");
            modelBuilder.Entity<Client>().Property(c => c.Phone).HasDefaultValue("");
            modelBuilder.Entity<Client>().HasIndex(c => c.Email).IsUnique().HasFilter("\"Email\" <> ''");
            modelBuilder.Entity<CartItem>().HasIndex(i => new { i.ClientId, i.ProductId }).IsUnique();
            base.OnModelCreating(modelBuilder);
        }


        private void Seed(DbContext context, bool _)
        {
            var ctx = (MarketplaceContext)context;

            // 1. Категории
            var categoryNames = new[]
            {
        "Мобильные телефоны",
        "Ноутбуки",
        "Телевизоры",
        "Холодильники",
        "Кондиционеры",
        "Наушники"
    };

            foreach (var name in categoryNames)
            {
                if (!ctx.Categories.Any(c => c.Name == name))
                {
                    ctx.Categories.Add(new ProductCategory
                    {
                        Name = name,
                        Description = $"Категория: {name}",
                        IsActive = true
                    });
                }
            }

            ctx.SaveChanges();

            // 2. Статусы заказов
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
        OrderStatusEnum.Closed
    };

            foreach (var status in statuses)
            {
                var dbStatus = ctx.Statuses.FirstOrDefault(
                    s => s.Value == (int)status);

                if (dbStatus == null)
                {
                    dbStatus = new Status { Value = (int)status };
                    ctx.Statuses.Add(dbStatus);
                }

                dbStatus.StatusDescription = EnumHelper.GetDescription(status);
            }

            ctx.SaveChanges();

            // 3. Администратор
            if (!ctx.Clients.Any(c => c.IsAdmin))
            {
                ctx.Clients.Add(new Client
                {
                    Login = "admin",
                    FirstName = "Admin",
                    LastName = "Admin",
                    Address = "-",
                    IsAdmin = true
                });

                ctx.SaveChanges();
            }

            // 4. Один тестовый клиент
            var client = ctx.Clients.FirstOrDefault(
                c => c.Login == "testclient");

            if (client == null)
            {
                client = new Client
                {
                    Login = "testclient",
                    FirstName = "Иван",
                    LastName = "Иванов",
                    Address = "Москва, ул. Тестовая, д. 1",
                    Email = "testclient@example.com",
                    Phone = "+79990000001",
                    IsAdmin = false,
                    PasswordHash = null
                };

                ctx.Clients.Add(client);
                ctx.SaveChanges();
            }

            // 5. Тестовые товары
            var products = new[]
            {
        (Sku: "PHONE-001", Category: "Мобильные телефоны",
            Name: "Samsung Galaxy A55",
            Description: "Смартфон Samsung Galaxy A55",
            Price: 34990m, Count: 15),

        (Sku: "PHONE-002", Category: "Мобильные телефоны",
            Name: "Apple iPhone 15",
            Description: "Смартфон Apple iPhone 15",
            Price: 69990m, Count: 10),

        (Sku: "PHONE-003", Category: "Мобильные телефоны",
            Name: "Xiaomi Redmi Note 13",
            Description: "Смартфон Xiaomi Redmi Note 13",
            Price: 18990m, Count: 20),

        (Sku: "LAPTOP-001", Category: "Ноутбуки",
            Name: "ASUS VivoBook 15",
            Description: "Ноутбук ASUS VivoBook 15",
            Price: 54990m, Count: 8),

        (Sku: "LAPTOP-002", Category: "Ноутбуки",
            Name: "Lenovo IdeaPad 3",
            Description: "Ноутбук Lenovo IdeaPad 3",
            Price: 42990m, Count: 12),

        (Sku: "LAPTOP-003", Category: "Ноутбуки",
            Name: "Apple MacBook Air",
            Description: "Ноутбук Apple MacBook Air",
            Price: 119990m, Count: 5),

        (Sku: "TV-001", Category: "Телевизоры",
            Name: "Samsung Smart TV 50",
            Description: "Телевизор Samsung 50 дюймов",
            Price: 49990m, Count: 7),

        (Sku: "TV-002", Category: "Телевизоры",
            Name: "LG Smart TV 43",
            Description: "Телевизор LG 43 дюйма",
            Price: 37990m, Count: 9),

        (Sku: "FRIDGE-001", Category: "Холодильники",
            Name: "LG DoorCooling",
            Description: "Двухкамерный холодильник LG",
            Price: 64990m, Count: 4),

        (Sku: "FRIDGE-002", Category: "Холодильники",
            Name: "Samsung RB37",
            Description: "Холодильник Samsung",
            Price: 59990m, Count: 6),

        (Sku: "AC-001", Category: "Кондиционеры",
            Name: "Ballu Eco Smart",
            Description: "Настенный кондиционер Ballu",
            Price: 32990m, Count: 8),

        (Sku: "AC-002", Category: "Кондиционеры",
            Name: "Electrolux EACS",
            Description: "Кондиционер Electrolux",
            Price: 45990m, Count: 5),

        (Sku: "HEAD-001", Category: "Наушники",
            Name: "Apple AirPods 3",
            Description: "Беспроводные наушники Apple",
            Price: 16990m, Count: 18),

        (Sku: "HEAD-002", Category: "Наушники",
            Name: "Sony WH-1000XM5",
            Description: "Беспроводные наушники Sony",
            Price: 29990m, Count: 11),

        (Sku: "HEAD-003", Category: "Наушники",
            Name: "JBL Tune 720BT",
            Description: "Беспроводные наушники JBL",
            Price: 5990m, Count: 25)
    };

            var today = DateOnly.FromDateTime(DateTime.Today);

            foreach (var item in products)
            {
                var product = ctx.Products.FirstOrDefault(
                    p => p.Sku == item.Sku);

                if (product == null)
                {
                    var category = ctx.Categories.First(
                        c => c.Name == item.Category);

                    product = new Product
                    {
                        Sku = item.Sku,
                        Name = item.Name,
                        Description = item.Description,
                        CategoryId = category.Id,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    ctx.Products.Add(product);
                    ctx.SaveChanges();
                }

                // Цена
                if (!ctx.ProductPrices.Any(
                    p => p.ProductId == product.Id && p.Date == today))
                {
                    ctx.ProductPrices.Add(new ProductPrice
                    {
                        ProductId = product.Id,
                        Price = item.Price,
                        Date = today
                    });
                }

                // Начальный остаток
                if (!ctx.ProductCounts.Any(
                    p => p.ProductId == product.Id))
                {
                    ctx.ProductCounts.Add(new ProductCount
                    {
                        ProductId = product.Id,
                        Count = item.Count,
                        Date = DateTime.UtcNow,
                        ChangeReason = "Начальное заполнение базы"
                    });
                }

                // Характеристики
                if (!ctx.ProductCharacteristics.Any(
                    p => p.ProductId == product.Id))
                {
                    ctx.ProductCharacteristics.AddRange(
                        new ProductCharacteristic
                        {
                            ProductId = product.Id,
                            Name = "Артикул",
                            Value = item.Sku,
                            SortOrder = 1
                        },
                        new ProductCharacteristic
                        {
                            ProductId = product.Id,
                            Name = "Категория",
                            Value = item.Category,
                            SortOrder = 2
                        }
                    );
                }
            }

            ctx.SaveChanges();

            // 6. Тестовые заказы
            if (!ctx.Orders.Any(o => o.ClientId == client.Id))
            {
                var firstProduct = ctx.Products.First(
                    p => p.Sku == "PHONE-001");

                var secondProduct = ctx.Products.First(
                    p => p.Sku == "HEAD-001");

                var thirdProduct = ctx.Products.First(
                    p => p.Sku == "LAPTOP-001");

                var firstPrice = ctx.ProductPrices
                    .Where(p => p.ProductId == firstProduct.Id)
                    .OrderByDescending(p => p.Date)
                    .First().Price;

                var secondPrice = ctx.ProductPrices
                    .Where(p => p.ProductId == secondProduct.Id)
                    .OrderByDescending(p => p.Date)
                    .First().Price;

                var thirdPrice = ctx.ProductPrices
                    .Where(p => p.ProductId == thirdProduct.Id)
                    .OrderByDescending(p => p.Date)
                    .First().Price;

                var createdStatus = ctx.Statuses.First(
                    s => s.Value == (int)OrderStatusEnum.Created);

                var order1 = new Order
                {
                    ClientId = client.Id,
                    CreatedAt = DateTime.UtcNow,
                    DeliveryAddress = client.Address,
                    TotalCost = firstPrice + secondPrice,
                    Products = new List<OrderProduct>
            {
                new OrderProduct
                {
                    ProductId = firstProduct.Id,
                    Price = firstPrice,
                    Count = 1,
                    Discount = 0
                },
                new OrderProduct
                {
                    ProductId = secondProduct.Id,
                    Price = secondPrice,
                    Count = 1,
                    Discount = 0
                }
            }
                };

                var order2 = new Order
                {
                    ClientId = client.Id,
                    CreatedAt = DateTime.UtcNow,
                    DeliveryAddress = client.Address,
                    TotalCost = thirdPrice,
                    Products = new List<OrderProduct>
            {
                new OrderProduct
                {
                    ProductId = thirdProduct.Id,
                    Price = thirdPrice,
                    Count = 1,
                    Discount = 0
                }
            }
                };

                ctx.Orders.AddRange(order1, order2);
                ctx.SaveChanges();

                ctx.OrderStatuses.AddRange(
                    new OrderStatus
                    {
                        OrderId = order1.Id,
                        StatusId = createdStatus.Id,
                        Date = DateTime.UtcNow
                    },
                    new OrderStatus
                    {
                        OrderId = order2.Id,
                        StatusId = createdStatus.Id,
                        Date = DateTime.UtcNow
                    }
                );

                ctx.SaveChanges();
            }
        }

    }
}
