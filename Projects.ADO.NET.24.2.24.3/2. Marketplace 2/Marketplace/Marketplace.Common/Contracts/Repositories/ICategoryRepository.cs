using Marketplace.Common.Dtos;

namespace Marketplace.Common.Contracts.Repositories;

public interface ICategoryRepository
{
    IEnumerable<ProductCategoryDto> GetAll(string? search, bool? isActive);

    ProductCategoryDto? GetById(int id);

    int Create(ProductCategoryDto category);

    bool Update(ProductCategoryDto category);

    bool SetActive(int id, bool isActive);

    bool Delete(int id);

    /// <summary>Сколько товаров (включая скрытые) ссылаются на категорию.</summary>
    int CountProducts(int categoryId);

    bool NameExists(string name, int excludeId);
}
