using Marketplace.Business.Mapping;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;

namespace Marketplace.Business.Services;

public class ProductMediaService : IProductMediaService
{
    private const int MaxCharacteristics = 50;

    private readonly IProductMediaRepository _repository;

    private readonly IAdminSession _session;

    public ProductMediaService(IProductMediaRepository repository, IAdminSession session)
    {
        _repository = repository;
        _session = session;
    }

    public IEnumerable<ProductImage> GetImages(int productId)
    {
        return _repository.GetImages(productId).Select(ProductMediaMapper.FromDto).ToList();
    }

    public void SaveImages(int productId, IEnumerable<ProductImage> images)
    {
        _session.EnsureAdmin();

        var list = images.ToList();
        if (list.Count > IProductMediaService.MaxImages)
        {
            throw new ServiceValidationException($"Можно загрузить не более {IProductMediaService.MaxImages} изображений.");
        }

        if (list.Any(i => string.IsNullOrWhiteSpace(i.Path)))
        {
            throw new ServiceValidationException("У изображения не указан файл.");
        }

        // Ровно одно главное изображение: если ни одного нет — первое, если несколько — только первое отмеченное.
        var mainIndex = list.FindIndex(i => i.IsMain);
        if (mainIndex < 0 && list.Count > 0)
        {
            mainIndex = 0;
        }

        for (var i = 0; i < list.Count; i++)
        {
            list[i].IsMain = i == mainIndex;
            list[i].SortOrder = i;
        }

        _repository.ReplaceImages(productId, list.Select(ProductMediaMapper.ToDto));
    }

    public IEnumerable<ProductCharacteristic> GetCharacteristics(int productId)
    {
        return _repository.GetCharacteristics(productId).Select(ProductMediaMapper.FromDto).ToList();
    }

    public void SaveCharacteristics(int productId, IEnumerable<ProductCharacteristic> characteristics)
    {
        _session.EnsureAdmin();

        var list = characteristics.ToList();
        var errors = new List<string>();

        if (list.Count > MaxCharacteristics)
        {
            errors.Add($"Можно указать не более {MaxCharacteristics} характеристик.");
        }

        foreach (var item in list)
        {
            item.Name = item.Name?.Trim() ?? string.Empty;
            item.Value = item.Value?.Trim() ?? string.Empty;

            if (item.Name.Length == 0 || item.Value.Length == 0)
            {
                errors.Add("У каждой характеристики должны быть название и значение.");
                break;
            }

            if (item.Name.Length > 200 || item.Value.Length > 500)
            {
                errors.Add($"Характеристика «{item.Name}»: название до 200, значение до 500 символов.");
                break;
            }
        }

        var duplicate = list.GroupBy(c => c.Name, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        if (duplicate != null)
        {
            errors.Add($"Характеристика «{duplicate.Key}» указана несколько раз.");
        }

        if (errors.Count > 0)
        {
            throw new ServiceValidationException(errors);
        }

        for (var i = 0; i < list.Count; i++)
        {
            list[i].SortOrder = i;
        }

        _repository.ReplaceCharacteristics(productId, list.Select(ProductMediaMapper.ToDto));
    }
}
