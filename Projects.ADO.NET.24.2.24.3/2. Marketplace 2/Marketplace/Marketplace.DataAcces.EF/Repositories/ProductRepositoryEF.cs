using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.DataContext;
using Marketplace.DataAcces.EF.Entities;
using Microsoft.EntityFrameworkCore;
using ProductCount = Marketplace.DataAcces.EF.Entities.ProductCount;
using ProductPrice = Marketplace.DataAcces.EF.Entities.ProductPrice;
using ProductImage = Marketplace.DataAcces.EF.Entities.ProductImage;
using ProductCharacteristic = Marketplace.DataAcces.EF.Entities.ProductCharacteristic;
using Client = Marketplace.DataAcces.EF.Entities.Client;
using Product = Marketplace.DataAcces.EF.Entities.Product;
using ProductCategory = Marketplace.DataAcces.EF.Entities.ProductCategory;
using Order = Marketplace.DataAcces.EF.Entities.Order;
using OrderProduct = Marketplace.DataAcces.EF.Entities.OrderProduct;
using OrderStatus = Marketplace.DataAcces.EF.Entities.OrderStatus;
using Marketplace.Common.BusinessModels.Enums;

namespace Marketplace.DataAcces.EF.Repositories
{
    public class ProductRepositoryEF : IProductRepository
    {
        public int CreateProduct(ProductDto productDto)
        {
            using var db = new MarketplaceContext();
            var product = new Product { CreatedAt = DateTime.UtcNow };
            Copy(productDto, product);
            db.Products.Add(product);
            db.SaveChanges();
            return product.Id;
        }

        public bool UpdateProduct(ProductDto productDto)
        {
            using var db = new MarketplaceContext();
            var product = db.Products.FirstOrDefault(p => p.Id == productDto.Id && !p.IsDeleted);
            if (product == null)
            {
                return false;
            }

            Copy(productDto, product);
            db.SaveChanges();
            return true;
        }

        public bool DeleteProduct(int productId)
        {
            using var db = new MarketplaceContext();
            var product = db.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null || db.OrderProducts.Any(op => op.ProductId == productId))
            {
                return false;
            }

            db.Products.Remove(product);
            db.SaveChanges();
            return true;
        }

        public bool SoftDeleteProduct(int productId) => Change(productId, p =>
        {
            p.IsDeleted = true;
            p.IsActive = false;
        });

        public bool SetProductActive(int productId, bool isActive) => Change(productId, p => p.IsActive = isActive);

        public bool IsProductInOrders(int productId)
        {
            using var db = new MarketplaceContext();
            return db.OrderProducts.Any(op => op.ProductId == productId);
        }

        public bool SkuExists(string sku, int excludeProductId)
        {
            using var db = new MarketplaceContext();
            var value = sku.ToLower();
            return db.Products.Any(p => p.Sku.ToLower() == value && p.Id != excludeProductId);
        }

        public IEnumerable<ProductDto> GetAllProducts() => GetProducts(new ProductFilter());

        public IEnumerable<ProductDto> GetProductsByCategory(int categoryId) =>
            GetProducts(new ProductFilter { CategoryId = categoryId });

