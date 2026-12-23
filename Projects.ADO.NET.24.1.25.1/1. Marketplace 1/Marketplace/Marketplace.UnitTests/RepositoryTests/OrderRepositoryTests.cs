using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Repositories;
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
        public void DeleteTest()
        {
            var rnd = new Random();
            var orderRepository = new OrderRepository();
            
        }
    }
}
