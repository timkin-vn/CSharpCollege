using Marketplace.Business.Mapping;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;

namespace Marketplace.Business.Services;

public class DashboardService : IDashboardService
{
    private const int RecentCount = 5;

    private readonly IDashboardRepository _repository;

    public DashboardService(IDashboardRepository repository)
    {
        _repository = repository;
    }

    public DashboardStats GetStats()
    {
        var threshold = ProductFilter.DefaultLowStockThreshold;
        var dto = _repository.GetStats(threshold, RecentCount);

        return new DashboardStats
        {
            CategoriesCount = dto.CategoriesCount,
            ProductsCount = dto.ProductsCount,
            ActiveProductsCount = dto.ActiveProductsCount,
            InactiveProductsCount = dto.InactiveProductsCount,
            LowStockThreshold = threshold,
            LowStockProducts = dto.LowStockProducts.Select(ProductMapper.FromDto).ToList()!,
            RecentlyAddedProducts = dto.RecentlyAddedProducts.Select(ProductMapper.FromDto).ToList()!,
            RecentlyUpdatedProducts = dto.RecentlyUpdatedProducts.Select(ProductMapper.FromDto).ToList()!,
        };
    }
}