        public IEnumerable<ProductDto> GetProducts(ProductFilter filter)
        {
            using var db = new MarketplaceContext();
            var query = db.Products.Include(p => p.Category).Where(p => !p.IsDeleted);
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var text = filter.Search.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(text) || p.Sku.ToLower().Contains(text)
                    || p.Description.ToLower().Contains(text));
            }

            if (filter.CategoryId != null)
            {
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            }

            if (filter.IsActive != null)
            {
                query = query.Where(p => p.IsActive == filter.IsActive.Value);
            }

            var result = Fill(db, query.ToList());
            if (filter.OnlyLowStock)
            {
                result = result.Where(p => Stock(p) <= filter.LowStockThreshold).ToList();
            }

            // Цена и остаток берутся из истории, поэтому сортировка выполняется в памяти.
            Func<ProductDto, IComparable> key = filter.SortBy switch
            {
                ProductSortField.Name => p => p.Name,
                ProductSortField.Sku => p => p.Sku,
                ProductSortField.Price => p => p.Prices.FirstOrDefault()?.Price ?? 0m,
                ProductSortField.Count => p => Stock(p),
                ProductSortField.CreatedAt => p => p.CreatedAt,
                _ => p => p.UpdatedAt,
            };
            return (filter.Descending ? result.OrderByDescending(key) : result.OrderBy(key)).ThenBy(p => p.Id).ToList();
        }

        public ProductDto? GetProductById(int productId)
        {
            using var db = new MarketplaceContext();
            var products = db.Products.Include(p => p.Category).Where(p => p.Id == productId).ToList();
            return Fill(db, products).FirstOrDefault();
        }

        public IEnumerable<ProductCategoryDto> GetAllCategories()
        {
            using var db = new MarketplaceContext();
            return db.Categories.OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToList()
                .Select(c => new ProductCategoryDto { Id = c.Id, Name = c.Name }).ToList();
        }

        public bool AddProductPrice(ProductPriceDto price)
        {
            using var db = new MarketplaceContext();
            db.ProductPrices.Add(new ProductPrice
            {
                ProductId = price.ProductId,
                Price = price.Price,
                Date = DateOnly.FromDateTime(price.Date),
            });
            return db.SaveChanges() == 1;
        }

        public bool AddProductCount(ProductCountDto count)
        {
            using var db = new MarketplaceContext();
            db.ProductCounts.Add(new ProductCount
            {
                ProductId = count.ProductId,
                Count = count.Count,
                Date = count.Date.ToUniversalTime(),
                ChangeReason = count.ChangeReason ?? string.Empty,
            });
            return db.SaveChanges() == 1;
        }

        private static int Stock(ProductDto p) => p.Counts.FirstOrDefault()?.Count ?? 0;

        private static bool Change(int productId, Action<Product> change)
        {
            using var db = new MarketplaceContext();
            var product = db.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                return false;
            }

            change(product);
            product.UpdatedAt = DateTime.UtcNow;
            db.SaveChanges();
            return true;
        }

        private static void Copy(ProductDto from, Product to)
        {
            to.Name = from.Name;
            to.Sku = from.Sku;
            to.Description = from.Description;
            to.CategoryId = from.Category.Id;
            to.IsActive = from.IsActive;
            to.UpdatedAt = DateTime.UtcNow;
        }

        // Истории цен и остатков: самая свежая запись идёт первой.
        private static List<ProductDto> Fill(MarketplaceContext db, List<Product> products)
        {
            var ids = products.Select(p => p.Id).ToList();
            var prices = db.ProductPrices.Where(x => ids.Contains(x.ProductId))
                .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id).ToList();
            var counts = db.ProductCounts.Where(x => ids.Contains(x.ProductId))
                .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id).ToList();

            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                Description = p.Description,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt.ToLocalTime(),
                UpdatedAt = p.UpdatedAt.ToLocalTime(),
                Category = new ProductCategoryDto { Id = p.Category.Id, Name = p.Category.Name },
                Prices = prices.Where(x => x.ProductId == p.Id).Select(x => new ProductPriceDto
                {
                    Id = x.Id, ProductId = x.ProductId, Price = x.Price,
                    Date = x.Date.ToDateTime(new TimeOnly(), DateTimeKind.Local),
                }).ToList(),
                Counts = counts.Where(x => x.ProductId == p.Id).Select(x => new ProductCountDto
                {
                    Id = x.Id, ProductId = x.ProductId, Count = x.Count,
                    Date = x.Date.ToLocalTime(), ChangeReason = x.ChangeReason,
                }).ToList(),
            }).ToList();
        }
    }
}
