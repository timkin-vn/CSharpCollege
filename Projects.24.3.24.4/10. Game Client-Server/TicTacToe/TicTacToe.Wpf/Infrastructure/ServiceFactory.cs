using TicTacToe.BusinessProxy;
using TicTacToe.Common.Contracts.Services;

namespace TicTacToe.Wpf.Infrastructure
{
    /// <summary>
    /// В отличие от проекта 9, клиент не ходит в базу сам: сервисы — это прокси к серверу TicTacToe.WebApi.
    /// </summary>
    public static class ServiceFactory
    {
        public static string ConnectionDescription { get; private set; }

        public static (IUserService Users, IGameSessionService Games) Create()
        {
            var api = new ApiClient(AppSettings.Load().ServerUrl);
            ConnectionDescription = "Сервер " + api.ServerUrl;
            return (new UserServiceProxy(api), new GameSessionServiceProxy(api));
        }
    }
}
