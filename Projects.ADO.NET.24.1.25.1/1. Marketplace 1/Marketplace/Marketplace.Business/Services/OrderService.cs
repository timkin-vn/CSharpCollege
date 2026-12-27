using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Business.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public int AddOrderStatus(OrderStatus orderStatus) => _orderRepository.AddOrderStatus(ToDto(orderStatus));

        public int AddProductToOrder(OrderProduct product) => _orderRepository.AddProductToOrder(ToDto(product));

        public int CreateOrder(Order order)
        {
            var orderId = _orderRepository.CreateOrder(ToDto(order));
            var createDate = DateTime.Now;
            foreach (var item in order.Products ?? [])
            {
                _orderRepository.AddProductToOrder(new()
                {
                    ProductId = item.ProductId,
                    OrderId = orderId,
                    Count = item.Count,
                    Price = item.Price,
                });
            }
            foreach (var item in order.Statuses ?? [])
            {
                _orderRepository.AddOrderStatus(new()
                {
                    OrderId = orderId,
                    Date = createDate,
                    Status = ToDto(item.Status),
                });
            }
            return orderId;
        }

        public bool DeleteOrderProduct(int orderProductId) => _orderRepository.DeleteOrderProduct(orderProductId);

        public Order GetOrder(int orderId) => FromDto(_orderRepository.GetOrder(orderId));

        public IEnumerable<Order> GetOrdersByClientId(int clientId) => _orderRepository.GetOrdersByClientId(clientId).Select(FromDto);

        public bool UpdateOrder(Order order) => _orderRepository.UpdateOrder(ToDto(order));

        public bool UpdateOrderProduct(OrderProduct product) => _orderRepository.UpdateOrderProduct(ToDto(product));

        private static OrderProductDto ToDto(OrderProduct orderProduct) => new()
        {
            Id = orderProduct.Id,
            OrderId = orderProduct.OrderId,
            Price = orderProduct.Price,
            Count = orderProduct.Count,
            ProductId = orderProduct.ProductId,
        };
        private static OrderProduct FromDto(OrderProductDto orderProduct) => orderProduct is null ? null : new()
        {
            Id = orderProduct.Id,
            OrderId = orderProduct.OrderId,
            Price = orderProduct.Price,
            Count = orderProduct.Count,
            ProductId = orderProduct.ProductId,
        };
        private static OrderStatusDto ToDto(OrderStatus orderStatus) => new()
        {
            Id = orderStatus.Id,
            OrderId = orderStatus.OrderId,
            Status = ToDto(orderStatus.Status),
        };
        private static OrderStatus FromDto(OrderStatusDto orderStatus) => orderStatus is null ? null : new()
        {
            Id = orderStatus.Id,
            OrderId = orderStatus.OrderId,
            Status = FromDto(orderStatus.Status),
        };
        private static StatusDto ToDto(Status status) => new()
        {
            Id = status.Id,
            StatusText = status.StatusText,
            StatusValue = status.StatusValue,
        };
        private static Status FromDto(StatusDto status) => status is null ? null : new()
        {
            Id = status.Id,
            StatusText = status.StatusText,
            StatusValue = status.StatusValue,
        };

        private static OrderDto ToDto(Order order) => new OrderDto
        {
            Id = order.Id,
            Products = order.Products.Select(ToDto).ToList(),
            Statuses = order.Statuses.Select(ToDto).ToList(),
            ClientId = order.ClientId,
            Client = ToDto(order.Client),
            CreatedAt = order.CreatedAt,
            TotalCost = order.TotalCost,
        };
        private static Order FromDto(OrderDto order) => order is null ? null : new Order
        {
            Id = order.Id,
            Products = (order.Products ?? Enumerable.Empty<OrderProductDto>()).Where(dto => dto is not null).Select(FromDto).ToList(),
            Client = FromDto(order.Client),
            CreatedAt = order.CreatedAt,
            TotalCost = order.TotalCost,
            ClientId = order.ClientId,
            Statuses = (order.Statuses ?? Enumerable.Empty<OrderStatusDto>()).Where(dto => dto is not null).Select(FromDto).ToList()
        };
        private static ClientDto ToDto(Client client)
        {
            return new ClientDto
            {
                Id = client.Id,
                Login = client.Login,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Address = client.Address,
            };
        }

        private static Client FromDto(ClientDto clientDto)
        {
            if (clientDto == null)
            {
                return null;
            }

            return new Client
            {
                Id = clientDto.Id,
                Login = clientDto.Login,
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Address = clientDto.Address,
            };
        }
    }
}
