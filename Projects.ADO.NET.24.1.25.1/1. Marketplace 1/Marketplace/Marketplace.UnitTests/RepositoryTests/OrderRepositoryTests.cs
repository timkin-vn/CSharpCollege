using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Repositories;
using Marketplace.UnitTests.TestInfrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.RepositoryTests
{
    public class OrderRepositoryTests
    {
        [Test]
        public void CreateAndGetTest()
        {
            var rnd = new Random();
            var clientRepository = new ClientRepository();
            var orderRepository = new OrderRepository();
            var allClients = clientRepository.GetAll().ToList();

            var selectedClient = allClients[rnd.Next(allClients.Count)];
            var newOrder = new OrderDto
            {
                Client = selectedClient,
                ClientId = selectedClient.Id,
                TotalCost = (decimal)(rnd.NextDouble() * 1000),
                CreatedAt = DateTime.Now,
            };

            var orderId = orderRepository.CreateOrder(newOrder);

            var gotOrder = orderRepository.GetOrder(orderId);

            Assert.That(gotOrder.Id, Is.AtLeast(1));
            Assert.That(Math.Abs(gotOrder.TotalCost - newOrder.TotalCost), Is.LessThan(0.01));
            Assert.That(Math.Abs((gotOrder.CreatedAt - newOrder.CreatedAt).TotalSeconds), Is.LessThan(0.01));
            Assert.That(() => gotOrder.Client != null);
            Assert.That(gotOrder.Client.Id, Is.EqualTo(newOrder.Client.Id));
        }

        [Test]
        public void CreateProductTest()
        {
            var rnd = new Random();
            var orderRepository = new OrderRepository();
            var clientRepository = new ClientRepository();
            var allClients = clientRepository.GetAll().ToList();

            var selectedClient = allClients[rnd.Next(allClients.Count)];
            var orders = orderRepository.GetOrdersByClientId(selectedClient.Id).ToList();
            var order = orders[rnd.Next(orders.Count)];
            var productRepository = new ProductRepository();
            var prodcuts = productRepository.GetAllProducts().ToList();
            if(prodcuts.Count == 0)
            {
                throw new InvalidOperationException("Список продуктов пуст — выбрать нечего.");
            }
            ProductDto product = prodcuts[rnd.Next(prodcuts.Count)];
            var newOrderProduct = new OrderProductDto
            {
                ProductId = product.Id,
                Product = product,
                OrderId = order.Id,
                Count = 1,
                Price = rnd.NextDecimal(0m, 1000m),

            };
            var orderProductId = orderRepository.AddProductToOrder(newOrderProduct);
            Assert.Multiple(() =>
            {
                Assert.That(orderProductId, Is.AtLeast(1));
            });
        }
    }
}
