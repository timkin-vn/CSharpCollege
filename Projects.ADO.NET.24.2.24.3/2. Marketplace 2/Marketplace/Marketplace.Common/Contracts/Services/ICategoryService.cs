using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Services;

public interface ICategoryService
{
    IEnumerable<ProductCategory> GetAll(string? search, bool? isActive);

    ProductCategory? GetById(int id);

    int Create(ProductCategory category);

    bool Update(ProductCategory category);

    bool SetActive(int id, bool isActive);

    /// <summary>Бросает ServiceValidationException, если у категории есть товары.</summary>
    bool Delete(int id);
}
