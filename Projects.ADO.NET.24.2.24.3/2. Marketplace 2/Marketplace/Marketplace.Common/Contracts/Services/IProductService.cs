using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;

namespace Marketplace.Common.Contracts.Services;

public interface IProductService
{
    IEnumerable<ProductCategory> GetAllCategories();

    IEnumerable<Product> GetAllProducts();

    IEnumerable<Product> GetProducts(ProductFilter filter);

    IEnumerable<Product> GetProductsByCategory(int categoryId);

    Product? GetProductById(int productId);

    int CreateProduct(Product product);

    bool UpdateProduct(Product product);

    /// <summary>Если товар есть в заказах, он только деактивируется и скрывается (история заказов защищена).</summary>
    ProductDeleteResult DeleteProduct(int productId);

    bool SetProductActive(int productId, bool isActive);

    bool AddProductPrice(int productId, decimal price);

    bool AddProductCount(int productId, int count, string reason);
}
