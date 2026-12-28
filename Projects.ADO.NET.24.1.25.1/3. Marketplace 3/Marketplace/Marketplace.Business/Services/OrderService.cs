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
        private readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public int PlaceOrder(int clientId, IEnumerable<OrderProductDto> items)
        {
            var itemList = items?.ToList() ?? new List<OrderProductDto>();
            if (!itemList.Any())
                throw new InvalidOperationException("Корзина пуста.");

            // Проверяем наличие всех товаров на складе до создания заказа
            foreach (var item in itemList)
            {
                var productFromDb = _productRepository.GetProductById(item.ProductId);
                int currentStock = productFromDb?.Counts?.LastOrDefault()?.Count ?? 0;

                if (currentStock <= 0)
                    throw new InvalidOperationException($"Товар «{productFromDb?.Name}» закончился на складе.");

                if (currentStock < item.Count)
                    throw new InvalidOperationException($"Недостаточно товара «{productFromDb?.Name}» (в наличии: {currentStock} шт., выбрано: {item.Count} шт.).");
            }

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

                // Списываем купленное количество со склада
                var productFromDb = _productRepository.GetProductById(item.ProductId);
                int currentStock = productFromDb?.Counts?.LastOrDefault()?.Count ?? 0;
                int newStock = Math.Max(0, currentStock - item.Count);

                _productRepository.AddProductCount(new ProductCountDto
                {
                    ProductId = item.ProductId,
                    Count = newStock,
                    Date = DateTime.UtcNow,
                    ChangeReason = $"Заказ №{orderId}"
                });
            }

            _orderRepository.AddOrderStatus(new OrderStatusDto
            {
                OrderId = orderId,
                Date = DateTime.UtcNow,
                Status = new StatusDto { Id = 1 }
            });

            return orderId;
        }

        public IEnumerable<OrderDto> GetClientOrders(int clientId) => _orderRepository.GetOrdersByClientId(clientId);

        public OrderDto GetOrderDetails(int orderId) => _orderRepository.GetOrder(orderId);
    }
}
