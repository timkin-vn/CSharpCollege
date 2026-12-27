using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Dtos;

namespace Marketplace.Common.Contracts.Services;

public interface IOrderService
{
    int Checkout(int clientId, IEnumerable<OrderProductDto> items);
    IEnumerable<OrderDto> Mine(int clientId);
    OrderDto Details(int clientId, int id);
    IEnumerable<OrderDto> All();
    void Advance(int orderId, OrderStatusEnum current);
}
