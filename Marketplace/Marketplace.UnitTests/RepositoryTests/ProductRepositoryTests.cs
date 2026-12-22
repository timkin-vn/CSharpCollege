using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.Repositories;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Marketplace.UnitTests.RepositoryTests
{
    public class ProductRepositoryTests
    {
        [Test]
        public void CreateAndGetProductTest()
        {
            var rnd = new Random();
            var repository = new ProductRepositoryDapper();
            var categories = repository.GetAllCategories().ToList();

            var newProduct = new ProductDto
            {
                Name = $"Product{rnd.Next(100)}",
                Description = $"Description{rnd.Next(100)}",
                Category = categories[rnd.Next(categories.Count())],
            };

            var productId = repository.CreateProduct(newProduct);

            var gotProduct = repository.GetProductById(productId);

            Assert.That(productId, Is.AtLeast(1));
            Assert.That(newProduct.Name, Is.EqualTo(gotProduct.Name));
            Assert.That(newProduct.Description, Is.EqualTo(gotProduct.Description));
            Assert.That(newProduct.Category.Id, Is.EqualTo(gotProduct.Category.Id));
            Assert.That(newProduct.Category.Name, Is.EqualTo(gotProduct.Category.Name));
        }
    }
}
