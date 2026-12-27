using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Ef.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAccess.Ef
{
    public class OrderEfRepository : IOrderRepository
    {
        public int CreateOrder(OrderDto orderDto)
        {
            using var context = new MarketplaceDbContext();

            var entity = new OrderEntity
            {
                ClientId = orderDto.ClientId,
                Created = orderDto.CreatedAt,
                TotalCost = orderDto.TotalCost,
            };

            context.Orders.Add(entity);
            context.SaveChanges();
            return entity.Id;
        }

        public bool UpdateOrder(OrderDto orderDto)
        {
            using var context = new MarketplaceDbContext();

            var entity = context.Orders.Find(orderDto.Id);
            if (entity == null)
            {
                return false;
            }

            entity.ClientId = orderDto.ClientId;
            entity.Created = orderDto.CreatedAt;
            entity.TotalCost = orderDto.TotalCost;

            context.SaveChanges();
            return true;
        }

        public int AddProductToOrder(OrderProductDto orderProductDto)
        {
            using var context = new MarketplaceDbContext();

            var entity = new OrderProductEntity
            {
                OrderId = orderProductDto.OrderId,
                ProductId = orderProductDto.ProductId,
                Count = orderProductDto.Count,
                Price = orderProductDto.Price,
            };

            context.OrderProducts.Add(entity);
            context.SaveChanges();
            return entity.Id;
        }

        public bool UpdateOrderProduct(OrderProductDto orderProductDto)
        {
            using var context = new MarketplaceDbContext();

            var entity = context.OrderProducts.Find(orderProductDto.Id);
            if (entity == null)
            {
                return false;
            }

            entity.ProductId = orderProductDto.ProductId;
            entity.Count = orderProductDto.Count;
            entity.Price = orderProductDto.Price;

            context.SaveChanges();
            return true;
        }

        public bool DeleteOrderProduct(int orderProductId)
        {
            using var context = new MarketplaceDbContext();

            var entity = context.OrderProducts.Find(orderProductId);
            if (entity == null)
            {
                return false;
            }

            context.OrderProducts.Remove(entity);
            context.SaveChanges();
            return true;
        }

        public int AddOrderStatus(OrderStatusDto orderStatusDto)
        {
            if (orderStatusDto.Status == null)
            {
                throw new ArgumentException("Status must be set", nameof(orderStatusDto));
            }

            using var context = new MarketplaceDbContext();

            var entity = new OrderStatusEntity
            {
                OrderId = orderStatusDto.OrderId,
                StatusId = orderStatusDto.Status.Id,
                Date = orderStatusDto.Date,
            };

            context.OrderStatuses.Add(entity);
            context.SaveChanges();
            return entity.Id;
        }

        public OrderDto GetOrder(int orderId)
        {
            using var context = new MarketplaceDbContext();

            var entity = BuildQuery(context)
                .AsNoTracking()
                .FirstOrDefault(o => o.Id == orderId);

            return entity != null ? MapToDto(entity) : null!;
        }

        public IEnumerable<OrderDto> GetOrdersByClientId(int clientId)
        {
            using var context = new MarketplaceDbContext();

            return BuildQuery(context)
                .AsNoTracking()
                .Where(o => o.ClientId == clientId)
                .OrderBy(o => o.Id)
                .ToList()
                .Select(MapToDto)
                .ToList();
        }

        private static IQueryable<OrderEntity> BuildQuery(MarketplaceDbContext context)
        {
            return context.Orders
                .Include(o => o.Client)
                .Include(o => o.Products)
                    .ThenInclude(p => p.Product)
                        .ThenInclude(p => p!.Category)
                .Include(o => o.Statuses)
                    .ThenInclude(s => s.Status);
        }

        private static OrderDto MapToDto(OrderEntity entity)
        {
            return new OrderDto
            {
                Id = entity.Id,
                ClientId = entity.ClientId,
                CreatedAt = entity.Created,
                TotalCost = entity.TotalCost,
                Client = entity.Client != null
                    ? new ClientDto
                    {
                        Id = entity.Client.Id,
                        Login = entity.Client.Login,
                        FirstName = entity.Client.FirstName,
                        LastName = entity.Client.LastName,
                        Address = entity.Client.Address,
                    }
                    : null,
                Products = entity.Products.Select(p => new OrderProductDto
                {
                    Id = p.Id,
                    OrderId = p.OrderId,
                    ProductId = p.ProductId,
                    Count = p.Count,
                    Price = p.Price,
                    Product = p.Product != null
                        ? new ProductDto
                        {
                            Id = p.Product.Id,
                            Name = p.Product.Name,
                            Description = p.Product.Description,
                            Category = p.Product.Category != null
                                ? new ProductCategoryDto
                                {
                                    Id = p.Product.Category.Id,
                                    CategoryName = p.Product.Category.Name,
                                }
                                : null!,
                            Prices = new List<ProductPriceDto>(),
                            Counts = new List<ProductCountDto>(),
                        }
                        : null,
                }).ToList(),
                Statuses = entity.Statuses.Select(s => new OrderStatusDto
                {
                    Id = s.Id,
                    OrderId = s.OrderId,
                    Date = s.Date,
                    Status = s.Status != null
                        ? new StatusDto
                        {
                            Id = s.Status.Id,
                            StatusText = s.Status.StatusText,
                            StatusValue = s.Status.StatusValue,
                        }
                        : null!,
                }).ToList(),
            };
        }
    }
}