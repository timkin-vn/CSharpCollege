using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.EF.DataContext;
using Marketplace.DataAccess.EF.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAccess.EF.Repositories
{
    public class OrderRepositoryEF : IOrderRepository
    {
        public int AddOrderStatus(OrderStatusDto orderStatusDto)
        {
            using var context = new MarketplaceContext();
            var entity = new OrderStatus
            {
                OrderId = orderStatusDto.OrderId,
                StatusId = orderStatusDto.Status.Id,
                Date = orderStatusDto.Date.ToUniversalTime()
            };
            context.OrderStatuses.Add(entity);
            context.SaveChanges();
            return entity.Id;
        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            using var context = new MarketplaceContext();
            var entity = new OrderProduct
            {
                OrderId = orderProductDto.OrderId,
                ProductId = orderProductDto.ProductId,
                Count = orderProductDto.Count,
                Price = orderProductDto.Price
            };
            context.OrderProducts.Add(entity);
            context.SaveChanges();
            return entity.Id;
        }

        public int CreateOrder(OrderDto orderDto)
        {
            using var context = new MarketplaceContext();
            var newOrder = FromDto(orderDto);
            context.Orders.Add(newOrder);
            context.SaveChanges();
            return newOrder.Id;
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            using var context = new MarketplaceContext();
            var entity = context.OrderProducts.FirstOrDefault(op => op.Id == orderProductId);
            if (entity == null) return false;

            context.OrderProducts.Remove(entity);
            context.SaveChanges();
            return true;
        }

        public OrderDto GetOrder(int orderId)
        {
            using var context = new MarketplaceContext();
            var oc = (from o in context.Orders
                      join c in context.Clients on o.ClientId equals c.Id
                      where o.Id == orderId
                      select new { Order = o, Client = c }).FirstOrDefault();

            if (oc == null) return null;

            var result = ToDto(oc.Order, oc.Client);
            FillOrderDetails(context, result);
            return result;
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            using var context = new MarketplaceContext();
            var list = (from o in context.Orders
                        join c in context.Clients on o.ClientId equals c.Id
                        where o.ClientId == clientId
                        orderby o.CreatedAt descending
                        select new { Order = o, Client = c }).ToList();

            var result = new List<OrderDto>();
            foreach (var item in list)
            {
                var dto = ToDto(item.Order, item.Client);
                FillOrderDetails(context, dto);
                result.Add(dto);
            }
            return result;
        }

        public IEnumerable<OrderDto> GetAllOrders()
        {
            using var context = new MarketplaceContext();
            var list = (from o in context.Orders
                        join c in context.Clients on o.ClientId equals c.Id
                        orderby o.CreatedAt descending
                        select new { Order = o, Client = c }).ToList();

            var result = new List<OrderDto>();
            foreach (var item in list)
            {
                var dto = ToDto(item.Order, item.Client);
                FillOrderDetails(context, dto);
                result.Add(dto);
            }
            return result;
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            using var context = new MarketplaceContext();
            var entity = context.Orders.FirstOrDefault(o => o.Id == orderDto.Id);
            if (entity == null) return false;

            entity.TotalCost = orderDto.TotalCost;
            context.SaveChanges();
            return true;
        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            using var context = new MarketplaceContext();
            var entity = context.OrderProducts.FirstOrDefault(op => op.Id == orderProductDto.Id);
            if (entity == null) return false;

            entity.Count = orderProductDto.Count;
            entity.Price = orderProductDto.Price;
            context.SaveChanges();
            return true;
        }

        private void FillOrderDetails(MarketplaceContext context, OrderDto dto)
        {
            var productsQuery = from op in context.OrderProducts
                                join p in context.Products on op.ProductId equals p.Id
                                where op.OrderId == dto.Id
                                select new { OrderProduct = op, Product = p };

            dto.Products = productsQuery.ToList().Select(x => new OrderProductDto
            {
                Id = x.OrderProduct.Id,
                OrderId = x.OrderProduct.OrderId,
                ProductId = x.OrderProduct.ProductId,
                Price = x.OrderProduct.Price,
                Count = x.OrderProduct.Count,
                Product = new ProductDto { Id = x.Product.Id, Name = x.Product.Name }
            }).ToList();

            var statusQuery = from os in context.OrderStatuses
                              join s in context.Statuses on os.StatusId equals s.Id
                              where os.OrderId == dto.Id
                              orderby os.Date
                              select new { OrderStatus = os, Status = s };

            dto.Statuses = statusQuery.ToList().Select(osp => ToDto(osp.OrderStatus, osp.Status)).ToList();
        }

        private Order FromDto(OrderDto orderDto)
        {
            return new Order
            {
                Id = orderDto.Id,
                ClientId = orderDto.Client?.Id ?? orderDto.ClientId,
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
