using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.EF.DataContext;
using Marketplace.DataAccess.EF.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.EF.Repositories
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
                var orderQuery = from o in context.Orders
                                 join c in context.Clients on o.ClientId equals c.Id
                                 where o.Id == orderId
                                 select new { Order = o, Client = c, };
                var oc = orderQuery.FirstOrDefault();
                if (oc == null)
                {
                    return null;
                }

                var result = ToDto(oc.Order, oc.Client);
                result.Products = context.OrderProducts.Select(ToDto).ToList();

                var statusQuery = from os in context.OrderStatuses
                                  join s in context.Statuses on os.StatusId equals s.Id
                                  where os.OrderId == orderId
                                  orderby os.Date
                                  select new { OrderStatus = os, Status = s, };
                var orderStatusPairs = statusQuery.ToList();
                result.Statuses = orderStatusPairs.Select(osp => ToDto(osp.OrderStatus, osp.Status)).ToList();

                return result;
            }
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            using var context = new MarketplaceContext();
            var orderQuery = from o in context.Orders
                             join c in context.Clients on o.ClientId equals c.Id
                             where c.Id == clientId
                             select new { Order = o, Client = c, };
            var ocs = orderQuery;
            if (ocs == null) return null;
            var results = from oc in ocs select ToDto(oc.Order, oc.Client);
            foreach( var result in results )
            {
                result.Products = context.OrderProducts.Select(ToDto).ToList();
                var statusQuery = from os in context.OrderStatuses
                                  join s in context.Statuses on os.StatusId equals s.Id
                                  where os.OrderId == result.Id
                                  orderby os.Date
                                  select new
                                  {
                                      OrderStatus = os,
                                      Status = s,
                                  };
                var orderStatusPairs = statusQuery.ToList();
                result.Statuses = orderStatusPairs.Select(osp => ToDto(osp.OrderStatus, osp.Status)).ToList();
            }
            return results;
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
                CreatedAt = orderDto.CreatedAt.ToUniversalTime(),
                TotalCost = orderDto.TotalCost,
            };
        }

        private OrderDto ToDto(Order order, Client client)
        {
            return new OrderDto
            {
                Id = order.Id,
                ClientId = order.ClientId,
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
                Price = orderProduct.Price,
                Count = orderProduct.Count,
            };
        }

        private OrderStatusDto ToDto(OrderStatus orderStatus, Status status)
        {
            return new OrderStatusDto
            {
                Id = orderStatus.Id,
                OrderId = orderStatus.OrderId,
                Date = orderStatus.Date.ToLocalTime(),
                Status = new StatusDto
                {
                    Id = status.Id,
                    StatusText = status.StatusDescription,
                    StatusValue = (OrderStatusEnum)status.Value,
                },
            };
        }
    }
}
