using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.RepositoryTests
{
    public class OrderRepositoryTests : DatabaseTests
    {
        [Test]
        public void CreateAndGetOrderTest()
        {
            var clientRepository = new ClientRepositoryDapper();
            var orderRepository = new OrderRepositoryDapper();
            var products = new ProductRepositoryDapper();
            var item = new ProductDto
            {
                Name = "Наушники",
                Category = products.GetAllCategories().First(),
                Prices = [new ProductPriceDto { Price = 350m }],
                Counts = [new ProductCountDto { Count = 5, ChangeReason = "Поставка" }]
            };
            var productId = products.CreateProduct(item);
            var newOrder = new OrderDto
            {
                Client = clientRepository.GetByLogin("demo")!,
                Products = [new OrderProductDto { ProductId = productId, Count = 2, Price = 350m }],
                TotalCost = 700m,
                CreatedAt = DateTime.UtcNow
            };

            var orderId = orderRepository.CreateOrder(newOrder);

            var gotOrder = orderRepository.GetOrder(orderId);
            Assert.That(gotOrder, Is.Not.Null);

            Assert.That(gotOrder.Id, Is.AtLeast(1));
            Assert.That(Math.Abs(gotOrder.TotalCost - newOrder.TotalCost), Is.LessThan(0.01));
            Assert.That(gotOrder.CreatedAt, Is.InRange(newOrder.CreatedAt.AddSeconds(-5), DateTime.UtcNow.AddSeconds(5)));
            Assert.That(gotOrder.Products.Single().ProductId, Is.EqualTo(productId));
            Assert.That(gotOrder.Client, Is.Not.Null);
            Assert.That(gotOrder.Client.Id, Is.EqualTo(newOrder.Client.Id));
        }
    }
}
