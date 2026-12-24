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
    public class DashboardRepositoryEF : IDashboardRepository
    {
        public DashboardStatsDto GetStats(int lowStockThreshold, int recentCount)
        {
            using var db = new MarketplaceContext();
            var products = new ProductRepositoryEF().GetAllProducts().ToList();
            return new DashboardStatsDto
            {
                CategoriesCount = db.Categories.Count(),
                ProductsCount = products.Count,
                ActiveProductsCount = products.Count(p => p.IsActive),
                InactiveProductsCount = products.Count(p => !p.IsActive),
                LowStockProducts = products
                    .Where(p => p.IsActive && (p.Counts.FirstOrDefault()?.Count ?? 0) <= lowStockThreshold)
                    .OrderBy(p => p.Counts.FirstOrDefault()?.Count ?? 0).ThenBy(p => p.Name)
                    .Take(recentCount * 2).ToList(),
                RecentlyAddedProducts = products.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
                    .Take(recentCount).ToList(),
                RecentlyUpdatedProducts = products.OrderByDescending(p => p.UpdatedAt).ThenByDescending(p => p.Id)
                    .Take(recentCount).ToList(),
            };
        }
    }
}
