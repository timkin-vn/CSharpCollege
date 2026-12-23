using Marketplace.Business.Services;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.ServiceTests
{
    public class ProductServiceTests
    {
        [Test]
        public void CreateAndGetTest()
        {
            var rnd = new Random();
            var service = new ProductService(new ProductRepository());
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

            Assert.That(productId, Is.AtLeast(1));
            Assert.That(newProduct.Name, Is.EqualTo(gotProduct.Name));
            Assert.That(newProduct.Description, Is.EqualTo(gotProduct.Description));
            Assert.That(newProduct.Category.Id, Is.EqualTo(gotProduct.Category.Id));
            Assert.That(newProduct.Category.CategoryName, Is.EqualTo(gotProduct.Category.CategoryName));
        }

        // Сервис должен сложить цены и остатки в репозиторий и вернуть при чтении.
        [Test]
        public void CreateAndGet_WithPricesAndCounts()
        {
            var service = new ProductService(new ProductRepository());
            var cat = service.GetAllCategories().First();

            var newProduct = new Product
            {
                Name = $"SvcFull_{Guid.NewGuid():N}",
                Description = "Full",
                Category = cat,
                Prices = new List<ProductPrice>
                {
                    new ProductPrice { Price = 100m, Date = DateTime.Now },
                    new ProductPrice { Price = 200m, Date = DateTime.Now },
                },
                Counts = new List<ProductCount>
                {
                    new ProductCount { Count = 15, ChangeReason = "init", Date = DateTime.Now },
                },
            };

            var productId = service.CreateProduct(newProduct);
            var got = service.GetProductById(productId);

            Assert.That(got.Prices.Count(), Is.EqualTo(2));
            Assert.That(got.Prices.Select(p => p.Price).OrderBy(x => x).ToList(),
                Is.EqualTo(new[] { 100m, 200m }));
            Assert.That(got.Prices.All(p => p.ProductId == productId), Is.True);

            Assert.That(got.Counts.Count(), Is.EqualTo(1));
            Assert.That(got.Counts.First().Count, Is.EqualTo(15));
            Assert.That(got.Counts.All(c => c.ProductId == productId), Is.True);
        }


        // Сценарий 3 товара, 6 записей, но через сервис.
        [Test]
        public void GetAllProducts_AllPricesAndCountsBelongToCorrectProduct()
        {
            var service = new ProductService(new ProductRepository());
            var cat = service.GetAllCategories().First();
            var suffix = Guid.NewGuid().ToString("N").Substring(0, 8);

            var p1 = service.CreateProduct(new Product
            {
                Name = $"SvcP1_{suffix}",
                Description = "D1",
                Category = cat,
                Prices = new List<ProductPrice>
                {
                    new ProductPrice { Price = 100m, Date = DateTime.Now },
                    new ProductPrice { Price = 150m, Date = DateTime.Now },
                },
                Counts = new List<ProductCount>
                {
                    new ProductCount { Count = 10, ChangeReason = "init", Date = DateTime.Now },
                },
            });

            var p2 = service.CreateProduct(new Product
            {
                Name = $"SvcP2_{suffix}",
                Description = "D2",
                Category = cat,
                Prices = new List<ProductPrice>
                {
                    new ProductPrice { Price = 200m, Date = DateTime.Now },
                    new ProductPrice { Price = 250m, Date = DateTime.Now },
                },
                Counts = new List<ProductCount>
                {
                    new ProductCount { Count = 5, ChangeReason = "init", Date = DateTime.Now },
                    new ProductCount { Count = 8, ChangeReason = "add", Date = DateTime.Now },
                    new ProductCount { Count = 12, ChangeReason = "add", Date = DateTime.Now },
                },
            });

            var p3 = service.CreateProduct(new Product
            {
                Name = $"SvcP3_{suffix}",
                Description = "D3",
                Category = cat,
                Prices = new List<ProductPrice>
                {
                    new ProductPrice { Price = 300m, Date = DateTime.Now },
                    new ProductPrice { Price = 350m, Date = DateTime.Now },
                },
                Counts = new List<ProductCount>
                {
                    new ProductCount { Count = 20, ChangeReason = "init", Date = DateTime.Now },
                    new ProductCount { Count = 25, ChangeReason = "add", Date = DateTime.Now },
                },
            });

            var createdIds = new[] { p1, p2, p3 };

            var ourProducts = service.GetAllProducts()
                .Where(p => createdIds.Contains(p.Id))
                .ToList();

            Assert.That(ourProducts.Count, Is.EqualTo(3));
            Assert.That(ourProducts.Sum(p => p.Prices.Count()), Is.EqualTo(6));
            Assert.That(ourProducts.Sum(p => p.Counts.Count()), Is.EqualTo(6));

            foreach (var product in ourProducts)
            {
                Assert.That(product.Prices.All(pr => pr.ProductId == product.Id), Is.True,
                    $"Цены товара {product.Id} должны принадлежать ему же");
                Assert.That(product.Counts.All(pc => pc.ProductId == product.Id), Is.True,
                    $"Остатки товара {product.Id} должны принадлежать ему же");
            }

            // Загрузка по категории
            var inCategory = service.GetProductsByCategory(cat.Id)
                .Where(p => createdIds.Contains(p.Id))
                .ToList();

            Assert.That(inCategory.Count, Is.EqualTo(3));
            foreach (var product in inCategory)
            {
                Assert.That(product.Category.Id, Is.EqualTo(cat.Id));
                Assert.That(product.Prices.All(pr => pr.ProductId == product.Id), Is.True);
                Assert.That(product.Counts.All(pc => pc.ProductId == product.Id), Is.True);
            }
        }

        [Test]
        public void UpdateProduct_ChangeCategory_ProductMovesBetweenCategories()
        {
            var service = new ProductService(new ProductRepository());
            var categories = service.GetAllCategories().ToList();
            if (categories.Count < 2)
            {
                Assert.Ignore("Нужно минимум 2 категории для этого теста");
            }

            var cat1 = categories[0];
            var cat2 = categories[1];

            var productId = service.CreateProduct(new Product
            {
                Name = $"SvcMove_{Guid.NewGuid():N}",
                Description = "Move",
                Category = cat1,
                Prices = new List<ProductPrice>(),
                Counts = new List<ProductCount>(),
            });

            Assert.That(service.GetProductsByCategory(cat1.Id).Any(p => p.Id == productId), Is.True);
            Assert.That(service.GetProductsByCategory(cat2.Id).Any(p => p.Id == productId), Is.False);

            var loaded = service.GetProductById(productId);
            loaded.Category = cat2;
            Assert.That(service.UpdateProduct(loaded), Is.True);

            Assert.That(service.GetProductsByCategory(cat1.Id).Any(p => p.Id == productId), Is.False);
            Assert.That(service.GetProductsByCategory(cat2.Id).Any(p => p.Id == productId), Is.True);
            Assert.That(service.GetProductById(productId).Category.Id, Is.EqualTo(cat2.Id));
        }

        [Test]
        public void UpdateProductTest()
        {
            var service = new ProductService(new ProductRepository());
            var categories = service.GetAllCategories().ToList();
            var cat1 = categories[0];
            var cat2 = categories.Count > 1 ? categories[1] : categories[0];

            var productId = service.CreateProduct(new Product
            {
                Name = $"SvcUpdate_{Guid.NewGuid():N}",
                Description = "old",
                Category = cat1,
                Prices = new List<ProductPrice>(),
                Counts = new List<ProductCount>(),
            });

            var loaded = service.GetProductById(productId);
            var newName = $"SvcUpdated_{Guid.NewGuid():N}";
            loaded.Name = newName;
            loaded.Description = "newDesc";
            loaded.Category = cat2;

            Assert.That(service.UpdateProduct(loaded), Is.True);

            var reloaded = service.GetProductById(productId);
            Assert.That(reloaded.Name, Is.EqualTo(newName));
            Assert.That(reloaded.Description, Is.EqualTo("newDesc"));
            Assert.That(reloaded.Category.Id, Is.EqualTo(cat2.Id));
        }

        [Test]
        public void UpdateCategoryTest()
        {
            var service = new ProductService(new ProductRepository());
            var originalName = $"SvcCat_{Guid.NewGuid():N}";

            var created = service.CreateCategory(new ProductCategory
            { CategoryName = originalName });

            Assert.That(created.Id, Is.AtLeast(1));

            var updatedName = $"SvcCatUpdated_{Guid.NewGuid():N}";
            created.CategoryName = updatedName;

            var updated = service.UpdateCategory(created);
            Assert.That(updated, Is.Not.Null);
            Assert.That(updated.CategoryName, Is.EqualTo(updatedName));

            var found = service.GetAllCategories().FirstOrDefault(c => c.Id == created.Id);
            Assert.That(found, Is.Not.Null);
            Assert.That(found.CategoryName, Is.EqualTo(updatedName));
        }

        [Test]
        public void UpdateProductCountTest()
        {
            var service = new ProductService(new ProductRepository());
            var cat = service.GetAllCategories().First();

            var productId = service.CreateProduct(new Product
            {
                Name = $"SvcCount_{Guid.NewGuid():N}",
                Description = "D",
                Category = cat,
                Prices = new List<ProductPrice>(),
                Counts = new List<ProductCount>
                {
                    new ProductCount { Count = 10, ChangeReason = "init", Date = DateTime.Now },
                },
            });

            Assert.That(service.UpdateProductCount(productId, 5, "add"), Is.True);

            var got = service.GetProductById(productId);
            Assert.That(got.Counts.Count(), Is.EqualTo(2));
            // Последняя запись по Id должна быть 15
            Assert.That(got.Counts.OrderBy(c => c.Id).Last().Count, Is.EqualTo(15));
        }
    }
}


