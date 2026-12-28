using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.RepositoryTests
{
    public class ProductRepositoryTests
    {
        [Test]
        public void CreateAndGetTest()
        {
            var rnd = new Random();
            var repository = new ProductRepository();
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
            Assert.That(newProduct.Category.CategoryName, Is.EqualTo(gotProduct.Category.CategoryName));
        }

        // Главный тест. 3 товара, 6 записей цен (по 2 на товар) и 6 записей остатков
        // (1 + 3 + 2). Проверяем, что все цены/остатки принадлежат своему товару.
        [Test]
        public void GetAllProducts_AllPricesAndCountsBelongToCorrectProduct()
        {
            var repository = new ProductRepository();
            var cat = repository.GetAllCategories().First();
            var suffix = Guid.NewGuid().ToString("N").Substring(0, 8);

            // Товар 1: 2 цены, 1 остаток
            var p1Id = repository.CreateProduct(new ProductDto
            { Name = $"P1_{suffix}", Description = "D1", Category = cat });
            repository.AddProductPrice(new ProductPriceDto { ProductId = p1Id, Price = 100m, Date = DateTime.Now });
            repository.AddProductPrice(new ProductPriceDto { ProductId = p1Id, Price = 150m, Date = DateTime.Now });
            repository.AddProductCount(new ProductCountDto
            { ProductId = p1Id, Count = 10, Date = DateTime.Now, ChangeReason = "init" });

            // Товар 2: 2 цены, 3 остатка
            var p2Id = repository.CreateProduct(new ProductDto
            { Name = $"P2_{suffix}", Description = "D2", Category = cat });
            repository.AddProductPrice(new ProductPriceDto { ProductId = p2Id, Price = 200m, Date = DateTime.Now });
            repository.AddProductPrice(new ProductPriceDto { ProductId = p2Id, Price = 250m, Date = DateTime.Now });
            repository.AddProductCount(new ProductCountDto
            { ProductId = p2Id, Count = 5, Date = DateTime.Now, ChangeReason = "init" });
            repository.AddProductCount(new ProductCountDto
            { ProductId = p2Id, Count = 8, Date = DateTime.Now, ChangeReason = "add" });
            repository.AddProductCount(new ProductCountDto
            { ProductId = p2Id, Count = 12, Date = DateTime.Now, ChangeReason = "add" });

            // Товар 3: 2 цены, 2 остатка
            var p3Id = repository.CreateProduct(new ProductDto
            { Name = $"P3_{suffix}", Description = "D3", Category = cat });
            repository.AddProductPrice(new ProductPriceDto { ProductId = p3Id, Price = 300m, Date = DateTime.Now });
            repository.AddProductPrice(new ProductPriceDto { ProductId = p3Id, Price = 350m, Date = DateTime.Now });
            repository.AddProductCount(new ProductCountDto
            { ProductId = p3Id, Count = 20, Date = DateTime.Now, ChangeReason = "init" });
            repository.AddProductCount(new ProductCountDto
            { ProductId = p3Id, Count = 25, Date = DateTime.Now, ChangeReason = "add" });

            var createdIds = new[] { p1Id, p2Id, p3Id };

            // Загрузка всех товаров
            var ourProducts = repository.GetAllProducts()
                .Where(p => createdIds.Contains(p.Id))
                .ToList();

            Assert.That(ourProducts.Count, Is.EqualTo(3), "Должно найтись 3 созданных товара");

            // Ключевая проверка: 3 товара, но 6 записей цен и 6 записей остатков
            Assert.That(ourProducts.Sum(p => p.Prices.Count()), Is.EqualTo(6),
                "Всего должно быть 6 записей цен (2 на товар)");
            Assert.That(ourProducts.Sum(p => p.Counts.Count()), Is.EqualTo(6),
                "Всего должно быть 6 записей остатков (1 + 3 + 2)");

            // Проверка принадлежности цен/остатков конкретному товару
            foreach (var product in ourProducts)
            {
                Assert.That(product.Prices.All(pr => pr.ProductId == product.Id), Is.True,
                    $"Все цены товара {product.Id} должны иметь ProductId == {product.Id}");
                Assert.That(product.Counts.All(pc => pc.ProductId == product.Id), Is.True,
                    $"Все остатки товара {product.Id} должны иметь ProductId == {product.Id}");
            }

            // Точные значения по каждому товару
            var p1 = ourProducts.First(p => p.Id == p1Id);
            Assert.That(p1.Prices.Select(pr => pr.Price).OrderBy(x => x).ToList(),
                Is.EqualTo(new[] { 100m, 150m }));
            Assert.That(p1.Counts.Count(), Is.EqualTo(1));

            var p2 = ourProducts.First(p => p.Id == p2Id);
            Assert.That(p2.Prices.Select(pr => pr.Price).OrderBy(x => x).ToList(),
                Is.EqualTo(new[] { 200m, 250m }));
            Assert.That(p2.Counts.Select(pc => pc.Count).OrderBy(x => x).ToList(),
                Is.EqualTo(new[] { 5, 8, 12 }));

            var p3 = ourProducts.First(p => p.Id == p3Id);
            Assert.That(p3.Prices.Select(pr => pr.Price).OrderBy(x => x).ToList(),
                Is.EqualTo(new[] { 300m, 350m }));
            Assert.That(p3.Counts.Select(pc => pc.Count).OrderBy(x => x).ToList(),
                Is.EqualTo(new[] { 20, 25 }));

            // Загрузка по категории
            var ourProductsInCat = repository.GetProductsByCategory(cat.Id)
                .Where(p => createdIds.Contains(p.Id))
                .ToList();

            Assert.That(ourProductsInCat.Count, Is.EqualTo(3),
                "Все 3 товара должны быть в категории");

            foreach (var product in ourProductsInCat)
            {
                Assert.That(product.Category.Id, Is.EqualTo(cat.Id),
                    $"Категория товара {product.Id} должна быть {cat.Id}");
                Assert.That(product.Prices.All(pr => pr.ProductId == product.Id), Is.True,
                    $"Цены товара {product.Id} не должны «протекать» от других товаров");
                Assert.That(product.Counts.All(pc => pc.ProductId == product.Id), Is.True,
                    $"Остатки товара {product.Id} не должны «протекать» от других товаров");
            }
        }

        // Проверка, что GetProductById возвращает заполненные цены и остатки, а не пустые списки.
        [Test]
        public void GetProductById_ReturnsPricesAndCounts()
        {
            var repository = new ProductRepository();
            var cat = repository.GetAllCategories().First();

            var productId = repository.CreateProduct(new ProductDto
            {
                Name = $"Single_{Guid.NewGuid():N}",
                Description = "Single",
                Category = cat,
            });

            repository.AddProductPrice(new ProductPriceDto { ProductId = productId, Price = 42m, Date = DateTime.Now });
            repository.AddProductCount(new ProductCountDto
            { ProductId = productId, Count = 7, Date = DateTime.Now, ChangeReason = "init" });

            var got = repository.GetProductById(productId);

            Assert.That(got, Is.Not.Null);
            Assert.That(got.Prices.Count(), Is.EqualTo(1));
            Assert.That(got.Prices.First().Price, Is.EqualTo(42m));
            Assert.That(got.Prices.First().ProductId, Is.EqualTo(productId));

            Assert.That(got.Counts.Count(), Is.EqualTo(1));
            Assert.That(got.Counts.First().Count, Is.EqualTo(7));
            Assert.That(got.Counts.First().ProductId, Is.EqualTo(productId));
        }

        [Test]
        public void UpdateProductTest()
        {
            var repository = new ProductRepository();
            var categories = repository.GetAllCategories().ToList();
            var cat1 = categories[0];
            var cat2 = categories.Count > 1 ? categories[1] : categories[0];

            var productId = repository.CreateProduct(new ProductDto
            {
                Name = $"ToUpdate_{Guid.NewGuid():N}",
                Description = "oldDesc",
                Category = cat1,
            });

            var loaded = repository.GetProductById(productId);
            Assert.That(loaded.Category.Id, Is.EqualTo(cat1.Id));

            var newName = $"Updated_{Guid.NewGuid():N}";
            var newDesc = $"UpdatedDesc_{Guid.NewGuid():N}";
            loaded.Name = newName;
            loaded.Description = newDesc;
            loaded.Category = cat2;

            var updateResult = repository.UpdateProduct(loaded);
            Assert.That(updateResult, Is.True);

            var reloaded = repository.GetProductById(productId);
            Assert.That(reloaded.Name, Is.EqualTo(newName));
            Assert.That(reloaded.Description, Is.EqualTo(newDesc));
            Assert.That(reloaded.Category.Id, Is.EqualTo(cat2.Id));
        }

        // После смены категории товар должен пропасть из старой категории и появиться в новой.
        [Test]
        public void UpdateProduct_ChangeCategory_ProductMovesBetweenCategories()
        {
            var repository = new ProductRepository();
            var categories = repository.GetAllCategories().ToList();
            if (categories.Count < 2)
            {
                Assert.Ignore("Нужно минимум 2 категории для этого теста");
            }

            var cat1 = categories[0];
            var cat2 = categories[1];

            var productId = repository.CreateProduct(new ProductDto
            {
                Name = $"Move_{Guid.NewGuid():N}",
                Description = "Move",
                Category = cat1,
            });

            // Изначально в cat1
            Assert.That(repository.GetProductsByCategory(cat1.Id).Any(p => p.Id == productId),
                Is.True, "Товар должен быть в cat1 до обновления");
            Assert.That(repository.GetProductsByCategory(cat2.Id).Any(p => p.Id == productId),
                Is.False, "Товара не должно быть в cat2 до обновления");

            var loaded = repository.GetProductById(productId);
            loaded.Category = cat2;
            Assert.That(repository.UpdateProduct(loaded), Is.True);

            // После обновления в cat2, но не в cat1
            Assert.That(repository.GetProductsByCategory(cat1.Id).Any(p => p.Id == productId),
                Is.False, "Товара не должно быть в cat1 после обновления");
            Assert.That(repository.GetProductsByCategory(cat2.Id).Any(p => p.Id == productId),
                Is.True, "Товар должен быть в cat2 после обновления");
            Assert.That(repository.GetProductById(productId).Category.Id, Is.EqualTo(cat2.Id));
        }

        [Test]
        public void UpdateCategoryTest()
        {
            var repository = new ProductRepository();
            var originalName = $"Cat_{Guid.NewGuid():N}";

            var created = repository.CreateCategory(new ProductCategoryDto
            { CategoryName = originalName });

            Assert.That(created.Id, Is.AtLeast(1));

            // Проверили, что категория создана
            var found = repository.GetAllCategories().FirstOrDefault(c => c.Id == created.Id);
            Assert.That(found, Is.Not.Null);
            Assert.That(found.CategoryName, Is.EqualTo(originalName));

            // Обновление имени
            var updatedName = $"CatUpdated_{Guid.NewGuid():N}";
            created.CategoryName = updatedName;

            var updated = repository.UpdateCategory(created);
            Assert.That(updated, Is.Not.Null);
            Assert.That(updated.CategoryName, Is.EqualTo(updatedName));

            // Перепроверяем через GetAllCategories
            var foundAfter = repository.GetAllCategories().FirstOrDefault(c => c.Id == created.Id);
            Assert.That(foundAfter, Is.Not.Null);
            Assert.That(foundAfter.CategoryName, Is.EqualTo(updatedName));
        }


    }
}
