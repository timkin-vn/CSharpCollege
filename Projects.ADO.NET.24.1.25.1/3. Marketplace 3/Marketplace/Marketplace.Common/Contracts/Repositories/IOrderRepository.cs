using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Contracts.Repositories
{
    public interface IOrderRepository
    {
        int CreateOrder(OrderDto orderDto);

        bool UpdateOrder(OrderDto orderDto);

        int AddProductToOrder(OrderProductDto orderProductDto);

        bool UpdateOrderProduct(OrderProductDto orderProductDto);

        bool DeleteOrderProduct(int orderProductId);

        int AddOrderStatus(OrderStatusDto orderStatusDto);

        OrderDto GetOrder(int orderId);

        IEnumerable<OrderDto> GetOrdersByClientId(int clientId);
        
        IEnumerable<OrderDto> GetAllOrders();
    }
}
