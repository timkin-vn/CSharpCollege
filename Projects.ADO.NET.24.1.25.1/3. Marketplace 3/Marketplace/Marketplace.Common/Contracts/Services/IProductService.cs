using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;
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

        Product GetProductById(int productId);

        int CreateProduct(Product product);

        bool UpdateProduct(Product product);

        bool DeleteProduct(int productId);

        bool AddProductPrice(int productId, decimal price);

        bool AddProductCount(int productId, int count, string reason);

        bool UpdateProductCount(int productId, int countDiff, string reason);
    }
}
