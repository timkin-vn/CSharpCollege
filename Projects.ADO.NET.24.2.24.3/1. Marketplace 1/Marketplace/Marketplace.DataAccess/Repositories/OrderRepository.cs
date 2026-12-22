using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;

namespace Marketplace.DataAccess.Repositories;

public class OrderRepository : IOrderRepository
{
    public int CreateOrder(OrderDto order)
    {
        using var db = new Session(true);
        var id = db.Scalar("""
            INSERT INTO "Orders" ("ClientId","TotalCost","CreatedAt")
            VALUES (@client,@total,clock_timestamp()) RETURNING "Id"
            """, new { client=order.Client.Id, total=order.TotalCost });

        // All checkouts take locks in the same order.
        foreach (var line in order.Products.OrderBy(p => p.ProductId))
        {
            var pid = line.ProductId;
            db.LockProduct(pid);
            var current = db.Query<Availability>("""
                SELECT COALESCE((SELECT "Price" FROM "ProductPrices" WHERE "ProductId"=@pid
                    ORDER BY "Date" DESC,"Id" DESC LIMIT 1),0) AS "Price",
                    COALESCE((SELECT "Count" FROM "ProductCounts" WHERE "ProductId"=@pid
                    ORDER BY "Date" DESC,"Id" DESC LIMIT 1),0) AS "Stock"
                """, new { pid },
            r => new Availability { Price=r.GetDecimal(0), Stock=r.GetInt32(1) }).Single();
            var left = current.Remaining(line);
            db.Run("""
                INSERT INTO "OrderProducts" ("OrderId","ProductId","Price","Count")
                VALUES (@id,@pid,@Price,@Count)
                """, new { id,pid,line.Price,line.Count });
            db.Stock(pid,left,$"Заказ №{id}");
        }
        WriteStatus(db,id,OrderStatusEnum.Created);
        db.Commit();
        return id;
    }

    private static void WriteStatus(Session db, int id, OrderStatusEnum status)
    {
        db.Run("""
            INSERT INTO "OrderStatuses" ("OrderId","StatusId","Date")
            VALUES (@id,(SELECT "Id" FROM "Statuses" WHERE "Value"=@value),clock_timestamp())
            """, new { id, value=(int)status });
    }

    public void Advance(int id, OrderStatusEnum expected, OrderStatusEnum next)
    {
        using var db = new Session(true);
        db.Scalar("""SELECT "Id" FROM "Orders" WHERE "Id"=@id FOR UPDATE""", new { id });
        int actual = db.Scalar("""
            SELECT s."Value" FROM "OrderStatuses" h JOIN "Statuses" s ON h."StatusId"=s."Id"
            WHERE h."OrderId"=@id ORDER BY h."Date" DESC,h."Id" DESC LIMIT 1
            """, new { id });
        if (actual != (int)expected) throw new InvalidOperationException("Обновите список заказов.");
        WriteStatus(db,id,next);
        db.Commit();
    }

    public OrderDto? GetOrder(int id) => Load(id,0).SingleOrDefault();
    public IEnumerable<OrderDto> GetOrdersByClientId(int clientId) => Load(0,clientId);
    public IEnumerable<OrderDto> GetAll() => Load(0,0);

    private sealed class Header
    {
        public int Id { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ClientId { get; set; }
        public string Login { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Address { get; set; } = "";
    }

    private static List<OrderDto> Load(int id, int client)
    {
        using var db = new Session();
        var rows = db.Query<Header>("""
            SELECT o."Id",o."TotalCost",o."CreatedAt",o."ClientId",c."Login",c."FirstName",c."LastName",c."Address"
            FROM "Orders" o JOIN "Clients" c ON o."ClientId"=c."Id"
            WHERE (@id=0 OR o."Id"=@id) AND (@client=0 OR o."ClientId"=@client)
            ORDER BY o."Id" DESC
            """, new { id,client },
            r => new Header { Id=r.GetInt32(0), TotalCost=r.GetDecimal(1), CreatedAt=r.GetDateTime(2), ClientId=r.GetInt32(3), Login=r.GetString(4), FirstName=r.GetString(5), LastName=r.GetString(6), Address=r.GetString(7) });
        if (rows.Count==0) return [];
        var args = new { ids = rows.Select(r=>r.Id).ToArray() };
        var lines = db.Query<OrderProductDto>("""
            SELECT op."Id",op."OrderId",op."ProductId",op."Price",op."Count",p."Name" AS "Name"
            FROM "OrderProducts" op JOIN "Products" p ON p."Id"=op."ProductId"
            WHERE op."OrderId"=ANY(@ids) ORDER BY op."Id"
            """, args,
            r => new OrderProductDto { Id=r.GetInt32(0), OrderId=r.GetInt32(1), ProductId=r.GetInt32(2), Price=r.GetDecimal(3), Count=r.GetInt32(4), Name=r.GetString(5) }).ToLookup(l=>l.OrderId);
        var history = db.Query<OrderStatusDto>("""
            SELECT h."Id",h."OrderId",h."StatusId",h."Date",s."Value" AS "Status"
            FROM "OrderStatuses" h JOIN "Statuses" s ON h."StatusId"=s."Id"
            WHERE h."OrderId"=ANY(@ids) ORDER BY h."Date",h."Id"
            """, args,
            r => new OrderStatusDto { Id=r.GetInt32(0), OrderId=r.GetInt32(1), StatusId=r.GetInt32(2), Date=r.GetDateTime(3), Status=(OrderStatusEnum)r.GetInt32(4) }).ToLookup(s=>s.OrderId);
        return rows.Select(r=>new OrderDto
        {
            Id=r.Id, TotalCost=r.TotalCost, CreatedAt=r.CreatedAt,
            Client=new() {Id=r.ClientId,Login=r.Login,FirstName=r.FirstName,LastName=r.LastName,Address=r.Address},
            Products=lines[r.Id], Status=history[r.Id]
        }).ToList();
    }
}
