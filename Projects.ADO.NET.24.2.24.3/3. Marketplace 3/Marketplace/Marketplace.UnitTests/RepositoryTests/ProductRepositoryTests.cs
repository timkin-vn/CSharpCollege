using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Dapper.Repositories;

namespace Marketplace.UnitTests.RepositoryTests;

// Интеграционный тест: требуется БД PostgreSQL с применённой миграцией 001_admin_panel.sql.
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
            Sku = $"T-{Guid.NewGuid():N}"[..20],
            Description = $"Description{rnd.Next(100)}",
            Category = categories[rnd.Next(categories.Count)],
        };

        var productId = repository.CreateProduct(newProduct);

        var gotProduct = repository.GetProductById(productId)!;

        Assert.That(productId, Is.AtLeast(1));
        Assert.That(gotProduct.Name, Is.EqualTo(newProduct.Name));
        Assert.That(gotProduct.Sku, Is.EqualTo(newProduct.Sku));
        Assert.That(gotProduct.Description, Is.EqualTo(newProduct.Description));
        Assert.That(gotProduct.Category.Id, Is.EqualTo(newProduct.Category.Id));
        Assert.That(gotProduct.Category.Name, Is.EqualTo(newProduct.Category.Name));

        repository.DeleteProduct(productId);
    }

    [Test]
    public void GetProducts_SearchBySku_FindsProduct()
    {
        var repository = new ProductRepositoryDapper();
        var category = repository.GetAllCategories().First();
        var sku = $"S-{Guid.NewGuid():N}"[..20];
        var id = repository.CreateProduct(new ProductDto { Name = "Поиск", Sku = sku, Category = category });

        var found = repository.GetProducts(new ProductFilter { Search = sku }).ToList();

        Assert.That(found.Select(p => p.Id), Does.Contain(id));

        repository.DeleteProduct(id);
    }
}
