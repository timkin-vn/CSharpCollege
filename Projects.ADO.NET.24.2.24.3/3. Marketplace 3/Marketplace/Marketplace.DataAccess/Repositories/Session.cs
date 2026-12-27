using Npgsql;
using Marketplace.DataAccess.Infrastructure;

namespace Marketplace.DataAccess.Repositories;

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


    private NpgsqlCommand Command(string sql, object args)
    {
        var cmd = new NpgsqlCommand(sql, connection, transaction);
        foreach (var p in args.GetType().GetProperties())
            cmd.Parameters.AddWithValue(p.Name, p.GetValue(args) ?? DBNull.Value);
        return cmd;
    }

    public int Scalar(string sql, object args)
    {
        using var cmd = Command(sql, args);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int Run(string sql, object args)
    {
        using var cmd = Command(sql, args);
        return cmd.ExecuteNonQuery();
    }

    public List<T> Query<T>(string sql, object args, Func<NpgsqlDataReader,T> read)
    {
        using var cmd = Command(sql, args);
        using var reader = cmd.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read()) rows.Add(read(reader));
        return rows;
    }
}
