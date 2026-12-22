using Npgsql;

namespace LightsOutGame.DataAccess;

/// <summary>Создаёт базу данных и таблицы, если их ещё нет.</summary>
public static class DatabaseInitializer
{
    public static void EnsureCreated(string connectionString)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        var database = builder.Database ?? throw new ArgumentException("В строке подключения не указана база (Database=...).");

        // к серверу подключаемся через служебную базу postgres, чтобы создать нашу
        var serverBuilder = new NpgsqlConnectionStringBuilder(connectionString) { Database = "postgres", Pooling = false };
        using (var connection = new NpgsqlConnection(serverBuilder.ConnectionString))
        {
            connection.Open();

            using var exists = new NpgsqlCommand("SELECT 1 FROM pg_database WHERE datname = @name", connection);
            exists.Parameters.AddWithValue("name", database);
            if (exists.ExecuteScalar() == null)
            {
                // имя базы нельзя передать параметром, поэтому экранируем его как идентификатор
                using var create = new NpgsqlCommand($"CREATE DATABASE \"{database.Replace("\"", "\"\"")}\"", connection);
                create.ExecuteNonQuery();
            }
        }

        var script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Scripts", "CreateTables.sql"));
        using (var connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();
            using var command = new NpgsqlCommand(script, connection);
            command.ExecuteNonQuery();
        }
    }
}
