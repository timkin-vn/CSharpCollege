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

namespace Marketplace.DataAcces.EF.Repositories
{
    public class CategoryRepositoryEF : ICategoryRepository
    {
        public IEnumerable<ProductCategoryDto> GetAll(string? search, bool? isActive)
        {
            using var db = new MarketplaceContext();
            var query = db.Categories.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.ToLower();
                query = query.Where(c => c.Name.ToLower().Contains(text) || c.Description.ToLower().Contains(text));
            }

            if (isActive != null)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            var categories = query.OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToList();
            return categories.Select(c => ToDto(db, c)).ToList();
        }

        public ProductCategoryDto? GetById(int id)
        {
            using var db = new MarketplaceContext();
            var category = db.Categories.FirstOrDefault(c => c.Id == id);
            return category == null ? null : ToDto(db, category);
        }

        public int Create(ProductCategoryDto category)
        {
            using var db = new MarketplaceContext();
            var entity = new ProductCategory();
            Copy(category, entity);
            db.Categories.Add(entity);
            db.SaveChanges();
            return entity.Id;
        }

        public bool Update(ProductCategoryDto category)
        {
            using var db = new MarketplaceContext();
            var entity = db.Categories.FirstOrDefault(c => c.Id == category.Id);
            if (entity == null)
            {
                return false;
            }

            Copy(category, entity);
            db.SaveChanges();
            return true;
        }

        public bool SetActive(int id, bool isActive)
        {
            using var db = new MarketplaceContext();
            var entity = db.Categories.FirstOrDefault(c => c.Id == id);
            if (entity == null)
            {
                return false;
            }

            entity.IsActive = isActive;
            db.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            using var db = new MarketplaceContext();
            var entity = db.Categories.FirstOrDefault(c => c.Id == id);

            // Каскад удалил бы и товары, поэтому непустую категорию не удаляем.
            if (entity == null || db.Products.Any(p => p.CategoryId == id))
            {
                return false;
            }

            db.Categories.Remove(entity);
            db.SaveChanges();
            return true;
        }

        public int CountProducts(int categoryId)
        {
            using var db = new MarketplaceContext();
            return db.Products.Count(p => p.CategoryId == categoryId);
        }

        public bool NameExists(string name, int excludeId)
        {
            using var db = new MarketplaceContext();
            var value = name.ToLower();
            return db.Categories.Any(c => c.Name.ToLower() == value && c.Id != excludeId);
        }

        private static void Copy(ProductCategoryDto from, ProductCategory to)
        {
            to.Name = from.Name;
            to.Description = from.Description;
            to.ImagePath = from.ImagePath;
            to.IsActive = from.IsActive;
            to.SortOrder = from.SortOrder;
        }

        private static ProductCategoryDto ToDto(MarketplaceContext db, ProductCategory c) => new ProductCategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ImagePath = c.ImagePath,
            IsActive = c.IsActive,
            SortOrder = c.SortOrder,
            ProductsCount = db.Products.Count(p => p.CategoryId == c.Id && !p.IsDeleted),
        };
    }
}
