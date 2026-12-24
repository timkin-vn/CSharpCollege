using Marketplace.Business.Mapping;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;

namespace Marketplace.Business.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    private readonly IAdminSession _session;

    public CategoryService(ICategoryRepository repository, IAdminSession session)
    {
        _repository = repository;
        _session = session;
    }

    public IEnumerable<ProductCategory> GetAll(string? search, bool? isActive)
    {
        return _repository.GetAll(search, isActive).Select(c => CategoryMapper.FromDto(c)!).ToList();
    }

    public ProductCategory? GetById(int id)
    {
        return CategoryMapper.FromDto(_repository.GetById(id));
    }

    public int Create(ProductCategory category)
    {
        _session.EnsureAdmin();
        Validate(category);

        return _repository.Create(CategoryMapper.ToDto(category));
    }

    public bool Update(ProductCategory category)
    {
        _session.EnsureAdmin();

        if (_repository.GetById(category.Id) == null)
        {
            throw new ServiceValidationException("Категория не найдена. Возможно, она уже удалена.");
        }

        Validate(category);

        return _repository.Update(CategoryMapper.ToDto(category));
    }

    public bool SetActive(int id, bool isActive)
    {
        _session.EnsureAdmin();
        return _repository.SetActive(id, isActive);
    }

    public bool Delete(int id)
    {
        _session.EnsureAdmin();

        var productsCount = _repository.CountProducts(id);
        if (productsCount > 0)
        {
            throw new ServiceValidationException(
                $"Нельзя удалить категорию: в ней товаров — {productsCount}. " +
                "Сначала перенесите или удалите товары либо деактивируйте категорию.");
        }

        return _repository.Delete(id);
    }

    private void Validate(ProductCategory category)
    {
        var errors = new List<string>();
        var name = category.Name?.Trim() ?? string.Empty;

        if (name.Length < 2 || name.Length > 100)
        {
            errors.Add("Название категории должно содержать от 2 до 100 символов.");
        }
        else if (_repository.NameExists(name, category.Id))
        {
            errors.Add("Категория с таким названием уже существует.");
        }

        if ((category.Description?.Length ?? 0) > 1000)
        {
            errors.Add("Описание не должно превышать 1000 символов.");
        }

        if (category.SortOrder < 0)
        {
            errors.Add("Порядок отображения не может быть отрицательным.");
        }

        if (errors.Count > 0)
        {
            throw new ServiceValidationException(errors);
        }

        category.Name = name;
        category.Description = category.Description?.Trim() ?? string.Empty;
    }
}
