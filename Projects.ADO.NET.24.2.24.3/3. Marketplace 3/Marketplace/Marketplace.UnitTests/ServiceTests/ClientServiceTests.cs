using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.Business.Services;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.ServiceTests
{
    public class ClientServiceTests : DatabaseTests
    {
        [Test]
        public void CreateAndGetTest()
        {
            var rnd = new Random();
            var service = new ClientService(new ClientRepositoryDapper());
            var newClient = new Client
            {
                Login = $"Client{Guid.NewGuid():N}",
                FirstName = $"Name{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = service.Create(newClient);

            var gotClient = service.GetById(clientId);
            Assert.That(gotClient, Is.Not.Null);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(newClient.Login, Is.EqualTo(gotClient.Login));
            Assert.That(newClient.FirstName, Is.EqualTo(gotClient.FirstName));
            Assert.That(newClient.LastName, Is.EqualTo(gotClient.LastName));
            Assert.That(newClient.Address, Is.EqualTo(gotClient.Address));

            gotClient = service.GetByLogin(newClient.Login);
            Assert.That(gotClient, Is.Not.Null);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(newClient.Login, Is.EqualTo(gotClient.Login));
            Assert.That(newClient.FirstName, Is.EqualTo(gotClient.FirstName));
            Assert.That(newClient.LastName, Is.EqualTo(gotClient.LastName));
            Assert.That(newClient.Address, Is.EqualTo(gotClient.Address));
        }

        [Test]
        public void GetAllTest()
        {
            var rnd = new Random();
            var service = new ClientService(new ClientRepositoryDapper());
            var clients = service.GetAll();
            var newClient = new Client
            {
                Login = $"Client{Guid.NewGuid():N}",
                FirstName = $"Name{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = service.Create(newClient);

            Assert.That(clients.Any(), Is.True);

            var deleteResult = service.Delete(clientId);
            Assert.That(deleteResult, Is.True);
        }

        [Test]
        public void UpdateTest()
        {
            var rnd = new Random();
            var service = new ClientService(new ClientRepositoryDapper());
            var newClient = new Client
            {
                Login = $"Client{Guid.NewGuid():N}",
                FirstName = $"Name{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = service.Create(newClient);

            var gotClient = service.GetById(clientId);
            Assert.That(gotClient, Is.Not.Null);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(newClient.Login, Is.EqualTo(gotClient.Login));
            Assert.That(newClient.FirstName, Is.EqualTo(gotClient.FirstName));
            Assert.That(newClient.LastName, Is.EqualTo(gotClient.LastName));
            Assert.That(newClient.Address, Is.EqualTo(gotClient.Address));

            gotClient.Login = $"Client{Guid.NewGuid():N}";
            gotClient.FirstName = $"Name{rnd.Next(100)}";
            gotClient.LastName = $"LastName{rnd.Next(100)}";
            gotClient.Address = $"Address{rnd.Next(100)}";

            var updateResult = service.Update(gotClient);

            Assert.That(updateResult, Is.True);

            var gotClient2 = service.GetById(clientId);
            Assert.That(gotClient2, Is.Not.Null);

            Assert.That(gotClient2.Id, Is.EqualTo(gotClient.Id));
            Assert.That(gotClient2.Login, Is.EqualTo(gotClient.Login));
            Assert.That(gotClient2.FirstName, Is.EqualTo(gotClient.FirstName));
            Assert.That(gotClient2.LastName, Is.EqualTo(gotClient.LastName));
            Assert.That(gotClient2.Address, Is.EqualTo(gotClient.Address));

            var deleteResult = service.Delete(clientId);
            Assert.That(deleteResult, Is.True);
        }
    }
}
