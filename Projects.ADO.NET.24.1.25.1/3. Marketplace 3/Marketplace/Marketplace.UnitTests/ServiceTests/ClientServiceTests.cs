using Marketplace.Business.Services;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.DataAccess.Repositories;
using Marketplace.UnitTests.RepositoryTests;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.ServiceTests
{
    public class ClientServiceTests
    {
        [Test]
        public void CreateAndGetTest()
        {
            var rnd = new Random();
            var service = new ClientService(new ClientRepositoryDapper());
            var newClient = new Client
            {
                Login = $"Client{rnd.Next(100)}",
                FirstName = $"FirstName{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = service.Create(newClient);

            var gotClient = service.GetById(clientId);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(gotClient.Login, Is.EqualTo(newClient.Login));
            Assert.That(gotClient.FirstName, Is.EqualTo(newClient.FirstName));
            Assert.That(gotClient.LastName, Is.EqualTo(newClient.LastName));
            Assert.That(gotClient.Address, Is.EqualTo(newClient.Address));

            gotClient = service.GetByLogin(newClient.Login);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(gotClient.Login, Is.EqualTo(newClient.Login));
            Assert.That(gotClient.FirstName, Is.EqualTo(newClient.FirstName));
            Assert.That(gotClient.LastName, Is.EqualTo(newClient.LastName));
            Assert.That(gotClient.Address, Is.EqualTo(newClient.Address));

            var deleteResult = service.Delete(clientId);
            Assert.That(deleteResult, Is.True);
        }

        [Test]
        public void GetAllTest()
        {
            var rnd = new Random();
            var service = new ClientService(new ClientRepositoryDapper());
            var newClient = new Client
            {
                Login = $"Client{rnd.Next(100)}",
                FirstName = $"FirstName{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = service.Create(newClient);

            var clients = service.GetAll();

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
                Login = $"Client{rnd.Next(100)}",
                FirstName = $"FirstName{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = service.Create(newClient);

            var gotClient = service.GetById(clientId);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(gotClient.Login, Is.EqualTo(newClient.Login));
            Assert.That(gotClient.FirstName, Is.EqualTo(newClient.FirstName));
            Assert.That(gotClient.LastName, Is.EqualTo(newClient.LastName));
            Assert.That(gotClient.Address, Is.EqualTo(newClient.Address));

            gotClient.Login = $"Client{rnd.Next(100)}";
            gotClient.FirstName = $"FirstName{rnd.Next(100)}";
            gotClient.LastName = $"LastName{rnd.Next(100)}";
            gotClient.Address = $"Address{rnd.Next(100)}";

            var updateResult = service.Update(gotClient);

            Assert.That(updateResult, Is.True);

            var gotClient2 = service.GetById(clientId);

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
