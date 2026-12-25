using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.Business.Services;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.ServiceTests
{
    public class ProductServiceTests : DatabaseTests
    {
        [Test]
        public void CreateAndGetProductTest()
        {
            var rnd = new Random();
            var service = new ProductService(new ProductRepositoryDapper());
            var categories = service.GetAllCategories().ToList();

            var newProduct = new Product
            {
                Name = $"Product{rnd.Next(100)}",
                Description = $"Description{rnd.Next(100)}",
                Category = categories[rnd.Next(categories.Count())],
                Prices = new List<ProductPrice>(),
                Counts = new List<ProductCount>(),
            };

            var productId = service.CreateProduct(newProduct);

            var gotProduct = service.GetProductById(productId);
            Assert.That(gotProduct, Is.Not.Null);

            Assert.That(productId, Is.AtLeast(1));
            Assert.That(newProduct.Name, Is.EqualTo(gotProduct.Name));
            Assert.That(newProduct.Description, Is.EqualTo(gotProduct.Description));
            Assert.That(newProduct.Category.Id, Is.EqualTo(gotProduct.Category.Id));
            Assert.That(newProduct.Category.Name, Is.EqualTo(gotProduct.Category.Name));
        }
    }
}
