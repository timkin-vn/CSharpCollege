using Marketplace.Common.BusinessModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Contracts.Services
{
    public interface IProductService
    {
        IEnumerable<ProductCategory> GetAllCategories();

        ProductCategory UpdateCategory(ProductCategory category);

        ProductCategory CreateCategory(ProductCategory category);

        IEnumerable<Product> GetAllProducts();

        IEnumerable<Product> GetProductsByCategory(int categoryId);

        Product? GetProductById(int productId);

        int CreateProduct(Product productDto);

        bool UpdateProduct(Product productDto);

        bool DeleteProduct(int productId);

        bool AddProductPrice(int productId, decimal price);

        bool AddProductCount(int productId, int count, string reason);
    }
}
