using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Marketplace.DataAccess.Dapper.Infrastructure;

internal static class ConnectionStringFactory
{
    private static readonly Lazy<string> Main = new(ReadSettings);

    public static string GetConnectionString() =>
        AppContext.GetData("Marketplace.TestConnection") as string ?? Main.Value;

    private static string ReadSettings()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettingsdapper.json")
            .AddJsonFile("appsettingsdapper.local.json", optional: true)
            .Build();
        using var lifetime = config as IDisposable;
        var value = config.GetConnectionString("Main");
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("В appsettingsdapper.json отсутствует ConnectionStrings.Main.");
        var settings = new NpgsqlConnectionStringBuilder(value);
        if (string.IsNullOrWhiteSpace(settings.Database) || string.IsNullOrWhiteSpace(settings.Host))
            throw new InvalidOperationException("Укажите Host и Database в appsettingsdapper.json.");
        if (bool.TryParse(config["CreateDatabaseIfMissing"], out var create) && create &&
            settings.Host is "localhost" or "127.0.0.1" or "::1")
        {
            CreateIfMissing(settings);
        }
        return value;
    }

    private static void CreateIfMissing(NpgsqlConnectionStringBuilder settings)
    {
        using var target = new NpgsqlConnection(settings.ConnectionString);
        try
        {
            target.Open();
            return;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.InvalidCatalogName)
        {
            // Only a missing database warrants creation. Other errors go to the caller.
        }

        var admin = new NpgsqlConnectionStringBuilder(settings.ConnectionString)
            { Database = "postgres", Pooling = false };
        using var connection = new NpgsqlConnection(admin.ConnectionString);
        connection.Open();
        using var builder = new NpgsqlCommandBuilder();
        var name = builder.QuoteIdentifier(settings.Database!);
        using var create = new NpgsqlCommand("CREATE DATABASE " + name, connection);
        try { create.ExecuteNonQuery(); }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.DuplicateDatabase)
        {
            // Another instance created the database while we were connecting.
        }
    }
}
