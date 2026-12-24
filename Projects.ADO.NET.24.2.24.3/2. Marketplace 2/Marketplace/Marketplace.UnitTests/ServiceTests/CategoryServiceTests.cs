using Marketplace.Business.Services;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using Marketplace.UnitTests.TestDoubles;

namespace Marketplace.UnitTests.ServiceTests;

public class CategoryServiceTests
{
    private class FakeCategoryRepository : ICategoryRepository
    {
        public List<ProductCategoryDto> Items { get; } = new();

        public int ProductsInCategory { get; set; }

        public IEnumerable<ProductCategoryDto> GetAll(string? search, bool? isActive) => Items;

        public ProductCategoryDto? GetById(int id) => Items.FirstOrDefault(c => c.Id == id);

        public int Create(ProductCategoryDto category)
        {
            category.Id = Items.Count + 1;
            Items.Add(category);
            return category.Id;
        }

        public bool Update(ProductCategoryDto category) => true;

        public bool SetActive(int id, bool isActive) => true;

        public bool Delete(int id) => Items.RemoveAll(c => c.Id == id) > 0;

        public int CountProducts(int categoryId) => ProductsInCategory;

        public bool NameExists(string name, int excludeId) =>
            Items.Any(c => c.Id != excludeId && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    private static CategoryService CreateService(FakeCategoryRepository repo, bool admin = true) =>
        new(repo, admin ? FakeAdminRepository.SignedInSession() : FakeAdminRepository.AnonymousSession());

    [Test]
    public void Create_ValidCategory_ReturnsId()
    {
        var service = CreateService(new FakeCategoryRepository());

        var id = service.Create(new ProductCategory { Name = "  Телефоны " });

        Assert.That(id, Is.EqualTo(1));
    }

    [Test]
    public void Create_ShortName_Throws()
    {
        var service = CreateService(new FakeCategoryRepository());

        Assert.Throws<ServiceValidationException>(() => service.Create(new ProductCategory { Name = "A" }));
    }

    [Test]
    public void Create_DuplicateName_Throws()
    {
        var repo = new FakeCategoryRepository();
        var service = CreateService(repo);
        service.Create(new ProductCategory { Name = "Ноутбуки" });

        Assert.Throws<ServiceValidationException>(() => service.Create(new ProductCategory { Name = "ноутбуки" }));
    }

    [Test]
    public void Delete_CategoryWithProducts_Throws()
    {
        var repo = new FakeCategoryRepository { ProductsInCategory = 3 };
        var service = CreateService(repo);

        Assert.Throws<ServiceValidationException>(() => service.Delete(1));
    }

    [Test]
    public void Delete_EmptyCategory_Succeeds()
    {
        var repo = new FakeCategoryRepository();
        var service = CreateService(repo);
        var id = service.Create(new ProductCategory { Name = "Аксессуары" });

        Assert.That(service.Delete(id), Is.True);
    }

    [Test]
    public void Create_WithoutAdminRights_Throws()
    {
        var service = CreateService(new FakeCategoryRepository(), admin: false);

        Assert.Throws<UnauthorizedAccessException>(() => service.Create(new ProductCategory { Name = "Телевизоры" }));
    }
}
