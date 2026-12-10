using System.Collections.Generic;
using TicTacToe.Business.Models;
using TicTacToe.Common.Dtos;

namespace TicTacToe.Common.Contracts.Services
{
    /// <summary>
    /// Игра с сохранением в базе: каждая партия и каждый ход записываются.
    /// </summary>
    public interface IGameSessionService
    {
        /// <summary>
        /// Незаконченная партия игрока (продолжить с того же места) или новая.
        /// </summary>
        GameDto GetCurrentGame(int userId);

        GameDto NewGame(int userId, GameMode mode);

        /// <summary>
        /// Ход игрока; против компьютера в ответе уже есть и ход компьютера.
        /// </summary>
        GameDto MakeMove(int gameId, int row, int column);

        StatsDto GetStats(int userId);

        IEnumerable<StatsDto> GetAllStats();
    }
}
