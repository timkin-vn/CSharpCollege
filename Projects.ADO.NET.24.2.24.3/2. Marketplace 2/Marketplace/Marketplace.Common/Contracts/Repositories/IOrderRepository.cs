using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Dtos;

namespace Marketplace.Common.Contracts.Repositories;

public interface IOrderRepository
{
    // A placed order is immutable. Editing is limited to the cart.
    int CreateOrder(OrderDto order);
    OrderDto? GetOrder(int id);
    IEnumerable<OrderDto> GetOrdersByClientId(int clientId);
    IEnumerable<OrderDto> GetAll();
    void Advance(int id, OrderStatusEnum expected, OrderStatusEnum next);
}
