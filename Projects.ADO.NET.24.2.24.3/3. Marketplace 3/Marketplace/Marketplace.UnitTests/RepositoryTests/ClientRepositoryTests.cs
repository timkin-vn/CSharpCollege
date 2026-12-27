using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Marketplace.UnitTests.RepositoryTests
{
    public class ClientRepositoryTests : DatabaseTests
    {
        [Test]
        public void CreateAndGetTest()
        {
            var rnd = new Random();
            var repository = new ClientRepositoryDapper();
            var newClient = new ClientDto
            {
                Login = $"Client{Guid.NewGuid():N}",
                FirstName = $"Name{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = repository.Create(newClient);

            var gotClient = repository.GetById(clientId);
            Assert.That(gotClient, Is.Not.Null);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(newClient.Login, Is.EqualTo(gotClient.Login));
            Assert.That(newClient.FirstName, Is.EqualTo(gotClient.FirstName));
            Assert.That(newClient.LastName, Is.EqualTo(gotClient.LastName));
            Assert.That(newClient.Address, Is.EqualTo(gotClient.Address));

            gotClient = repository.GetByLogin(newClient.Login);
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
            var repository = new ClientRepositoryDapper();
            var newClient = new ClientDto
            {
                Login = $"Client{Guid.NewGuid():N}",
                FirstName = $"Name{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = repository.Create(newClient);

            var clients = repository.GetAll();
            Assert.That(clients.Any(), Is.True);

            var deleteResult = repository.Delete(clientId);
            Assert.That(deleteResult, Is.True);
        }

        [Test]
        public void UpdateTest()
        {
            var rnd = new Random();
            var repository = new ClientRepositoryDapper();
            var newClient = new ClientDto
            {
                Login = $"Client{Guid.NewGuid():N}",
                FirstName = $"Name{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = repository.Create(newClient);

            var gotClient = repository.GetById(clientId);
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

            var updateResult = repository.Update(gotClient);

            Assert.That(updateResult, Is.True);

            var gotClient2 = repository.GetById(clientId);
            Assert.That(gotClient2, Is.Not.Null);

            Assert.That(gotClient2.Id, Is.EqualTo(gotClient.Id));
            Assert.That(gotClient2.Login, Is.EqualTo(gotClient.Login));
            Assert.That(gotClient2.FirstName, Is.EqualTo(gotClient.FirstName));
            Assert.That(gotClient2.LastName, Is.EqualTo(gotClient.LastName));
            Assert.That(gotClient2.Address, Is.EqualTo(gotClient.Address));

            var deleteResult = repository.Delete(clientId);
            Assert.That(deleteResult, Is.True);
        }
    }
}
