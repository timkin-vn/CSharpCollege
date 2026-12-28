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
            using var context = new CranberriesContext();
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
            throw new NotImplementedException();
        }

        public ProductCategoryDto CreateCategory(ProductCategoryDto category)
        {
            throw new NotImplementedException();
        }

        public int CreateProduct(ProductDto productDto)
        {
            using (var context = new CranberriesContext())
            {
                var newProduct = FromDto(productDto);
                context.Products.Add(newProduct);
                context.SaveChanges();

                return newProduct.Id;
            }
        }

        public bool DeleteProduct(int productId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            using (var context = new CranberriesContext())
            {
                return context.Categories.OrderBy(pc => pc.CategoryName).Select(ToDto).ToList();
            }
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            throw new NotImplementedException();
        }

        public ProductDto GetProductById(int productId)
        {
            using (var context = new CranberriesContext())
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
            throw new NotImplementedException();
        }

        public ProductCategoryDto UpdateCategory(ProductCategoryDto category)
        {
            throw new NotImplementedException();
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            throw new NotImplementedException();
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
