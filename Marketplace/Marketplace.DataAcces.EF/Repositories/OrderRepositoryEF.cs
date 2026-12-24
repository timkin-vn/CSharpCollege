using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.DataContext;
using Marketplace.DataAcces.EF.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAcces.EF.Repositories
{
    public class OrderRepositoryEF : IOrderRepository
    {
        public int AddOrderStatus(OrderStatusDto orderStatusDto)
        {
            throw new NotImplementedException();
        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            throw new NotImplementedException();
        }

        public int CreateOrder(OrderDto orderDto)
        {
            using (var context = new MarketplaceContext())
            {
                var newOrder = FromDto(orderDto);
                context.Orders.Add(newOrder);
                context.SaveChanges();

                return newOrder.Id;
            }
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            throw new NotImplementedException();
        }

        public OrderDto GetOrder(int orderId)
        {
            using (var context = new MarketplaceContext())
            {
                var query = from o in context.Orders
                            join c in context.Clients on o.ClientId equals c.Id
                            where o.Id == orderId
                            select new { Order = o, Client = c, };
                var oc = query.FirstOrDefault();
                if (oc == null)
                {
                    return null;
                }

                var result = ToDto(oc.Order, oc.Client);
                result.Products = context.OrderProducts.Where(op => op.OrderId == orderId).Select(ToDto).ToList();

                var statusQuery = from os in context.OrderStatuses
                                  join s in context.Statuses on os.StatusId equals s.Id
                                  where os.Id == orderId
                                  orderby os.Date
                                  select new { OrderStatus = os, StatusValue = s.Value, };
                var oss = statusQuery.ToList();

                result.Status = oss.Select(pair => ToDto(pair.OrderStatus, pair.StatusValue)).ToList();

                return result;
            }
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            throw new NotImplementedException();
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            throw new NotImplementedException();
        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            throw new NotImplementedException();
        }

        private Order FromDto(OrderDto orderDto)
        {
            return new Order
            {
                Id = orderDto.Id,
                ClientId = orderDto.Client.Id,
                TotalCost = orderDto.TotalCost,
                CreatedAt = orderDto.CreatedAt.ToUniversalTime(),
            };
        }

        private OrderDto ToDto(Order order, Client client)
        {
            return new OrderDto
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt.ToLocalTime(),
                TotalCost = order.TotalCost,
                Client = new ClientDto
                {
                    Id = client.Id,
                    Login = client.Login,
                    FirstName = client.FirstName,
                    LastName = client.LastName,
                    Address = client.Address,
                },
            };
        }

        private OrderProductDto ToDto(OrderProduct orderProduct)
        {
            return new OrderProductDto
            {
                Id = orderProduct.Id,
                OrderId = orderProduct.OrderId,
                ProductId = orderProduct.ProductId,
                Count = orderProduct.Count,
                Price = orderProduct.Price,
            };
        }

        private OrderStatusDto ToDto(OrderStatus orderStatus, int statusValue)
        {
            return new OrderStatusDto
            {
                Id = orderStatus.Id,
                OrderId = orderStatus.OrderId,
                StatusId = orderStatus.StatusId,
                Date = orderStatus.Date.ToLocalTime(),
                Status = (OrderStatusEnum)statusValue,
            };
        }
    }
}
