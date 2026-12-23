using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.Business.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public int PlaceOrder(int clientId, IEnumerable<OrderProductDto> items)
        {
            var itemList = items?.ToList() ?? new List<OrderProductDto>();
            if (!itemList.Any())
                throw new InvalidOperationException("Корзина пуста.");

            decimal totalCost = itemList.Sum(i => i.Price * i.Count);

            var orderDto = new OrderDto
            {
                ClientId = clientId,
                CreatedAt = DateTime.UtcNow,
                TotalCost = totalCost
            };

            int orderId = _orderRepository.CreateOrder(orderDto);

            foreach (var item in itemList)
            {
                item.OrderId = orderId;
                _orderRepository.AddProductToOrder(item);
            }

            _orderRepository.AddOrderStatus(new OrderStatusDto
            {
                OrderId = orderId,
                Date = DateTime.UtcNow,
                Status = new StatusDto { Id = 1 } // 1 = "Создан"
            });

            return orderId;
        }

        public IEnumerable<OrderDto> GetClientOrders(int clientId) => _orderRepository.GetOrdersByClientId(clientId);

        public OrderDto GetOrderDetails(int orderId) => _orderRepository.GetOrder(orderId);
    }
}