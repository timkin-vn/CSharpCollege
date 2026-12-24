using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.Repositories;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.RepositoryTests
{
    public class OrderRepositoryTests
    {
        [Test]
        public void CreateAndGetOrderTest()
        {
            var rnd = new Random();
            var clientRepository = new ClientRepositoryDapper();
            var orderRepository = new OrderRepositoryDapper();
            var allClients = clientRepository.GetAll().ToList();

            var newOrder = new OrderDto
            {
                Client  = allClients[rnd.Next(allClients.Count)],
                TotalCost = (decimal)rnd.NextDouble() * 10000,
                CreatedAt = DateTime.Now,
            };

            var orderId = orderRepository.CreateOrder(newOrder);

            var gotOrder = orderRepository.GetOrder(orderId);

            Assert.That(gotOrder.Id, Is.AtLeast(1));
            Assert.That(Math.Abs(gotOrder.TotalCost - newOrder.TotalCost), Is.LessThan(0.01));
            Assert.That(gotOrder.CreatedAt > newOrder.CreatedAt ?
                (gotOrder.CreatedAt - newOrder.CreatedAt).TotalSeconds :
                (newOrder.CreatedAt - gotOrder.CreatedAt).TotalSeconds, Is.LessThan(0.1));
            Assert.That(() => gotOrder.Client != null);
            Assert.That(gotOrder.Client.Id, Is.EqualTo(newOrder.Client.Id));
        }
    }
}
