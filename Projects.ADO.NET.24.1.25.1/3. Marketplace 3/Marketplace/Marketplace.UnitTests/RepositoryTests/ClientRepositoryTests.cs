using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.DataAccess.EF.Repositories;
using Marketplace.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.RepositoryTests
{
    public class ClientRepositoryTests
    {
        [Test]
        public void CreateAndGetTest()
        {
            var rnd = new Random();
            var repository = new ClientRepositoryDapper();
            var newClient = new ClientDto
            {
                Login = $"Client{rnd.Next(100)}",
                FirstName = $"FirstName{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = repository.Create(newClient);

            var gotClient = repository.GetById(clientId);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(gotClient.Login, Is.EqualTo(newClient.Login));
            Assert.That(gotClient.FirstName, Is.EqualTo(newClient.FirstName));
            Assert.That(gotClient.LastName, Is.EqualTo(newClient.LastName));
            Assert.That(gotClient.Address, Is.EqualTo(newClient.Address));

            gotClient = repository.GetByLogin(newClient.Login);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(gotClient.Login, Is.EqualTo(newClient.Login));
            Assert.That(gotClient.FirstName, Is.EqualTo(newClient.FirstName));
            Assert.That(gotClient.LastName, Is.EqualTo(newClient.LastName));
            Assert.That(gotClient.Address, Is.EqualTo(newClient.Address));

            var deleteResult = repository.Delete(clientId);
            Assert.That(deleteResult, Is.True);
        }

        [Test]
        public void GetAllTest()
        {
            var rnd = new Random();
            var repository = new ClientRepositoryDapper();
            var newClient = new ClientDto
            {
                Login = $"Client{rnd.Next(100)}",
                FirstName = $"FirstName{rnd.Next(100)}",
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
                Login = $"Client{rnd.Next(100)}",
                FirstName = $"FirstName{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Address = $"Address{rnd.Next(100)}",
            };

            var clientId = repository.Create(newClient);

            var gotClient = repository.GetById(clientId);

            Assert.That(gotClient.Id, Is.AtLeast(1));
            Assert.That(gotClient.Login, Is.EqualTo(newClient.Login));
            Assert.That(gotClient.FirstName, Is.EqualTo(newClient.FirstName));
            Assert.That(gotClient.LastName, Is.EqualTo(newClient.LastName));
            Assert.That(gotClient.Address, Is.EqualTo(newClient.Address));

            gotClient.Login = $"Client{rnd.Next(100)}";
            gotClient.FirstName = $"FirstName{rnd.Next(100)}";
            gotClient.LastName = $"LastName{rnd.Next(100)}";
            gotClient.Address = $"Address{rnd.Next(100)}";

            var updateResult = repository.Update(gotClient);

            Assert.That(updateResult, Is.True);

            var gotClient2 = repository.GetById(clientId);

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
