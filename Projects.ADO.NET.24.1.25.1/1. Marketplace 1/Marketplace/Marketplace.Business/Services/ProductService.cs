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
            if (_productRepository.GetProductById(productId) == null)
            {
                return false;
            }

            _productRepository.AddProductCount(new ProductCountDto
            {
                ProductId = productId,
                Count = count,
                ChangeReason = reason,
                Date = DateTime.Now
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
                Date = DateTime.Now
            });

            return true;
        }

        public ProductCategory CreateCategory(ProductCategory category)
        {
            var dto = new ProductCategoryDto
            {
                Id = category.Id,
                CategoryName = category.CategoryName
            };
            var created = _productRepository.CreateCategory(dto);
            return GetAllCategories().FirstOrDefault(c => c.Id == created.Id);
        }

        public int CreateProduct(Product product)
        {
            var productId = _productRepository.CreateProduct(ToDto(product));
            var createdDate = DateTime.Now;

            foreach (var pp in product.Prices)
            {
                _productRepository.AddProductPrice(new ProductPriceDto
                {
                    ProductId = productId,
                    Price = pp.Price,
                    Date = createdDate,
                });
            }

            foreach (var pc in product.Counts)
            {
                _productRepository.AddProductCount(new ProductCountDto
                {
                    ProductId = productId,
                    Count = pc.Count,
                    ChangeReason = pc.ChangeReason,
                    Date = createdDate,
                });
            }

            return productId;
        }

        public bool DeleteProduct(int productId)
        {
            var product = _productRepository.GetProductById(productId);
            if (product == null) return false;
            _productRepository.DeleteProduct(productId);
            return true;
        }

        public IEnumerable<ProductCategory> GetAllCategories()
        {
            return _productRepository.GetAllCategories().Select(FromDto).ToList();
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
            return _productRepository.GetProductsByCategory(categoryId).Select(FromDto);
        }

        public ProductCategory UpdateCategory(ProductCategory category)
        {
            var existing = _productRepository.GetAllCategories()
                .FirstOrDefault(c => c.Id == category.Id);
            if(existing == null)
            {
                return null;
            }
            var dto = new ProductCategoryDto
            {
                Id = category.Id,
                CategoryName = category.CategoryName,
            };
            _productRepository.UpdateCategory(dto);
            return FromDto(_productRepository.GetAllCategories().First(c => c.Id == category.Id));
        }

        public bool UpdateProduct(Product product)
        {
            var existing = _productRepository.GetProductById(product.Id);
            if( existing == null) { return false; }
            _productRepository.UpdateProduct(ToDto(product));
            return true;
        }

        public bool UpdateProductCount(int productId, int countDiff, string reason)
        {
            var product = _productRepository.GetProductById(productId);
            if (product == null)
            {
                return false;
            }

            var currentProductCount = product.Counts.LastOrDefault()?.Count ?? 0;
            _productRepository.AddProductCount(new ProductCountDto
            {
                ProductId = productId,
                Count = currentProductCount + countDiff,
                ChangeReason = reason,
                Date = DateTime.Now
            });

            return true;
        }

        private ProductCategory FromDto(ProductCategoryDto productCategoryDto)
        {
            return new ProductCategory
            {
                Id = productCategoryDto.Id,
                CategoryName = productCategoryDto.CategoryName,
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
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Category = new ProductCategoryDto
                {
                    Id = product.Category.Id,
                    CategoryName = product.Category.CategoryName,
                }
            };
        }
    }
}
