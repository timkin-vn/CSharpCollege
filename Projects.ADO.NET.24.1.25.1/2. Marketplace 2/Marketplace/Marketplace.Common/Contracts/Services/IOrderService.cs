using Marketplace.Common.Dtos;
using System.Collections.Generic;

namespace Marketplace.Common.Contracts.Services
{
    public interface IOrderService
    {
        int PlaceOrder(int clientId, IEnumerable<OrderProductDto> items);
        IEnumerable<OrderDto> GetClientOrders(int clientId);
        OrderDto GetOrderDetails(int orderId);
    }
}