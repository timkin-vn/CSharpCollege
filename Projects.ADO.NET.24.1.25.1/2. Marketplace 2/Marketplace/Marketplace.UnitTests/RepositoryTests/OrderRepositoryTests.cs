using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Marketplace.DataAccess.Repositories;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.UnitTests.RepositoryTests
{
    public class OrderRepositoryTests
    {
        private ClientRepository _clientRepository = null!;
        private ProductRepository _productRepository = null!;
        private OrderRepository _orderRepository = null!;

        [SetUp]
        public void Setup()
        {
            _clientRepository = new ClientRepository();
            _productRepository = new ProductRepository();
            _orderRepository = new OrderRepository();
        }

        private ClientDto CreateTestClient()
        {
            var rnd = new Random();
            var id = _clientRepository.Create(new ClientDto
            {
                Login = $"OrderClient_{Guid.NewGuid():N}",
                FirstName = $"FN{rnd.Next(1000)}",
                LastName = $"LN{rnd.Next(1000)}",
                Address = $"Addr{rnd.Next(1000)}",
            });
            return _clientRepository.GetById(id);
        }

        private ProductDto CreateTestProduct()
        {
            var cat = _productRepository.GetAllCategories().First();
            var id = _productRepository.CreateProduct(new ProductDto
            {
                Name = $"OrderProduct_{Guid.NewGuid():N}",
                Description = "Test product",
                Category = cat,
            });
            return _productRepository.GetProductById(id);
        }

        private static OrderDto CreateBaseOrder(ClientDto client)
        {
            return new OrderDto
            {
                ClientId = client.Id,
                Client = client,
                CreatedAt = DateTime.Now,
                TotalCost = 100m,
                Products = new List<OrderProductDto>(),
                Statuses = new List<OrderStatusDto>(),
            };
        }

        private static List<StatusDto> GetAllStatuses()
        {
            var result = new List<StatusDto>();
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(
                """select "Id", "StatusText", "StatusValue" from "Statuses" order by "Id" """,
                connection);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new StatusDto
                {
                    Id = reader.GetInt32(0),
                    StatusText = reader.GetString(1),
                    StatusValue = (OrderStatusEnum)reader.GetInt32(2),
                });
            }

            return result;
        }

        private static void CleanupOrder(int orderId)
        {
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using (var cmd = new NpgsqlCommand("""delete from "OrderStatuses" where "OrderId" = @id""", connection))
            {
                cmd.Parameters.AddWithValue("id", orderId);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new NpgsqlCommand("""delete from "OrderProducts" where "OrderId" = @id""", connection))
            {
                cmd.Parameters.AddWithValue("id", orderId);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new NpgsqlCommand("""delete from "Orders" where "Id" = @id""", connection))
            {
                cmd.Parameters.AddWithValue("id", orderId);
                cmd.ExecuteNonQuery();
            }
        }

        [Test]
        public void CreateAndGetTest()
        {
            var client = CreateTestClient();
            var newOrder = CreateBaseOrder(client);
            var orderId = 0;

            try
            {
                orderId = _orderRepository.CreateOrder(newOrder);
                var got = _orderRepository.GetOrder(orderId);

                Assert.That(got, Is.Not.Null);
                Assert.That(got.Id, Is.AtLeast(1));
                Assert.That(got.TotalCost, Is.EqualTo(newOrder.TotalCost));
                Assert.That(Math.Abs((got.CreatedAt - newOrder.CreatedAt).TotalSeconds), Is.LessThan(0.01));
                Assert.That(got.Client, Is.Not.Null);
                Assert.That(got.Client!.Id, Is.EqualTo(client.Id));
            }
            finally
            {
                if (orderId > 0) CleanupOrder(orderId);
                _clientRepository.Delete(client.Id);
            }
        }

        [Test]
        public void GetOrder_NonExistent_ReturnsNull()
        {
            Assert.That(_orderRepository.GetOrder(int.MaxValue), Is.Null);
        }

        [Test]
        public void AddProductToOrder_LoadsProducts()
        {
            var client = CreateTestClient();
            var product = CreateTestProduct();
            var orderId = 0;

            try
            {
                orderId = _orderRepository.CreateOrder(CreateBaseOrder(client));
                var opId = _orderRepository.AddProductToOrder(new OrderProductDto
                {
                    OrderId = orderId,
                    ProductId = product.Id,
                    Count = 3,
                    Price = 50m,
                });

                Assert.That(opId, Is.AtLeast(1));

                var got = _orderRepository.GetOrder(orderId);
                var products = got.Products.ToList();

                Assert.That(products.Count, Is.EqualTo(1));
                Assert.That(products[0].ProductId, Is.EqualTo(product.Id));
                Assert.That(products[0].Count, Is.EqualTo(3));
                Assert.That(products[0].Price, Is.EqualTo(50m));
                Assert.That(products[0].Product, Is.Not.Null);
                Assert.That(products[0].Product!.Name, Is.EqualTo(product.Name));
            }
            finally
            {
                if (orderId > 0) CleanupOrder(orderId);
                _productRepository.DeleteProduct(product.Id);
                _clientRepository.Delete(client.Id);
            }
        }

        [Test]
        public void AddOrderStatus_LoadsStatuses()
        {
            var statuses = GetAllStatuses();
            if (statuses.Count == 0)
            {
                Assert.Ignore("В таблице Statuses нет записей");
            }

            var client = CreateTestClient();
            var orderId = 0;

            try
            {
                orderId = _orderRepository.CreateOrder(CreateBaseOrder(client));
                var statusDto = statuses.First();

                var statusId = _orderRepository.AddOrderStatus(new OrderStatusDto
                {
                    OrderId = orderId,
                    Date = DateTime.Now,
                    Status = statusDto,
                });

                Assert.That(statusId, Is.AtLeast(1));

                var got = _orderRepository.GetOrder(orderId);
                var list = got.Statuses.ToList();

                Assert.That(list.Count, Is.EqualTo(1));
                Assert.That(list[0].Status.Id, Is.EqualTo(statusDto.Id));
            }
            finally
            {
                if (orderId > 0) CleanupOrder(orderId);
                _clientRepository.Delete(client.Id);
            }
        }

        [Test]
        public void AddOrderStatus_StatusNull_Throws()
        {
            var dto = new OrderStatusDto
            {
                OrderId = 1,
                Date = DateTime.Now,
                Status = null!,
            };

            Assert.Throws<ArgumentException>(() => _orderRepository.AddOrderStatus(dto));
        }

        [Test]
        public void UpdateOrder_ChangesData()
        {
            var client = CreateTestClient();
            var orderId = 0;

            try
            {
                orderId = _orderRepository.CreateOrder(CreateBaseOrder(client));

                var order = _orderRepository.GetOrder(orderId);
                order.TotalCost = 999.99m;
                order.CreatedAt = DateTime.Now.AddDays(-1);

                Assert.That(_orderRepository.UpdateOrder(order), Is.True);

                var reloaded = _orderRepository.GetOrder(orderId);
                Assert.That(reloaded.TotalCost, Is.EqualTo(999.99m));
            }
            finally
            {
                if (orderId > 0) CleanupOrder(orderId);
                _clientRepository.Delete(client.Id);
            }
        }

        [Test]
        public void UpdateOrder_NonExistent_ReturnsFalse()
        {
            var fake = new OrderDto
            {
                Id = int.MaxValue,
                ClientId = 1,
                CreatedAt = DateTime.Now,
                TotalCost = 0,
            };

            Assert.That(_orderRepository.UpdateOrder(fake), Is.False);
        }

        [Test]
        public void UpdateOrderProduct_ChangesData()
        {
            var client = CreateTestClient();
            var product = CreateTestProduct();
            var orderId = 0;

            try
            {
                orderId = _orderRepository.CreateOrder(CreateBaseOrder(client));
                _orderRepository.AddProductToOrder(new OrderProductDto
                {
                    OrderId = orderId,
                    ProductId = product.Id,
                    Count = 1,
                    Price = 10m
                });

                var op = _orderRepository.GetOrder(orderId).Products.First();
                op.Count = 5;
                op.Price = 25.5m;

                Assert.That(_orderRepository.UpdateOrderProduct(op), Is.True);

                var reloaded = _orderRepository.GetOrder(orderId).Products.First();
                Assert.That(reloaded.Count, Is.EqualTo(5));
                Assert.That(reloaded.Price, Is.EqualTo(25.5m));
            }
            finally
            {
                if (orderId > 0) CleanupOrder(orderId);
                _productRepository.DeleteProduct(product.Id);
                _clientRepository.Delete(client.Id);
            }
        }

        [Test]
        public void DeleteOrderProduct_Removes()
        {
            var client = CreateTestClient();
            var product = CreateTestProduct();
            var orderId = 0;

            try
            {
                orderId = _orderRepository.CreateOrder(CreateBaseOrder(client));
                var opId = _orderRepository.AddProductToOrder(new OrderProductDto
                {
                    OrderId = orderId,
                    ProductId = product.Id,
                    Count = 1,
                    Price = 10m
                });

                Assert.That(_orderRepository.DeleteOrderProduct(opId), Is.True);
                Assert.That(_orderRepository.GetOrder(orderId).Products.Count(), Is.EqualTo(0));
            }
            finally
            {
                if (orderId > 0) CleanupOrder(orderId);
                _productRepository.DeleteProduct(product.Id);
                _clientRepository.Delete(client.Id);
            }
        }

        [Test]
        public void GetOrdersByClientId_ReturnsOnlyClientOrders()
        {
            var client1 = CreateTestClient();
            var client2 = CreateTestClient();
            var orderIds = new List<int>();

            try
            {
                var o1 = _orderRepository.CreateOrder(CreateBaseOrder(client1));
                var o2 = _orderRepository.CreateOrder(CreateBaseOrder(client1));
                var o3 = _orderRepository.CreateOrder(CreateBaseOrder(client2));
                orderIds.AddRange(new[] { o1, o2, o3 });

                var client1Orders = _orderRepository.GetOrdersByClientId(client1.Id).ToList();
                Assert.That(client1Orders.Count, Is.EqualTo(2));
                Assert.That(client1Orders.Select(o => o.Id), Is.EquivalentTo(new[] { o1, o2 }));

                var client2Orders = _orderRepository.GetOrdersByClientId(client2.Id).ToList();
                Assert.That(client2Orders.Count, Is.EqualTo(1));
                Assert.That(client2Orders[0].Id, Is.EqualTo(o3));
            }
            finally
            {
                foreach (var id in orderIds) CleanupOrder(id);
                _clientRepository.Delete(client1.Id);
                _clientRepository.Delete(client2.Id);
            }
        }
    }
}