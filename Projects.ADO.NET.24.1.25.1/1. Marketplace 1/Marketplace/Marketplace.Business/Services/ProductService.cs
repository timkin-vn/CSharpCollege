using Marketplace.Business.Mapping;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using System.Text.RegularExpressions;

namespace Marketplace.Business.Services;

public class ProductService : IProductService
{
    private static readonly Regex SkuRegex = new(@"^[A-Za-z0-9][A-Za-z0-9\-_.]{2,63}$", RegexOptions.Compiled);

    private readonly IProductRepository _productRepository;

    private readonly IAdminSession _session;

    public ProductService(IProductRepository productRepository, IAdminSession session)
    {
        _productRepository = productRepository;
        _session = session;
    }

    public IEnumerable<ProductCategory> GetAllCategories()
    {
        return _productRepository.GetAllCategories().Select(c => CategoryMapper.FromDto(c)!).ToList();
    }

    public IEnumerable<Product> GetAllProducts() => GetProducts(new ProductFilter());

    public IEnumerable<Product> GetProducts(ProductFilter filter)
    {
        return _productRepository.GetProducts(filter).Select(p => ProductMapper.FromDto(p)!).ToList();
    }

    public IEnumerable<Product> GetProductsByCategory(int categoryId)
    {
        return _productRepository.GetProductsByCategory(categoryId).Select(p => ProductMapper.FromDto(p)!).ToList();
    }

    public Product? GetProductById(int productId)
    {
        return ProductMapper.FromDto(_productRepository.GetProductById(productId));
    }

    public int CreateProduct(Product product)
    {
        _session.EnsureAdmin();
        Validate(product, 0);

        var productId = _productRepository.CreateProduct(ProductMapper.ToDto(product));
        var createDate = DateTime.Now;

        foreach (var pp in product.Prices ?? Enumerable.Empty<ProductPrice>())
        {
            _productRepository.AddProductPrice(new ProductPriceDto
            {
                ProductId = productId,
                Price = pp.Price,
                Date = createDate,
            });
        }

        foreach (var pc in product.Counts ?? Enumerable.Empty<ProductCount>())
        {
            _productRepository.AddProductCount(new ProductCountDto
            {
                ProductId = productId,
                Count = pc.Count,
                Date = createDate,
                ChangeReason = string.IsNullOrWhiteSpace(pc.ChangeReason) ? "Начальный остаток" : pc.ChangeReason,
            });
        }

        return productId;
    }

    public bool UpdateProduct(Product product)
    {
        _session.EnsureAdmin();

        var existing = _productRepository.GetProductById(product.Id);
        if (existing == null)
        {
            throw new ServiceValidationException("Товар не найден. Возможно, он уже удалён.");
        }

        Validate(product, product.Id);

        var updated = _productRepository.UpdateProduct(ProductMapper.ToDto(product));
        var now = DateTime.Now;

        // Цена и остаток хранятся как история: новая запись добавляется, только если значение изменилось.
        var newPrice = (product.Prices ?? Enumerable.Empty<ProductPrice>()).LastOrDefault();
        var oldPrice = existing.Prices.OrderByDescending(p => p.Date).ThenByDescending(p => p.Id).FirstOrDefault();
        if (newPrice != null && (oldPrice == null || oldPrice.Price != newPrice.Price))
        {
            _productRepository.AddProductPrice(new ProductPriceDto { ProductId = product.Id, Price = newPrice.Price, Date = now });
        }

        var newCount = (product.Counts ?? Enumerable.Empty<ProductCount>()).LastOrDefault();
        var oldCount = existing.Counts.OrderByDescending(c => c.Date).ThenByDescending(c => c.Id).FirstOrDefault();
        if (newCount != null && (oldCount == null || oldCount.Count != newCount.Count))
        {
            _productRepository.AddProductCount(new ProductCountDto
            {
                ProductId = product.Id,
                Count = newCount.Count,
                Date = now,
                ChangeReason = string.IsNullOrWhiteSpace(newCount.ChangeReason)
                    ? "Корректировка администратором"
                    : newCount.ChangeReason,
            });
        }

        return updated;
    }

    public ProductDeleteResult DeleteProduct(int productId)
    {
        _session.EnsureAdmin();

        if (_productRepository.GetProductById(productId) == null)
        {
            return ProductDeleteResult.NotFound;
        }

        // Товар из истории заказов физически не удаляем — только скрываем.
        if (_productRepository.IsProductInOrders(productId))
        {
            _productRepository.SoftDeleteProduct(productId);
            return ProductDeleteResult.Deactivated;
        }

        _productRepository.DeleteProduct(productId);
        return ProductDeleteResult.Deleted;
    }

    public bool SetProductActive(int productId, bool isActive)
    {
        _session.EnsureAdmin();
        return _productRepository.SetProductActive(productId, isActive);
    }

    public bool AddProductPrice(int productId, decimal price)
    {
        _session.EnsureAdmin();

        if (price <= 0)
        {
            throw new ServiceValidationException("Цена должна быть больше нуля.");
        }

        if (_productRepository.GetProductById(productId) == null)
        {
            return false;
        }

        return _productRepository.AddProductPrice(new ProductPriceDto
        {
            ProductId = productId,
            Price = price,
            Date = DateTime.Now,
        });
    }

    public bool AddProductCount(int productId, int count, string reason)
    {
        _session.EnsureAdmin();

        if (count < 0)
        {
            throw new ServiceValidationException("Остаток не может быть отрицательным.");
        }

        if (_productRepository.GetProductById(productId) == null)
        {
            return false;
        }

        return _productRepository.AddProductCount(new ProductCountDto
        {
            ProductId = productId,
            Count = count,
            ChangeReason = reason,
            Date = DateTime.Now,
        });
    }

    private void Validate(Product product, int productId)
    {
        var errors = new List<string>();

        var name = product.Name?.Trim() ?? string.Empty;
        if (name.Length < 2 || name.Length > 200)
        {
            errors.Add("Название товара должно содержать от 2 до 200 символов.");
        }

        var sku = product.Sku?.Trim() ?? string.Empty;
        if (!SkuRegex.IsMatch(sku))
        {
            errors.Add("Артикул: 3–64 символа, только латиница, цифры и знаки - _ .");
        }
        else if (_productRepository.SkuExists(sku, productId))
        {
            errors.Add("Товар с таким артикулом уже существует.");
        }

        if (product.Category == null || product.Category.Id <= 0)
        {
            errors.Add("Выберите категорию.");
        }

        if ((product.Description?.Length ?? 0) > 4000)
        {
            errors.Add("Описание не должно превышать 4000 символов.");
        }

        var price = (product.Prices ?? Enumerable.Empty<ProductPrice>()).LastOrDefault();
        if (price != null && price.Price <= 0)
        {
            errors.Add("Цена должна быть больше нуля.");
        }

        var count = (product.Counts ?? Enumerable.Empty<ProductCount>()).LastOrDefault();
        if (count != null && count.Count < 0)
        {
            errors.Add("Остаток не может быть отрицательным.");
        }

        if (errors.Count > 0)
        {
            throw new ServiceValidationException(errors);
        }

        product.Name = name;
        product.Sku = sku;
        product.Description = product.Description?.Trim() ?? string.Empty;
    }
}
