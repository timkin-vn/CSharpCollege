using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Services;

public interface IDashboardService
{
    DashboardStats GetStats();
}
