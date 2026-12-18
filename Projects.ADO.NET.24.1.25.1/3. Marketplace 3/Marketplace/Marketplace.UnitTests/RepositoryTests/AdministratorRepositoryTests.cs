using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Dapper.Repositories;

namespace Marketplace.UnitTests.RepositoryTests
{
    public class AdministratorRepositoryTests
    {
        [Test]
        public void CreateTest()
        {
            var rnd = new Random();
            var repository = new AdministratorRepositoryDapper();
            var newAdministrator = new AdministratorDto
            {
                Login = $"Login{rnd.Next(100)}",
                FirstName = $"FirstName{rnd.Next(100)}",
                MiddleName = $"MiddleName{rnd.Next(100)}",
                LastName = $"LastName{rnd.Next(100)}",
                Phone = $"8(831)234-67-90",
                Password = $"Password{rnd.Next(100)}",
                Age = 19
            };
            var administratorId = repository.Create(newAdministrator);
            var gotAdministrator = repository.GetById(administratorId);
            Assert.Multiple(() =>
            {
                Assert.That(gotAdministrator.Id, Is.AtLeast(1));
                Assert.That(gotAdministrator.FirstName, Is.EqualTo(newAdministrator.FirstName));
                Assert.That(gotAdministrator.LastName, Is.EqualTo(newAdministrator.LastName));
                Assert.That(gotAdministrator.MiddleName, Is.EqualTo(newAdministrator.MiddleName));
                Assert.That(gotAdministrator.Age, Is.EqualTo(newAdministrator.Age));
                Assert.That(gotAdministrator.Login, Is.EqualTo(newAdministrator.Login));
                Assert.That(gotAdministrator.Phone, Is.EqualTo(newAdministrator.Phone));
                Assert.That(gotAdministrator.Password, Is.EqualTo(newAdministrator.Password));
            });
        }
    }
}
