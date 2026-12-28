using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Services
{
    public interface IOrderService
    {
        int CreateOrder(Order order);

        bool UpdateOrder(Order order);

        int AddProductToOrder(OrderProduct orderProduct);

        bool UpdateOrderProduct(OrderProduct orderProduct);

        bool DeleteOrderProduct(int orderProductId);

        int AddOrderStatus(OrderStatus orderStatus);

        Order GetOrder(int orderId);

        IEnumerable<Order> GetOrdersByClientId(int clientId);
    }
}