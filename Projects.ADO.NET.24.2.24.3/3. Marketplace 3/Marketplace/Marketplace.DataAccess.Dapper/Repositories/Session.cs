using Npgsql;
using Marketplace.DataAccess.Dapper.Infrastructure;
using Dapper;

namespace Marketplace.DataAccess.Dapper.Repositories;

internal sealed class Session : IDisposable
{
    readonly NpgsqlConnection connection = new(ConnectionStringFactory.GetConnectionString());
    readonly NpgsqlTransaction? transaction;

    public Session(bool write = false)
    {
        connection.Open();
        if (write) transaction = connection.BeginTransaction();
    }

    public void Commit() => transaction!.Commit();

    public void Dispose()
    {
        transaction?.Dispose();
        connection.Dispose();
    }

    public void LockProduct(int id)
    {
        if (Scalar("""SELECT "Id" FROM "Products" WHERE "Id"=@id FOR UPDATE""", new { id }) == 0)
            throw new InvalidOperationException("Товар удалён. Обновите каталог.");
    }

    public void Stock(int id, int quantity, string reason) =>
        Run("""
            INSERT INTO "ProductCounts" ("ProductId","Count","Date","ChangeReason")
            VALUES (@id,@quantity,clock_timestamp(),@reason)
            """, new { id, quantity, reason });

    public void Price(int id, decimal price) =>
        Run("""
            INSERT INTO "ProductPrices" ("ProductId","Price","Date") VALUES (@id,@price,CURRENT_DATE)
            """, new { id, price });


    public int Scalar(string sql, object args) => connection.ExecuteScalar<int>(sql, args, transaction);

    public int Run(string sql, object args) => connection.Execute(sql, args, transaction);

    public List<T> Query<T>(string sql, object args) => connection.Query<T>(sql, args, transaction).ToList();
}
