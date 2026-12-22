using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;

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
            if (_productRepository.GetProductById(productId) == null)
            {
                return false;
            }

            _productRepository.AddProductCount(new ProductCountDto
            {
                ProductId = productId,
                Count = count,
                ChangeReason = reason,
                Date = DateTime.Now,
            });

            return true;
        }

        public bool AddProductPrice(int productId, decimal price)
        {
            if (_productRepository.GetProductById(productId) == null)
            {
                return false;
            }

            _productRepository.AddProductPrice(new ProductPriceDto
            {
                ProductId = productId,
                Price = price,
                Date = DateTime.Now,
            });

            return true;
        }

        public ProductCategory CreateCategory(ProductCategory category)
        {
            var dto = _productRepository.CreateCategory(ToCategoryDto(category));
            return FromDto(dto);
        }

        public int CreateProduct(Product product)
        {
            var productId = _productRepository.CreateProduct(ToDto(product));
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
                    Date = pc.Date,
                    ChangeReason = pc.ChangeReason,
                });
            }

            return productId;
        }

        public bool DeleteProduct(int productId)
        {
            return _productRepository.DeleteProduct(productId);
        }

        public IEnumerable<ProductCategory> GetAllCategories()
        {
            return _productRepository.GetAllCategories().Select(FromDto).ToList();
        }

        public IEnumerable<ProductCategory> GetCategoryTree()
        {
            return _productRepository.GetCategoryTree()
                .Select(FromDto)
                .ToList();
        }

        public IEnumerable<ProductCategory> GetSubcategories(int parentCategoryId)
        {
            return _productRepository.GetSubcategories(parentCategoryId)
                .Select(FromDto)
                .ToList();
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _productRepository.GetAllProducts().Select(FromDto).ToList();
        }

        public Product GetProductById(int productId)
        {
            return FromDto(_productRepository.GetProductById(productId));
        }

        public IEnumerable<Product> GetProductsByCategory(int categoryId)
        {
            return _productRepository.GetProductsByCategory(categoryId).Select(FromDto).ToList();
        }

        public IEnumerable<Product> GetProductsByCategoryTree(int categoryId)
        {
            return _productRepository.GetProductsByCategoryTree(categoryId)
                .Select(FromDto)
                .ToList();
        }

        public IEnumerable<Product> SearchProducts(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Enumerable.Empty<Product>();
            }

            return _productRepository.SearchProducts(query.Trim())
                .Select(FromDto)
                .ToList();
        }

        public ProductCategory UpdateCategory(ProductCategory category)
        {
            var dto = _productRepository.UpdateCategory(ToCategoryDto(category));
            return FromDto(dto);
        }

        public bool UpdateProduct(Product product)
        {
            return _productRepository.UpdateProduct(ToDto(product));
        }

        private ProductCategory FromDto(ProductCategoryDto dto)
        {
            if (dto == null)
            {
                return null;
            }

            return new ProductCategory
            {
                Id = dto.Id,
                Name = dto.Name,
                ParentId = dto.ParentId,
                Children = dto.Children?.Select(FromDto).ToList()
                    ?? Enumerable.Empty<ProductCategory>(),
            };
        }

        private Product FromDto(ProductDto productDto)
        {
            if (productDto == null)
            {
                return null;
            }

            return new Product
            {
                Id = productDto.Id,
                Name = productDto.Name,
                Description = productDto.Description,
                Sku = productDto.Sku,
                Brand = productDto.Brand,
                ImageUrl = productDto.ImageUrl,
                Category = FromDto(productDto.Category),
                Prices = (productDto.Prices ?? Enumerable.Empty<ProductPriceDto>())
                    .Select(pp => new ProductPrice
                    {
                        Id = pp.Id,
                        ProductId = pp.ProductId,
                        Price = pp.Price,
                        Date = pp.Date,
                    }).ToList(),
                Counts = (productDto.Counts ?? Enumerable.Empty<ProductCountDto>())
                    .Select(pc => new ProductCount
                    {
                        Id = pc.Id,
                        ProductId = pc.ProductId,
                        Count = pc.Count,
                        Date = pc.Date,
                        ChangeReason = pc.ChangeReason,
                    }).ToList(),
            };
        }

        private ProductCategoryDto ToCategoryDto(ProductCategory category)
        {
            return new ProductCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                ParentId = category.ParentId,
            };
        }

        private ProductDto ToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Sku = product.Sku,
                Brand = product.Brand,
                ImageUrl = product.ImageUrl,
                Category = product.Category == null
                    ? null
                    : new ProductCategoryDto
                    {
                        Id = product.Category.Id,
                        Name = product.Category.Name,
                        ParentId = product.Category.ParentId,
                    },
            };
        }
    }
}