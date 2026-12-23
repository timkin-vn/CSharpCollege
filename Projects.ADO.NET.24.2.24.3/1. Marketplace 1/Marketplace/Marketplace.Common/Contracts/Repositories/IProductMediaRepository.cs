using Marketplace.Common.Dtos;

namespace Marketplace.Common.Contracts.Repositories;

public interface IProductMediaRepository
{
    IEnumerable<ProductImageDto> GetImages(int productId);

    /// <summary>Заменяет весь набор изображений товара (в одной транзакции).</summary>
    void ReplaceImages(int productId, IEnumerable<ProductImageDto> images);

    IEnumerable<ProductCharacteristicDto> GetCharacteristics(int productId);

    /// <summary>Заменяет весь набор характеристик товара (в одной транзакции).</summary>
    void ReplaceCharacteristics(int productId, IEnumerable<ProductCharacteristicDto> characteristics);
}
