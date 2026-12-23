using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;

namespace Marketplace.Business.Services;

public class OrderService(IOrderRepository orders) : IOrderService
{
    public int Checkout(int clientId, IEnumerable<OrderProductDto> items)
    {
        var lines = items.ToList();
        if (clientId <= 0 || lines.Count == 0) throw new ArgumentException("Выберите товары для заказа.");
        if (lines.Any(l => l.ProductId <= 0 || l.Count <= 0 || l.Price <= 0))
            throw new ArgumentException("Проверьте цену и количество.");
        if (lines.DistinctBy(l=>l.ProductId).Count() != lines.Count)
            throw new ArgumentException("Объедините одинаковые товары.");
        return orders.CreateOrder(new OrderDto
        {
            Client = new() { Id=clientId }, Products=lines,
            TotalCost=lines.Sum(l=>l.Count*l.Price), CreatedAt=DateTime.UtcNow
        });
    }

    public IEnumerable<OrderDto> Mine(int clientId) => clientId > 0
        ? orders.GetOrdersByClientId(clientId) : throw new ArgumentException("Войдите в профиль.");

    public OrderDto Details(int clientId,int id)
    {
        var order = orders.GetOrder(id);
        if (order == null || order.Client.Id != clientId) throw new InvalidOperationException("Заказ не найден.");
        return order;
    }

    public IEnumerable<OrderDto> All() => orders.GetAll();

    public void Advance(int orderId, OrderStatusEnum current)
    {
        var next = current switch
        {
            OrderStatusEnum.Created => OrderStatusEnum.ProcessingSubmitted,
            OrderStatusEnum.ProcessingSubmitted => OrderStatusEnum.Approved,
            _ => throw new InvalidOperationException("Заказ уже подтверждён.")
        };
        orders.Advance(orderId,current,next);
    }
}
