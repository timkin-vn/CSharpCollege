using Marketplace.Common.BusinessModels;
using System.Collections.Generic;

namespace Marketplace.Common.Contracts.Services
{
    public interface IProductService
    {
        IEnumerable<ProductCategory> GetAllCategories();

        /// <summary>Дерево категорий для отображения в каталоге.</summary>
        IEnumerable<ProductCategory> GetCategoryTree();

        IEnumerable<ProductCategory> GetSubcategories(int parentCategoryId);

        ProductCategory UpdateCategory(ProductCategory category);

        ProductCategory CreateCategory(ProductCategory category);

        IEnumerable<Product> GetAllProducts();

        IEnumerable<Product> GetProductsByCategory(int categoryId);

        IEnumerable<Product> GetProductsByCategoryTree(int categoryId);

        IEnumerable<Product> SearchProducts(string query);

        Product GetProductById(int productId);

        int CreateProduct(Product product);

        bool UpdateProduct(Product product);

        bool DeleteProduct(int productId);

        bool AddProductPrice(int productId, decimal price);

        bool AddProductCount(int productId, int count, string reason);
    }
}
