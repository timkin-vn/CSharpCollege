using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.EF.DataContext;
using Marketplace.DataAccess.EF.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAccess.EF.Repositories
{
    public class ProductRepositoryEF : IProductRepository
    {
        public bool AddProductCount(ProductCountDto productCountDto)
        {
            using var context = new MarketplaceContext();
            context.ProductCounts.Add(new ProductCount
            {
                ProductId = productCountDto.ProductId,
                Count = productCountDto.Count,
                Date = productCountDto.Date.ToUniversalTime(),
                ChangeReason = productCountDto.ChangeReason ?? "Изменение остатка"
            });
            return context.SaveChanges() > 0;
        }

        public bool AddProductPrice(ProductPriceDto productPriceDto)
        {
            using var context = new MarketplaceContext();
            context.ProductPrices.Add(new ProductPrice
            {
                ProductId = productPriceDto.ProductId,
                Price = productPriceDto.Price,
                Date = DateOnly.FromDateTime(productPriceDto.Date)
            });
            return context.SaveChanges() > 0;
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            using var context = new MarketplaceContext();
            var entity = new ProductCategory { Name = category.CategoryName };
            context.Categories.Add(entity);
            context.SaveChanges();
            category.Id = entity.Id;
            return category;
        }

        public int CreateProduct(ProductDto productDto)
        {
            using var context = new MarketplaceContext();
            var newProduct = FromDto(productDto);
            context.Products.Add(newProduct);
            context.SaveChanges();
            return newProduct.Id;
        }

        public bool DeleteProduct(int productId)
        {
            using var context = new MarketplaceContext();
            var product = context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return false;

            var prices = context.ProductPrices.Where(pp => pp.ProductId == productId);
            context.ProductPrices.RemoveRange(prices);

            var counts = context.ProductCounts.Where(pc => pc.ProductId == productId);
            context.ProductCounts.RemoveRange(counts);

            context.Products.Remove(product);
            context.SaveChanges();
            return true;
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            using var context = new MarketplaceContext();
            return context.Categories.OrderBy(pc => pc.Name).Select(ToDto).ToList();
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            using var context = new MarketplaceContext();
            var list = (from p in context.Products
                        join c in context.Categories on p.CategoryId equals c.Id
                        select new { Product = p, Category = c }).ToList();

            var result = new List<ProductDto>();
            foreach (var item in list)
            {
                var dto = ToDto(item.Product, item.Category);
                dto.Counts = context.ProductCounts.Where(pc => pc.ProductId == item.Product.Id).OrderBy(pc => pc.Id).Select(ToDto).ToList();
                dto.Prices = context.ProductPrices.Where(pp => pp.ProductId == item.Product.Id).OrderBy(pp => pp.Id).Select(ToDto).ToList();
                result.Add(dto);
            }
            return result;
        }

        public ProductDto GetProductById(int productId)
        {
            using var context = new MarketplaceContext();
            var pc = (from p in context.Products
                      join c in context.Categories on p.CategoryId equals c.Id
                      where p.Id == productId
                      select new { Product = p, Category = c }).FirstOrDefault();

            if (pc == null) return null;

            var result = ToDto(pc.Product, pc.Category);
            result.Counts = context.ProductCounts.Where(x => x.ProductId == productId).OrderBy(x => x.Id).Select(ToDto).ToList();
            result.Prices = context.ProductPrices.Where(x => x.ProductId == productId).OrderBy(x => x.Id).Select(ToDto).ToList();
            return result;
        }

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId)
        {
            using var context = new MarketplaceContext();
            var list = (from p in context.Products
                        join c in context.Categories on p.CategoryId equals c.Id
                        where p.CategoryId == categoryId
                        select new { Product = p, Category = c }).ToList();

            var result = new List<ProductDto>();
            foreach (var item in list)
            {
                var dto = ToDto(item.Product, item.Category);
                dto.Counts = context.ProductCounts.Where(pc => pc.ProductId == item.Product.Id).OrderBy(pc => pc.Id).Select(ToDto).ToList();
                dto.Prices = context.ProductPrices.Where(pp => pp.ProductId == item.Product.Id).OrderBy(pp => pp.Id).Select(ToDto).ToList();
                result.Add(dto);
            }
            return result;
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            using var context = new MarketplaceContext();
            var entity = context.Categories.FirstOrDefault(c => c.Id == category.Id);
            if (entity == null) return null;

            entity.Name = category.CategoryName;
            context.SaveChanges();
            return category;
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            using var context = new MarketplaceContext();
            var entity = context.Products.FirstOrDefault(p => p.Id == productDto.Id);
            if (entity == null) return false;

            entity.Name = productDto.Name;
            entity.Description = productDto.Description;
            entity.CategoryId = productDto.Category.Id;
            context.SaveChanges();
            return true;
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
            if (category == null) return null;
            return new ProductCategoryDto { Id = category.Id, CategoryName = category.Name };
        }

        private ProductDto ToDto(Product product, ProductCategory category)
        {
            if (product == null) return null;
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
