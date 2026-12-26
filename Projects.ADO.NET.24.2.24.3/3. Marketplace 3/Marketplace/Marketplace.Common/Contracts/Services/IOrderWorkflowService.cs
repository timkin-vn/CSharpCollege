using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;

namespace Marketplace.Common.Contracts.Services;

public interface IOrderWorkflowService
{
    IReadOnlyList<OrderAction> GetActions(OrderStatusEnum status, bool forAdmin);

    void PerformByClient(int orderId, OrderAction action);

    void PerformByAdmin(int orderId, OrderAction action);

    IReadOnlyList<Order> GetAllOrders();

    int GetLoyaltyPercent();
}
