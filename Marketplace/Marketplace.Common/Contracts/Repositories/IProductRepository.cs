using Marketplace.Common.Dtos;
using System.Collections.Generic;

namespace Marketplace.Common.Contracts.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<ProductCategoryDto> GetAllCategories();

        /// <summary>Дерево категорий: корневые категории с вложенными подкатегориями.</summary>
        IEnumerable<ProductCategoryDto> GetCategoryTree();

        /// <summary>Подкатегории указанной родительской категории.</summary>
        IEnumerable<ProductCategoryDto> GetSubcategories(int parentCategoryId);

        ProductCategoryDto UpdateCategory(ProductCategoryDto category);

        ProductCategoryDto CreateCategory(ProductCategoryDto category);

        IEnumerable<ProductDto> GetAllProducts();

        IEnumerable<ProductDto> GetProductsByCategory(int categoryId);

        /// <summary>Товары категории со всеми подкатегориями (для 2-уровневой иерархии).</summary>
        IEnumerable<ProductDto> GetProductsByCategoryTree(int categoryId);

        /// <summary>Поиск товаров по названию, бренду, SKU или описанию.</summary>
        IEnumerable<ProductDto> SearchProducts(string query);

        ProductDto GetProductById(int productId);

        int CreateProduct(ProductDto productDto);

        bool UpdateProduct(ProductDto productDto);

        bool DeleteProduct(int productId);

        bool AddProductPrice(ProductPriceDto productPriceDto);

        bool AddProductCount(ProductCountDto productCountDto);
    }
}
