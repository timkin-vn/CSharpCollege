using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;

namespace Marketplace.Common.Contracts.Repositories;

public interface IProductRepository
{
    /// <summary>Оставлено для обратной совместимости с существующими тестами. Для админки есть ICategoryRepository.</summary>
    IEnumerable<ProductCategoryDto> GetAllCategories();

    IEnumerable<ProductDto> GetAllProducts();

    /// <summary>Список товаров с поиском, фильтрами и сортировкой. В каждом товаре по одной (последней) цене и остатку.</summary>
    IEnumerable<ProductDto> GetProducts(ProductFilter filter);

    IEnumerable<ProductDto> GetProductsByCategory(int categoryId);

    /// <summary>Товар с полной историей цен и остатков. Возвращает и «удалённые» товары (нужно для истории заказов).</summary>
    ProductDto? GetProductById(int productId);

    int CreateProduct(ProductDto productDto);

    bool UpdateProduct(ProductDto productDto);

    /// <summary>Физическое удаление товара вместе с ценами, остатками, изображениями и характеристиками.</summary>
    bool DeleteProduct(int productId);

    /// <summary>Скрыть и деактивировать товар (IsDeleted = true), не удаляя строку из БД.</summary>
    bool SoftDeleteProduct(int productId);

    bool SetProductActive(int productId, bool isActive);

    bool IsProductInOrders(int productId);

    bool SkuExists(string sku, int excludeProductId);

    bool AddProductPrice(ProductPriceDto productPriceDto);

    bool AddProductCount(ProductCountDto productCountDto);
}
