using System.Collections.Generic;
using TicTacToe.Business.Models;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.Common.Dtos;

namespace TicTacToe.BusinessProxy
{
    /// <summary>
    /// Тот же IGameSessionService, что в проекте 9: правила и база на сервере, клиент только показывает поле.
    /// </summary>
    public class GameSessionServiceProxy : IGameSessionService
    {
        private readonly ApiClient _api;

        public GameSessionServiceProxy(ApiClient api)
        {
            _api = api;
        }

        public GameDto GetCurrentGame(int userId) => _api.Get<GameDto>($"api/games/current/{userId}");

        public GameDto NewGame(int userId, GameMode mode) =>
            _api.Post<GameDto>("api/games/new", new { UserId = userId, Mode = mode });

        public GameDto MakeMove(int gameId, int row, int column) =>
            _api.Post<GameDto>($"api/games/{gameId}/move", new { Row = row, Column = column });

        public StatsDto GetStats(int userId) => _api.Get<StatsDto>($"api/games/stats/{userId}");

        public IEnumerable<StatsDto> GetAllStats() => _api.Get<List<StatsDto>>("api/games/stats");
    }
}
