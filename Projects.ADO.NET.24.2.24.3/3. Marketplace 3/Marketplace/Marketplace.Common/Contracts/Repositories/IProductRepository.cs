using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Contracts.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<ProductCategoryDto> GetAllCategories();

        ProductCategoryDto UpdateCategory(ProductCategoryDto category);

        ProductCategoryDto CreateCategory(ProductCategoryDto category);

        IEnumerable<ProductDto> GetAllProducts();

        IEnumerable<ProductDto> GetProductsByCategory(int categoryId);

        ProductDto? GetProductById(int productId);

        int CreateProduct(ProductDto productDto);

        bool UpdateProduct(ProductDto productDto);

        bool DeleteProduct(int productId);

        bool AddProductPrice(ProductPriceDto productPriceDto);

        bool AddProductCount(ProductCountDto productCountDto);
    }
}
