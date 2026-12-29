using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.EF.DataContext;
using Marketplace.DataAccess.EF.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.EF.Repositories
{
    public class ProductRepositoryEF : IProductRepository
    {
        public bool AddProductCount(ProductCountDto productCountDto)
        {
            using var context = new MarketplaceContext();
            context.ProductCounts.Add(FromDto(productCountDto));
            return context.SaveChanges() > 0;
        }

        private ProductCount FromDto(ProductCountDto productCountDto) => new()
        {
            Id = productCountDto.Id,
            ProductId = productCountDto.ProductId,
            ChangeReason = productCountDto.ChangeReason,
            Date = productCountDto.Date,
            Count = productCountDto.Count,
        };

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            using var context = new MarketplaceContext();
            var entity = new ProductPrice
            {
                ProductId = productPriceDto.ProductId,
                Date = DateOnly.FromDateTime(productPriceDto.Date),
                Price = productPriceDto.Price,
            };
            context.ProductPrices.Add(entity);
            return context.SaveChanges() > 0;
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            using var context = new MarketplaceContext();
            var entity = new ProductCategory
            {
                CategoryName = category.CategoryName
            };
            context.Categories.Add(entity);
            context.SaveChanges();
            return ToDto(entity);
        }

        public int CreateProduct(ProductDto productDto)
        {
            using (var context = new MarketplaceContext())
            {
                var newProduct = FromDto(productDto);
                context.Products.Add(newProduct);
                context.SaveChanges();

                return newProduct.Id;
            }
        }

        public bool DeleteProduct(int productId)
        {
            using var context = new MarketplaceContext();
            var product = context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return false;
            context.Products.Remove(product);
            context.SaveChanges();
            return true;
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            using (var context = new MarketplaceContext())
            {
                return context.Categories.OrderBy(pc => pc.CategoryName).Select(ToDto).ToList();
            }
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            using var context = new MarketplaceContext();

            // 1. Товары + категории — один запрос
            var products = (from p in context.Products
                            join c in context.Categories on p.CategoryId equals c.Id
                            select new { Product = p, Category = c })
                           .AsEnumerable()                       // граница EF → клиентский код
                           .Select(pc => ToDto(pc.Product, pc.Category))
                           .ToList();

            if (products.Count == 0)
                return products;                                 // ToList() не даёт null

            // 2. Counts и Prices — по одному запросу на таблицу, только для этих товаров
            var productIds = products.Select(p => p.Id).ToList();

            var countsByProduct = context.ProductCounts
                .Where(pc => productIds.Contains(pc.ProductId))
                .AsEnumerable()
                .Select(ToDto)
                .GroupBy(pc => pc.ProductId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var pricesByProduct = context.ProductPrices
                .Where(pp => productIds.Contains(pp.ProductId))
                .AsEnumerable()
                .Select(ToDto)
                .GroupBy(pp => pp.ProductId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 3. Присваиваем — без единого лишнего запроса
            foreach (var item in products)
            {
                item.Counts = countsByProduct.TryGetValue(item.Id, out var c) ? c : new List<ProductCountDto>();
                item.Prices = pricesByProduct.TryGetValue(item.Id, out var p) ? p : new List<ProductPriceDto>();
            }

            return products;
        }

        public ProductDto GetProductById(int productId)
        {
            using (var context = new MarketplaceContext())
            {
                //var product = context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == productId);
                //return ToDto(product, product.Category);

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
                result.Counts = context.ProductCounts.Select(ToDto).ToList();
                result.Prices = context.ProductPrices.Select(ToDto).ToList();

                return result;
            }
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            using var context = new MarketplaceContext();
            var query = from p in context.Products
                        join c in context.Categories on p.CategoryId equals c.Id
                        where p.CategoryId == categoryId
                        select new
                        {
                            Product = p,
                            Category = c
                        };
            var result = query.Select(pc => ToDto(pc.Product, pc.Category)).ToList();
            if (result == null) return null;
            foreach (var item in result)
            {
                item.Counts = context.ProductCounts.Select(ToDto).ToList();
                item.Prices = context.ProductPrices.Select(ToDto).ToList();
            }
            return result;
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            using var context = new MarketplaceContext();
            var entity = context.Categories.Find(category.Id);
            if (entity == null) return null;
            entity.CategoryName = category.CategoryName;
            context.SaveChanges();
            return ToDto(entity);
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            using var context = new MarketplaceContext();
            var entity = context.Products.Find(productDto.Id);
            if(entity == null) return false;
            entity.Name = productDto.Name;
            entity.Description = productDto.Description;
            entity.CategoryId = productDto.Category?.Id ?? 0;
            return context.SaveChanges() > 0;
        }

        private Product FromDto(ProductDto productDto)
        {
            return new Product
            {
                Id = productDto.Id,
                Name = productDto.Name,
                Description = productDto.Description,
                CategoryId = productDto.Category.Id,
            };
        }

        private ProductCategoryDto ToDto(ProductCategory category)
        {
            if (category == null)
            {
                return null;
            }

            return new ProductCategoryDto
            {
                Id = category.Id,
                CategoryName = category.CategoryName,
            };
        }

        private ProductDto ToDto(Product product, ProductCategory category)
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
                Category = ToDto(category),
            };
        }

        private ProductCountDto ToDto(ProductCount productCount)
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

        private ProductPriceDto ToDto(ProductPrice productPrice)
        {
            return new ProductPriceDto
            {
                Id = productPrice.Id,
                ProductId = productPrice.ProductId,
                Price = productPrice.Price,
                Date = productPrice.Date.ToDateTime(new TimeOnly(), DateTimeKind.Local).Date,
            };
        }
    }
}
