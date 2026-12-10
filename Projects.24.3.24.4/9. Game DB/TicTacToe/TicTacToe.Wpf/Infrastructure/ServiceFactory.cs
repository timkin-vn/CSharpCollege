using TicTacToe.Common.Contracts.Services;
using TicTacToe.DataAccess;
using TicTacToe.DataAccess.Repositories;
using TicTacToe.Services;

namespace TicTacToe.Wpf.Infrastructure
{
    /// <summary>
    /// Создаёт сервисы, работающие напрямую с базой данных.
    /// </summary>
    public static class ServiceFactory
    {
        public static string ConnectionDescription { get; private set; }

        public static (IUserService Users, IGameSessionService Games) Create()
        {
            var connectionString = AppSettings.Load().ConnectionString;
            DatabaseInitializer.EnsureCreated(connectionString);

            var builder = new Npgsql.NpgsqlConnectionStringBuilder(connectionString);
            ConnectionDescription = $"База {builder.Database} на {builder.Host}:{builder.Port}";

            return (new UserService(new UserRepository(connectionString)),
                    new GameSessionService(new GameRepository(connectionString)));
        }
    }
}
