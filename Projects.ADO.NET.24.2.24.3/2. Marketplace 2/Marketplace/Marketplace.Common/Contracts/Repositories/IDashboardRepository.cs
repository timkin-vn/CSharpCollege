using Marketplace.Common.Dtos;

namespace Marketplace.Common.Contracts.Repositories;

public interface IDashboardRepository
{
    DashboardStatsDto GetStats(int lowStockThreshold, int recentCount);
}
