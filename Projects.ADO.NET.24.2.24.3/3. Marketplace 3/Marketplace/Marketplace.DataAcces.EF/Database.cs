using Npgsql;
using Marketplace.DataAccess.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Marketplace.DataAcces.EF.DataContext;

namespace Marketplace.DataAcces.EF;

public static class Database
{
    public static void Initialize()
    {
        using var db = new MarketplaceContext();
        db.Database.Migrate();
        using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
        connection.Open();
        using var tx = connection.BeginTransaction();
        using var guard = new NpgsqlCommand("SELECT pg_advisory_xact_lock(242243)", connection, tx);
        guard.ExecuteNonQuery();
        foreach (var script in new[] { "demo.sql" })
        {
            using var stream = typeof(Database).Assembly.GetManifestResourceStream(script)
                ?? throw new InvalidOperationException("Не найден " + script);
            using var reader = new StreamReader(stream);
            using var command = new NpgsqlCommand(reader.ReadToEnd(), connection, tx);
            command.ExecuteNonQuery();
        }
        tx.Commit();
    }
}
