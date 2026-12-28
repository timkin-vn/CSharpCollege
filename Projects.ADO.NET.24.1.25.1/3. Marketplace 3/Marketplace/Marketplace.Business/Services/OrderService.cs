using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Dtos;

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

        public int CreateOrder(Order order)
        {
            ValidateProductsInOrder(order);
            return _orderRepository.CreateOrder(ToDto(order));
        }

        public bool UpdateOrder(Order order)
        {
            return _orderRepository.UpdateOrder(ToDto(order));
        }

        public int AddProductToOrder(OrderProduct orderProduct)
        {
            ValidateAddProductToOrder(orderProduct);
            return _orderRepository.AddProductToOrder(ToDto(orderProduct));
        }

        public bool UpdateOrderProduct(OrderProduct orderProduct)
        {
            return _orderRepository.UpdateOrderProduct(ToDto(orderProduct));
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            return _orderRepository.DeleteOrderProduct(orderProductId);
        }

        public int AddOrderStatus(OrderStatus orderStatus)
        {
            if (orderStatus?.Status?.StatusValue == OrderStatusEnum.Created)
            {
                ValidateFullOrderStock(orderStatus.OrderId);
            }

            return _orderRepository.AddOrderStatus(ToDto(orderStatus));
        }

        public Order GetOrder(int orderId)
        {
            return FromDto(_orderRepository.GetOrder(orderId));
        }

        public IEnumerable<Order> GetOrdersByClientId(int clientId)
        {
            return _orderRepository.GetOrdersByClientId(clientId).Select(FromDto).ToList();
        }

        // Валидация

        private void ValidateAddProductToOrder(OrderProduct orderProduct)
        {
            var product = _productRepository.GetProductById(orderProduct.ProductId);
            if (product == null)
                throw new InvalidOperationException($"Product {orderProduct.ProductId} not found.");

            var stock = GetAvailableStock(product);
            var order = _orderRepository.GetOrder(orderProduct.OrderId);

            var alreadyInOrder = order?.Products?
                .Where(p => p.ProductId == orderProduct.ProductId)
                .Sum(p => p.Count) ?? 0;

            if (alreadyInOrder + orderProduct.Count > stock)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for product {orderProduct.ProductId}. " +
                    $"Available: {stock}, already in order: {alreadyInOrder}, requested: {orderProduct.Count}.");
            }
        }

        private void ValidateProductsInOrder(Order order)
        {
            foreach (var op in order.Products ?? Enumerable.Empty<OrderProduct>())
            {
                var product = _productRepository.GetProductById(op.ProductId);
                if (product == null)
                    throw new InvalidOperationException($"Product {op.ProductId} not found.");

                var stock = GetAvailableStock(product);
                if (op.Count > stock)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for product {op.ProductId}. " +
                        $"Available: {stock}, in order: {op.Count}.");
                }
            }
        }

        private void ValidateFullOrderStock(int orderId)
        {
            var order = _orderRepository.GetOrder(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order {orderId} not found.");

            foreach (var op in order.Products ?? Enumerable.Empty<OrderProductDto>())
            {
                var product = _productRepository.GetProductById(op.ProductId);
                if (product == null)
                    throw new InvalidOperationException($"Product {op.ProductId} not found.");

                var stock = GetAvailableStock(product);
                if (op.Count > stock)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for product {op.ProductId}. " +
                        $"Available: {stock}, in order: {op.Count}.");
                }
            }
        }

        private static int GetAvailableStock(ProductDto product)
        {
            return product.Counts?.LastOrDefault()?.Count ?? 0;
        }

        // Маппинг

        private static OrderDto ToDto(Order order) => new()
        {
            Id = order.Id,
            ClientId = order.ClientId,
            CreatedAt = order.CreatedAt,
            TotalCost = order.TotalCost,
            Client = order.Client != null ? ToDto(order.Client) : null,
            Products = order.Products?.Select(ToDto).ToList() ?? new List<OrderProductDto>(),
            Statuses = order.Statuses?.Select(ToDto).ToList() ?? new List<OrderStatusDto>(),
        };

        private static ClientDto ToDto(Client client) => new()
        {
            Id = client.Id,
            Login = client.Login,
            FirstName = client.FirstName,
            LastName = client.LastName,
            Address = client.Address,
        };

        private static OrderProductDto ToDto(OrderProduct op) => new()
        {
            Id = op.Id,
            OrderId = op.OrderId,
            ProductId = op.ProductId,
            Count = op.Count,
            Price = op.Price,
        };

        private static OrderStatusDto ToDto(OrderStatus os) => new()
        {
            Id = os.Id,
            OrderId = os.OrderId,
            Date = os.Date,
            Status = new StatusDto
            {
                Id = os.Status.Id,
                StatusText = os.Status.StatusText,
                StatusValue = os.Status.StatusValue,
            },
        };

        private static Order FromDto(OrderDto dto)
        {
            if (dto == null) return null!;

            return new Order
            {
                Id = dto.Id,
                ClientId = dto.ClientId,
                CreatedAt = dto.CreatedAt,
                TotalCost = dto.TotalCost,
                Client = dto.Client != null ? new Client
                {
                    Id = dto.Client.Id,
                    Login = dto.Client.Login,
                    FirstName = dto.Client.FirstName,
                    LastName = dto.Client.LastName,
                    Address = dto.Client.Address,
                } : null,
                Products = dto.Products?.Select(p => new OrderProduct
                {
                    Id = p.Id,
                    OrderId = p.OrderId,
                    ProductId = p.ProductId,
                    Count = p.Count,
                    Price = p.Price,
                }).ToList() ?? new List<OrderProduct>(),
                Statuses = dto.Statuses?.Select(s => new OrderStatus
                {
                    Id = s.Id,
                    OrderId = s.OrderId,
                    Date = s.Date,
                    Status = new Status
                    {
                        Id = s.Status.Id,
                        StatusText = s.Status.StatusText,
                        StatusValue = s.Status.StatusValue,
                    },
                }).ToList() ?? new List<OrderStatus>(),
            };
        }
    }
}