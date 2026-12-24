using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.DataContext;
using Marketplace.DataAcces.EF.Entities;
using Microsoft.EntityFrameworkCore;
using ProductCount = Marketplace.DataAcces.EF.Entities.ProductCount;
using ProductPrice = Marketplace.DataAcces.EF.Entities.ProductPrice;
using ProductImage = Marketplace.DataAcces.EF.Entities.ProductImage;
using ProductCharacteristic = Marketplace.DataAcces.EF.Entities.ProductCharacteristic;
using Client = Marketplace.DataAcces.EF.Entities.Client;
using Product = Marketplace.DataAcces.EF.Entities.Product;
using ProductCategory = Marketplace.DataAcces.EF.Entities.ProductCategory;
using Order = Marketplace.DataAcces.EF.Entities.Order;
using OrderProduct = Marketplace.DataAcces.EF.Entities.OrderProduct;
using OrderStatus = Marketplace.DataAcces.EF.Entities.OrderStatus;
using Marketplace.Common.BusinessModels.Enums;

namespace Marketplace.DataAcces.EF.Repositories
{
    public class OrderRepositoryEF : IOrderRepository
    {
        public int CreateOrder(OrderDto orderDto)
        {
            using var db = new MarketplaceContext();
            var order = new Order
            {
                ClientId = orderDto.Client.Id,
                TotalCost = orderDto.TotalCost,
                CreatedAt = orderDto.CreatedAt.ToUniversalTime(),
                DeliveryAddress = orderDto.DeliveryAddress,
            };
            db.Orders.Add(order);
            db.SaveChanges();
            return order.Id;
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            using var db = new MarketplaceContext();
            var order = db.Orders.FirstOrDefault(o => o.Id == orderDto.Id);
            if (order == null)
            {
                return false;
            }

            order.TotalCost = orderDto.TotalCost;
            order.DeliveryAddress = orderDto.DeliveryAddress;
            db.SaveChanges();
            return true;
        }

        public int AddProductToOrder(OrderProductDto dto)
        {
            using var db = new MarketplaceContext();
            var line = new OrderProduct { OrderId = dto.OrderId, ProductId = dto.ProductId, Price = dto.Price, Count = dto.Count };
            db.OrderProducts.Add(line);
            db.SaveChanges();
            return line.Id;
        }

        public bool UpdateOrderProduct(OrderProductDto dto)
        {
            using var db = new MarketplaceContext();
            var line = db.OrderProducts.FirstOrDefault(op => op.Id == dto.Id);
            if (line == null)
            {
                return false;
            }

            line.Price = dto.Price;
            line.Count = dto.Count;
            db.SaveChanges();
            return true;
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            using var db = new MarketplaceContext();
            var line = db.OrderProducts.FirstOrDefault(op => op.Id == orderProductId);
            if (line == null)
            {
                return false;
            }

            db.OrderProducts.Remove(line);
            db.SaveChanges();
            return true;
        }

        public int AddOrderStatus(OrderStatusDto dto)
        {
            using var db = new MarketplaceContext();
            var value = (int)dto.Status;
            var statusId = dto.StatusId != 0 ? dto.StatusId : db.Statuses.First(s => s.Value == value).Id;
            var status = new OrderStatus { OrderId = dto.OrderId, StatusId = statusId, Date = dto.Date.ToUniversalTime() };
            db.OrderStatuses.Add(status);
            db.SaveChanges();
            return status.Id;
        }

        public OrderDto GetOrder(int orderId)
        {
            using var db = new MarketplaceContext();
            return Query(db).Where(o => o.Id == orderId).ToList().Select(o => ToDto(db, o)).FirstOrDefault()!;
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            using var db = new MarketplaceContext();
            var orders = Query(db).Where(o => o.ClientId == clientId).OrderByDescending(o => o.CreatedAt).ToList();
            return orders.Select(o => ToDto(db, o)).ToList();
        }

        private static IQueryable<Order> Query(MarketplaceContext db) =>
            db.Orders
                .Include(o => o.Client)
                .Include(o => o.Products).ThenInclude(p => p.Product)
                .Include(o => o.Statuses).ThenInclude(s => s.Status);

        private static OrderDto ToDto(MarketplaceContext db, Order order)
        {
            var last = order.Statuses.OrderBy(s => s.Date).ThenBy(s => s.Id).LastOrDefault();
            return new OrderDto
            {
                Id = order.Id,
                TotalCost = order.TotalCost,
                CreatedAt = order.CreatedAt.ToLocalTime(),
                DeliveryAddress = order.DeliveryAddress,
                StatusName = last?.Status.StatusDescription ?? "Создан",
                Client = new ClientDto
                {
                    Id = order.Client.Id,
                    Login = order.Client.Login,
                    FirstName = order.Client.FirstName,
                    LastName = order.Client.LastName,
                    Address = order.Client.Address,
                },
                Products = order.Products.OrderBy(p => p.Id).Select(p => new OrderProductDto
                {
                    Id = p.Id, OrderId = p.OrderId, ProductId = p.ProductId, ProductName = p.Product.Name,
                    Price = p.Price, Count = p.Count,
                }).ToList(),
                Status = order.Statuses.OrderBy(s => s.Date).Select(s => new OrderStatusDto
                {
                    Id = s.Id, OrderId = s.OrderId, StatusId = s.StatusId, Date = s.Date.ToLocalTime(),
                    Status = (OrderStatusEnum)s.Status.Value,
                }).ToList(),
            };
        }
    }
}
