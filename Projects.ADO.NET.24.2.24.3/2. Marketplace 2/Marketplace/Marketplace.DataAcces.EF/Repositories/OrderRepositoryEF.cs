using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.DataContext;
using Marketplace.DataAcces.EF.Entities;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.DataAcces.EF.Repositories;

public class OrderRepositoryEF : IOrderRepository
{
    public int CreateOrder(OrderDto order)
    {
        using var db = new MarketplaceContext();
        using var tx = db.Database.BeginTransaction();
        var entry = new Order { ClientId=order.Client.Id, TotalCost=order.TotalCost, CreatedAt=DateTime.UtcNow };
        db.Orders.Add(entry);
        db.SaveChanges();

        foreach (var line in order.Products.OrderBy(l=>l.ProductId))
        {
            int id = line.ProductId;
            ProductRepositoryEF.Lock(db,id);
            var current = new Availability
            {
                Price=db.ProductPrices.Where(p=>p.ProductId==id).OrderByDescending(p=>p.Date)
                    .ThenByDescending(p=>p.Id).Select(p=>p.Price).FirstOrDefault(),
                Stock=db.ProductCounts.Where(c=>c.ProductId==id).OrderByDescending(c=>c.Date)
                    .ThenByDescending(c=>c.Id).Select(c=>c.Count).FirstOrDefault()
            };
            var left = current.Remaining(line);
            db.OrderProducts.Add(new OrderProduct { OrderId=entry.Id, ProductId=id, Price=line.Price, Count=line.Count });
            db.ProductCounts.Add(new ProductCount { ProductId=id, Count=left, Date=DateTime.UtcNow, ChangeReason=$"Заказ №{entry.Id}" });
        }
        WriteStatus(db,entry.Id,OrderStatusEnum.Created);
        db.SaveChanges();
        tx.Commit();
        return entry.Id;
    }

    static void WriteStatus(MarketplaceContext db,int id,OrderStatusEnum status)
    {
        int key = db.Statuses.Single(s=>s.Value==(int)status).Id;
        db.OrderStatuses.Add(new OrderStatus { OrderId=id, StatusId=key, Date=DateTime.UtcNow });
    }

    public void Advance(int id,OrderStatusEnum expected,OrderStatusEnum next)
    {
        using var db = new MarketplaceContext();
        using var tx = db.Database.BeginTransaction();
        db.Orders.FromSqlInterpolated($"""SELECT * FROM "Orders" WHERE "Id"={id} FOR UPDATE""").ToList();
        var actual = db.OrderStatuses.Where(s=>s.OrderId==id).OrderByDescending(s=>s.Date)
            .ThenByDescending(s=>s.Id).Select(s=>s.Status.Value).FirstOrDefault();
        if (actual != (int)expected) throw new InvalidOperationException("Обновите список заказов.");
        WriteStatus(db,id,next);
        db.SaveChanges();
        tx.Commit();
    }

    public OrderDto? GetOrder(int id) => Load(id,0).SingleOrDefault();
    public IEnumerable<OrderDto> GetOrdersByClientId(int clientId) => Load(0,clientId);
    public IEnumerable<OrderDto> GetAll() => Load(0,0);

    static List<OrderDto> Load(int id,int client)
    {
        using var db = new MarketplaceContext();
        return db.Orders.AsNoTracking().AsSplitQuery().Include(o=>o.Client)
            .Include(o=>o.Products).ThenInclude(p=>p.Product)
            .Include(o=>o.Statuses).ThenInclude(s=>s.Status)
            .Where(o=>(id==0 || o.Id==id) && (client==0 || o.ClientId==client))
            .OrderByDescending(o=>o.Id).AsEnumerable()
            .Select(o=>new OrderDto
            {
                Id=o.Id, TotalCost=o.TotalCost, CreatedAt=o.CreatedAt,
                Client=new() { Id=o.ClientId,Login=o.Client.Login,FirstName=o.Client.FirstName,LastName=o.Client.LastName,Address=o.Client.Address },
                Products=o.Products.OrderBy(p=>p.Id).Select(p=>new OrderProductDto
                {
                    Id=p.Id, OrderId=o.Id, ProductId=p.ProductId, Name=p.Product.Name, Price=p.Price, Count=p.Count
                }).ToList(),
                Status=o.Statuses.OrderBy(s=>s.Date).ThenBy(s=>s.Id).Select(s=>new OrderStatusDto
                {
                    Id=s.Id, OrderId=o.Id, StatusId=s.StatusId, Date=s.Date, Status=(OrderStatusEnum)s.Status.Value
                }).ToList()
            }).ToList();
    }
}
