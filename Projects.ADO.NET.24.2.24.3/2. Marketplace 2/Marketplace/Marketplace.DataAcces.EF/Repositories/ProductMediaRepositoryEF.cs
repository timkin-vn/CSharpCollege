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
    public class ProductMediaRepositoryEF : IProductMediaRepository
    {
        public IEnumerable<ProductImageDto> GetImages(int productId)
        {
            using var db = new MarketplaceContext();
            return db.ProductImages.Where(i => i.ProductId == productId).OrderBy(i => i.SortOrder).ThenBy(i => i.Id)
                .Select(i => new ProductImageDto
                {
                    Id = i.Id, ProductId = i.ProductId, Path = i.Path, IsMain = i.IsMain, SortOrder = i.SortOrder,
                }).ToList();
        }

        public void ReplaceImages(int productId, IEnumerable<ProductImageDto> images)
        {
            // Один SaveChanges выполняется в одной транзакции.
            using var db = new MarketplaceContext();
            db.ProductImages.RemoveRange(db.ProductImages.Where(i => i.ProductId == productId));
            db.ProductImages.AddRange(images.Select(i => new ProductImage
            {
                ProductId = productId, Path = i.Path, IsMain = i.IsMain, SortOrder = i.SortOrder,
            }));
            db.SaveChanges();
        }

        public IEnumerable<ProductCharacteristicDto> GetCharacteristics(int productId)
        {
            using var db = new MarketplaceContext();
            return db.ProductCharacteristics.Where(c => c.ProductId == productId).OrderBy(c => c.SortOrder).ThenBy(c => c.Id)
                .Select(c => new ProductCharacteristicDto
                {
                    Id = c.Id, ProductId = c.ProductId, Name = c.Name, Value = c.Value, SortOrder = c.SortOrder,
                }).ToList();
        }

        public void ReplaceCharacteristics(int productId, IEnumerable<ProductCharacteristicDto> characteristics)
        {
            using var db = new MarketplaceContext();
            db.ProductCharacteristics.RemoveRange(db.ProductCharacteristics.Where(c => c.ProductId == productId));
            db.ProductCharacteristics.AddRange(characteristics.Select(c => new ProductCharacteristic
            {
                ProductId = productId, Name = c.Name, Value = c.Value, SortOrder = c.SortOrder,
            }));
            db.SaveChanges();
        }
    }
}
