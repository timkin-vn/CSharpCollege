using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public bool AddProductCount(int productId, int count, string reason)
        {
            if (count < 0 || string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Укажите остаток и причину.");
            return _productRepository.AddProductCount(new() { ProductId=productId, Count=count, ChangeReason=reason, Date=DateTime.UtcNow });
        }

        public bool AddProductPrice(int productId, decimal price)
        {
            CheckPrice(price);
            return _productRepository.AddProductPrice(new() { ProductId=productId, Price=price, Date=DateTime.UtcNow });
        }

        private static void CheckPrice(decimal price)
        {
            if (price <= 0 || decimal.Round(price,2) != price) throw new ArgumentException("Проверьте цену в рублях и копейках.");
        }

        public ProductCategory CreateCategory(ProductCategory category) =>
            FromDto(_productRepository.CreateCategory(new() { Name=category.Name }));

        public ProductCategory UpdateCategory(ProductCategory category) =>
            FromDto(_productRepository.UpdateCategory(new() { Id=category.Id, Name=category.Name }));

        public int CreateProduct(Product product) => _productRepository.CreateProduct(ToDto(product));

        public bool UpdateProduct(Product product) => _productRepository.UpdateProduct(ToDto(product));

        public bool DeleteProduct(int productId) => _productRepository.DeleteProduct(productId);

        public IEnumerable<ProductCategory> GetAllCategories() => _productRepository.GetAllCategories().Select(FromDto).ToList();

        public IEnumerable<Product> GetAllProducts() => _productRepository.GetAllProducts().Select(FromDto).ToList();

        public Product? GetProductById(int productId) =>
            _productRepository.GetProductById(productId) is { } dto ? FromDto(dto) : null;

        public IEnumerable<Product> GetProductsByCategory(int categoryId) =>
            _productRepository.GetProductsByCategory(categoryId).Select(FromDto).ToList();

        private ProductCategory FromDto(ProductCategoryDto productCategoryDto)
        {
            return new ProductCategory
            {
                Id = productCategoryDto.Id,
                Name = productCategoryDto.Name,
            };
        }

        private Product FromDto(ProductDto productDto)
        {
            return new Product
            {
                Id = productDto.Id,
                Name = productDto.Name,
                Description = productDto.Description,
                Category = FromDto(productDto.Category),
                Prices = productDto.Prices.Select(pp => new ProductPrice
                {
                    Id = pp.Id,
                    ProductId = pp.ProductId,
                    Price = pp.Price,
                    Date = pp.Date,
                }).ToList(),
                Counts = productDto.Counts.Select(pc => new ProductCount
                {
                    Id = pc.Id,
                    ProductId = pc.ProductId,
                    Count = pc.Count,
                    Date = pc.Date,
                    ChangeReason = pc.ChangeReason,
                }).ToList(),
            };
        }

        private ProductDto ToDto(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name) || product.Category.Id <= 0)
                throw new ArgumentException("Укажите название и категорию.");
            foreach (var price in product.Prices) CheckPrice(price.Price);
            if (product.Counts.Any(c => c.Count < 0)) throw new ArgumentException("Отрицательный остаток.");
            return new ProductDto
            {
                Id = product.Id,
                ExpectedStockId = product.ExpectedStockId,
                Prices = product.Prices.Select(p=>new ProductPriceDto { Price=p.Price }).ToList(),
                Counts = product.Counts.Select(c=>new ProductCountDto { Count=c.Count, ChangeReason=c.ChangeReason }).ToList(),
                Name = product.Name,
                Description = product.Description,
                Category = new ProductCategoryDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                }
            };
        }
    }
}
