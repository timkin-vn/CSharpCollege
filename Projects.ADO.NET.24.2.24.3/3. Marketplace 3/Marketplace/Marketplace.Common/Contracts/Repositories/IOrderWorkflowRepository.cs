using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Dtos;

namespace Marketplace.Common.Contracts.Repositories;

public interface IOrderWorkflowRepository
{
    IReadOnlyList<OrderDto> GetAll();

    decimal GetRedeemedTotal(int clientId);

    void Transition(int orderId, IReadOnlyCollection<OrderStatusEnum> from, IReadOnlyList<OrderStatusEnum> to, bool returnStock);
}
