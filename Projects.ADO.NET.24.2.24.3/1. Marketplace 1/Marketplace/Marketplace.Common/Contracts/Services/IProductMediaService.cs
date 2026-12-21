using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Services;

public interface IProductMediaService
{
    public const int MaxImages = 10;

    IEnumerable<ProductImage> GetImages(int productId);

    void SaveImages(int productId, IEnumerable<ProductImage> images);

    IEnumerable<ProductCharacteristic> GetCharacteristics(int productId);

    void SaveCharacteristics(int productId, IEnumerable<ProductCharacteristic> characteristics);
}
