using Npgsql;
using NpgsqlTypes;

namespace Marketplace.DataAccess.Infrastructure;

internal static class Db
{
    public static NpgsqlConnection Open()
    {
        var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
        connection.Open();
        return connection;
    }

    public static void AddParam(this NpgsqlCommand command, string name, NpgsqlDbType type, object? value)
    {
        command.Parameters.Add(new NpgsqlParameter(name, type) { Value = value ?? DBNull.Value });
    }

    public static string? GetStringOrNull(this NpgsqlDataReader reader, int index)
    {
        return reader.IsDBNull(index) ? null : reader.GetString(index);
    }
}
