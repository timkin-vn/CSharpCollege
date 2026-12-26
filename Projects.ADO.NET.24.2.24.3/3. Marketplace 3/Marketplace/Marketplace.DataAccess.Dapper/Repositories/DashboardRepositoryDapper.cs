using System.Data;
using Dapper;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using Marketplace.DataAccess.Dapper.Infrastructure;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class DashboardRepositoryDapper : IDashboardRepository
    {
        public DashboardStatsDto GetStats(int lowStockThreshold, int recentCount)
        {
            var products = new ProductRepositoryDapper().GetAllProducts().ToList();
            using var db = Db.Open();
            int Stock(ProductDto p) => p.Counts.FirstOrDefault()?.Count ?? 0;
            return new DashboardStatsDto
            {
                CategoriesCount = db.ExecuteScalar<int>("""select count(*)::int from "Categories" """),
                ProductsCount = products.Count,
                ActiveProductsCount = products.Count(p => p.IsActive),
                InactiveProductsCount = products.Count(p => !p.IsActive),
                LowStockProducts = products.Where(p => p.IsActive && Stock(p) <= lowStockThreshold)
                    .OrderBy(Stock).ThenBy(p => p.Name).Take(recentCount * 2).ToList(),
                RecentlyAddedProducts = products.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
                    .Take(recentCount).ToList(),
                RecentlyUpdatedProducts = products.OrderByDescending(p => p.UpdatedAt).ThenByDescending(p => p.Id)
                    .Take(recentCount).ToList(),
            };
        }
    }
}
