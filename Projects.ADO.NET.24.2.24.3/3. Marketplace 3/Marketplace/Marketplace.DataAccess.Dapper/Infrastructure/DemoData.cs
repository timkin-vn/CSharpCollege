using Dapper;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.DataAccess.Dapper.Repositories;

namespace Marketplace.DataAccess.Dapper.Infrastructure
{
    /// <summary>Тестовые данные для пустой базы (те же, что в MarketplaceContext).</summary>
    public static class DemoData
    {
        public static void EnsureCreated()
        {
            using var db = Db.Open();
            using var tx = db.BeginTransaction();
            if (db.ExecuteScalar<bool>("""select exists(select 1 from "Products")""", transaction: tx))
            {
                return;
            }

            foreach (var name in new[] { "Мобильные телефоны", "Ноутбуки", "Телевизоры", "Холодильники", "Кондиционеры", "Наушники" })
            {
                db.Execute("""
                    insert into "Categories" ("Name", "Description", "IsActive")
                    select @name, @description, true where not exists (select 1 from "Categories" where "Name" = @name)
                    """, new { name, description = $"Категория: {name}" }, tx);
            }

            var products = new (string Sku, string Category, string Name, string Description, decimal Price, int Count)[]
            {
                ("PHONE-001", "Мобильные телефоны", "Samsung Galaxy A55", "Смартфон Samsung Galaxy A55", 34990m, 15),
                ("PHONE-002", "Мобильные телефоны", "Apple iPhone 15", "Смартфон Apple iPhone 15", 69990m, 10),
                ("PHONE-003", "Мобильные телефоны", "Xiaomi Redmi Note 13", "Смартфон Xiaomi Redmi Note 13", 18990m, 20),
                ("LAPTOP-001", "Ноутбуки", "ASUS VivoBook 15", "Ноутбук ASUS VivoBook 15", 54990m, 8),
                ("LAPTOP-002", "Ноутбуки", "Lenovo IdeaPad 3", "Ноутбук Lenovo IdeaPad 3", 42990m, 12),
                ("LAPTOP-003", "Ноутбуки", "Apple MacBook Air", "Ноутбук Apple MacBook Air", 119990m, 5),
                ("TV-001", "Телевизоры", "Samsung Smart TV 50", "Телевизор Samsung 50 дюймов", 49990m, 7),
                ("TV-002", "Телевизоры", "LG Smart TV 43", "Телевизор LG 43 дюйма", 37990m, 9),
                ("FRIDGE-001", "Холодильники", "LG DoorCooling", "Двухкамерный холодильник LG", 64990m, 4),
                ("FRIDGE-002", "Холодильники", "Samsung RB37", "Холодильник Samsung", 59990m, 6),
                ("AC-001", "Кондиционеры", "Ballu Eco Smart", "Настенный кондиционер Ballu", 32990m, 8),
                ("AC-002", "Кондиционеры", "Electrolux EACS", "Кондиционер Electrolux", 45990m, 5),
                ("HEAD-001", "Наушники", "Apple AirPods 3", "Беспроводные наушники Apple", 16990m, 18),
                ("HEAD-002", "Наушники", "Sony WH-1000XM5", "Беспроводные наушники Sony", 29990m, 11),
                ("HEAD-003", "Наушники", "JBL Tune 720BT", "Беспроводные наушники JBL", 5990m, 25),
            };

            var ids = new Dictionary<string, int>();
            foreach (var p in products)
            {
                var id = db.ExecuteScalar<int>("""
                    insert into "Products" ("Sku", "Name", "Description", "CategoryId")
                    select @Sku, @Name, @Description, "Id" from "Categories" where "Name" = @Category order by "Id" limit 1
                    returning "Id"
                    """, new { p.Sku, p.Name, p.Description, p.Category }, tx);
                ids[p.Sku] = id;
                db.Execute("""
                    insert into "ProductPrices" ("ProductId", "Price", "Date") values (@id, @Price, current_date);
                    insert into "ProductCounts" ("ProductId", "Count", "Date", "ChangeReason")
                    values (@id, @Count, now(), 'Начальное заполнение базы');
                    insert into "ProductCharacteristics" ("ProductId", "Name", "Value", "SortOrder")
                    values (@id, 'Артикул', @Sku, 1), (@id, 'Категория', @Category, 2)
                    """, new { id, p.Price, p.Count, p.Sku, p.Category }, tx);
            }

            db.Execute("""
                insert into "Clients" ("Login", "FirstName", "LastName", "Address", "Email", "Phone")
                select 'testclient', 'Иван', 'Иванов', 'Москва, ул. Тестовая, д. 1', 'testclient@example.com', '+79990000001'
                where not exists (select 1 from "Clients" where "Login" = 'testclient' or "Email" = 'testclient@example.com')
                """, transaction: tx);
            var client = db.ExecuteScalar<int?>("""select "Id" from "Clients" where "Login" = 'testclient' limit 1""", transaction: tx);

            if (client != null && !db.ExecuteScalar<bool>(
                """select exists(select 1 from "Orders" where "ClientId" = @client)""", new { client }, tx))
            {
                foreach (var skus in new[] { new[] { "PHONE-001", "HEAD-001" }, new[] { "LAPTOP-001" } })
                {
                    var lines = products.Where(p => skus.Contains(p.Sku)).ToList();
                    var orderId = db.ExecuteScalar<int>("""
                        insert into "Orders" ("ClientId", "TotalCost", "CreatedAt", "DeliveryAddress")
                        values (@client, @total, now(), 'Москва, ул. Тестовая, д. 1') returning "Id"
                        """, new { client, total = lines.Sum(p => p.Price) }, tx);
                    db.Execute("""
                        insert into "OrderProducts" ("OrderId", "ProductId", "Price", "Count")
                        values (@orderId, @product, @Price, 1)
                        """, lines.Select(p => new { orderId, product = ids[p.Sku], p.Price }), tx);
                    OrderWorkflowRepositoryDapper.AddStatus(db, orderId, OrderStatusEnum.Created, tx);
                }
            }

            tx.Commit();
        }
    }
}
