using Npgsql;

namespace TicTacToe.DataAccess
{
    /// <summary>
    /// Создаёт базу и таблицы, если их ещё нет. Существующие данные не трогает.
    /// </summary>
    public static class DatabaseInitializer
    {
        public static void EnsureCreated(string connectionString)
        {
            var builder = new NpgsqlConnectionStringBuilder(connectionString);
            var databaseName = builder.Database;

            // Базу создаём, подключившись к служебной базе postgres
            var serverBuilder = new NpgsqlConnectionStringBuilder(connectionString) { Database = "postgres" };
            using (var connection = new NpgsqlConnection(serverBuilder.ConnectionString))
            {
                connection.Open();

                using (var check = new NpgsqlCommand("SELECT 1 FROM pg_database WHERE datname = @name", connection))
                {
                    check.Parameters.AddWithValue("name", databaseName);
                    if (check.ExecuteScalar() == null)
                    {
                        // Имя базы нельзя передать параметром, поэтому экранируем кавычки вручную
                        var quotedName = "\"" + databaseName.Replace("\"", "\"\"") + "\"";
                        using (var create = new NpgsqlCommand("CREATE DATABASE " + quotedName, connection))
                        {
                            create.ExecuteNonQuery();
                        }
                    }
                }
            }

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                const string sql = @"
CREATE TABLE IF NOT EXISTS users (
    id         SERIAL PRIMARY KEY,
    name       VARCHAR(50) NOT NULL UNIQUE,
    created_at TIMESTAMP NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS games (
    id             SERIAL PRIMARY KEY,
    user_id        INTEGER NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    board          CHAR(9) NOT NULL DEFAULT '---------',
    current_player CHAR(1) NOT NULL DEFAULT 'X',
    mode           INTEGER NOT NULL DEFAULT 0,
    result         INTEGER NOT NULL DEFAULT 0,
    created_at     TIMESTAMP NOT NULL DEFAULT now(),
    finished_at    TIMESTAMP NULL
);

CREATE INDEX IF NOT EXISTS games_user_id_idx ON games (user_id);";

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
