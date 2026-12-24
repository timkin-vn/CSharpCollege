using Marketplace.Business.Services;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using Marketplace.UnitTests.TestDoubles;

namespace Marketplace.UnitTests.ServiceTests;

public class ProductMediaServiceTests
{
    private class FakeMediaRepository : IProductMediaRepository
    {
        public List<ProductImageDto> SavedImages { get; private set; } = new();

        public List<ProductCharacteristicDto> SavedCharacteristics { get; private set; } = new();

        public IEnumerable<ProductImageDto> GetImages(int productId) => SavedImages;

        public void ReplaceImages(int productId, IEnumerable<ProductImageDto> images) => SavedImages = images.ToList();

        public IEnumerable<ProductCharacteristicDto> GetCharacteristics(int productId) => SavedCharacteristics;

        public void ReplaceCharacteristics(int productId, IEnumerable<ProductCharacteristicDto> characteristics) =>
            SavedCharacteristics = characteristics.ToList();
    }

    private static ProductMediaService CreateService(FakeMediaRepository repo, bool admin = true) =>
        new(repo, admin ? FakeAdminRepository.SignedInSession() : FakeAdminRepository.AnonymousSession());

    [Test]
    public void SaveImages_NoMain_FirstBecomesMain()
    {
        var repo = new FakeMediaRepository();

        CreateService(repo).SaveImages(1, new[]
        {
            new ProductImage { Path = "products/a.png" },
            new ProductImage { Path = "products/b.png" },
        });

        Assert.That(repo.SavedImages.Count(i => i.IsMain), Is.EqualTo(1));
        Assert.That(repo.SavedImages[0].IsMain, Is.True);
    }

    [Test]
    public void SaveImages_SeveralMain_KeepsOnlyFirst()
    {
        var repo = new FakeMediaRepository();

        CreateService(repo).SaveImages(1, new[]
        {
            new ProductImage { Path = "a.png" },
            new ProductImage { Path = "b.png", IsMain = true },
            new ProductImage { Path = "c.png", IsMain = true },
        });

        Assert.That(repo.SavedImages.Count(i => i.IsMain), Is.EqualTo(1));
        Assert.That(repo.SavedImages[1].IsMain, Is.True);
    }

    [Test]
    public void SaveImages_TooMany_Throws()
    {
        var images = Enumerable.Range(0, 11).Select(i => new ProductImage { Path = $"{i}.png" });

        Assert.Throws<ServiceValidationException>(() => CreateService(new FakeMediaRepository()).SaveImages(1, images));
    }

    [Test]
    public void SaveCharacteristics_DuplicateNames_Throws()
    {
        var items = new[]
        {
            new ProductCharacteristic { Name = "Цвет", Value = "Чёрный" },
            new ProductCharacteristic { Name = "цвет", Value = "Белый" },
        };

        Assert.Throws<ServiceValidationException>(() => CreateService(new FakeMediaRepository()).SaveCharacteristics(1, items));
    }

    [Test]
    public void SaveCharacteristics_EmptyValue_Throws()
    {
        var items = new[] { new ProductCharacteristic { Name = "Цвет", Value = " " } };

        Assert.Throws<ServiceValidationException>(() => CreateService(new FakeMediaRepository()).SaveCharacteristics(1, items));
    }

    [Test]
    public void SaveCharacteristics_Valid_SavesWithOrder()
    {
        var repo = new FakeMediaRepository();

        CreateService(repo).SaveCharacteristics(1, new[]
        {
            new ProductCharacteristic { Name = "Цвет", Value = "Чёрный" },
            new ProductCharacteristic { Name = "Вес", Value = "200 г" },
        });

        Assert.That(repo.SavedCharacteristics.Select(c => c.SortOrder), Is.EqualTo(new[] { 0, 1 }));
    }

    [Test]
    public void SaveImages_WithoutAdminRights_Throws()
    {
        Assert.Throws<UnauthorizedAccessException>(() =>
            CreateService(new FakeMediaRepository(), admin: false).SaveImages(1, new List<ProductImage>()));
    }
}
