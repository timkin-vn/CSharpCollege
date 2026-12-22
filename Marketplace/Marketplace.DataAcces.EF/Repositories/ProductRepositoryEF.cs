using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.DataContext;
using Marketplace.DataAcces.EF.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAcces.EF.Repositories
{
    public class ProductRepositoryEF : IProductRepository
    {
        public bool AddProductCount(ProductCountDto productCountDto)
        {
            using (var context = new MarketplaceContext())
            {
                context.ProductCounts.Add(new ProductCount
                {
                    ProductId = productCountDto.ProductId,
                    Count = productCountDto.Count,
                    Date = productCountDto.Date,
                    ChangeReason = productCountDto.ChangeReason,
                });
                context.SaveChanges();
                return true;
            }
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            using (var context = new MarketplaceContext())
            {
                context.ProductPrices.Add(new ProductPrice
                {
                    ProductId = productPriceDto.ProductId,
                    Price = productPriceDto.Price,
                    Date = productPriceDto.Date,
                });
                context.SaveChanges();
                return true;
            }
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            using (var context = new MarketplaceContext())
            {
                var entity = new ProductCategory
                {
                    Name = category.Name,
                    ParentId = category.ParentId,
                };

                context.Categories.Add(entity);
                context.SaveChanges();

                return ToDto(entity);
            }
        }

        public int CreateProduct(ProductDto productDto)
        {
            using (var context = new MarketplaceContext())
            {
                var newProduct = new Product
                {
                    Name = productDto.Name,
                    Description = productDto.Description,
                    Sku = productDto.Sku,
                    Brand = productDto.Brand,
                    ImageUrl = productDto.ImageUrl,
                    CategoryId = productDto.Category.Id,
                };

                context.Products.Add(newProduct);
                context.SaveChanges();

                return newProduct.Id;
            }
        }

        public bool DeleteProduct(int productId)
        {
            using (var context = new MarketplaceContext())
            {
                var product = context.Products.Find(productId);
                if (product == null)
                {
                    return false;
                }

                context.Products.Remove(product);
                context.SaveChanges();
                return true;
            }
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            using (var context = new MarketplaceContext())
            {
                return context.Categories
                    .OrderBy(c => c.ParentId == null ? 0 : 1)
                    .ThenBy(c => c.Name)
                    .Select(c => new ProductCategoryDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        ParentId = c.ParentId,
                    })
                    .ToList();
            }
        }

        public IEnumerable<ProductCategoryDto> GetCategoryTree()
        {
            var all = GetAllCategories().ToList();

            var roots = all.Where(c => c.ParentId == null).ToList();
            foreach (var root in roots)
            {
                root.Children = all.Where(c => c.ParentId == root.Id).ToList();
            }

            return roots;
        }

        public IEnumerable<ProductCategoryDto> GetSubcategories(int parentCategoryId)
        {
            using (var context = new MarketplaceContext())
            {
                return context.Categories
                    .Where(c => c.ParentId == parentCategoryId)
                    .OrderBy(c => c.Name)
                    .Select(c => new ProductCategoryDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        ParentId = c.ParentId,
                    })
                    .ToList();
            }
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            using (var context = new MarketplaceContext())
            {
                var products = context.Products
                    .Include(p => p.Category)
                    .OrderBy(p => p.Name)
                    .ToList();

                return products.Select(p => ToDto(p, p.Category)).ToList();
            }
        }

        public ProductDto GetProductById(int productId)
        {
            using (var context = new MarketplaceContext())
            {
                var query = from p in context.Products
                            join c in context.Categories on p.CategoryId equals c.Id
                            where p.Id == productId
                            select new { Product = p, Category = c, };

                var pc = query.FirstOrDefault();
                if (pc == null)
                {
                    return null;
                }

                var result = ToDto(pc.Product, pc.Category);
                result.Counts = context.ProductCounts
                    .Where(pc2 => pc2.ProductId == productId)
                    .Select(ToDto)
                    .ToList();
                result.Prices = context.ProductPrices
                    .Where(pp => pp.ProductId == productId)
                    .Select(ToDto)
                    .ToList();

                return result;
            }
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            using (var context = new MarketplaceContext())
            {
                var products = context.Products
                    .Include(p => p.Category)
                    .Where(p => p.CategoryId == categoryId)
                    .OrderBy(p => p.Name)
                    .ToList();

                return products.Select(p => ToDto(p, p.Category)).ToList();
            }
        }

        public IEnumerable<ProductDto> GetProductsByCategoryTree(int categoryId)
        {
            using (var context = new MarketplaceContext())
            {
                var products = context.Products
                    .Include(p => p.Category)
                    .Where(p => p.CategoryId == categoryId || p.Category.ParentId == categoryId)
                    .OrderBy(p => p.Name)
                    .ToList();

                return products.Select(p => ToDto(p, p.Category)).ToList();
            }
        }

        public IEnumerable<ProductDto> SearchProducts(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Enumerable.Empty<ProductDto>();
            }

            var term = query.Trim().ToLower();

            using (var context = new MarketplaceContext())
            {
                var products = context.Products
                    .Include(p => p.Category)
                    .Where(p =>
                        p.Name.ToLower().Contains(term) ||
                        (p.Sku != null && p.Sku.ToLower().Contains(term)) ||
                        (p.Brand != null && p.Brand.ToLower().Contains(term)) ||
                        (p.Description != null && p.Description.ToLower().Contains(term)))
                    .OrderBy(p => p.Name)
                    .ToList();

                return products.Select(p => ToDto(p, p.Category)).ToList();
            }
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            using (var context = new MarketplaceContext())
            {
                var entity = context.Categories.Find(category.Id);
                if (entity == null)
                {
                    return null;
                }

                entity.Name = category.Name;
                entity.ParentId = category.ParentId;
                context.SaveChanges();

                return ToDto(entity);
            }
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            using (var context = new MarketplaceContext())
            {
                var entity = context.Products.Find(productDto.Id);
                if (entity == null)
                {
                    return false;
                }

                entity.Name = productDto.Name;
                entity.Description = productDto.Description;
                entity.Sku = productDto.Sku;
                entity.Brand = productDto.Brand;
                entity.ImageUrl = productDto.ImageUrl;
                entity.CategoryId = productDto.Category.Id;
                context.SaveChanges();

                return true;
            }
        }

        private static ProductCategoryDto ToDto(ProductCategory category)
        {
            return new ProductCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                ParentId = category.ParentId,
            };
        }

        private static ProductDto ToDto(Product product, ProductCategory category)
        {
            if (product == null)
            {
                return null;
            }

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Sku = product.Sku,
                Brand = product.Brand,
                ImageUrl = product.ImageUrl,
                Category = ToDto(category),
                Counts = new List<ProductCountDto>(),
                Prices = new List<ProductPriceDto>(),
            };
        }

        private static ProductCountDto ToDto(ProductCount productCount)
        {
            return new ProductCountDto
            {
                Id = productCount.Id,
                ProductId = productCount.ProductId,
                Count = productCount.Count,
                Date = productCount.Date,
                ChangeReason = productCount.ChangeReason,
            };
        }

        private static ProductPriceDto ToDto(ProductPrice productPrice)
        {
            return new ProductPriceDto
            {
                Id = productPrice.Id,
                ProductId = productPrice.ProductId,
                Price = productPrice.Price,
                Date = productPrice.Date,
            };
        }
    }
}