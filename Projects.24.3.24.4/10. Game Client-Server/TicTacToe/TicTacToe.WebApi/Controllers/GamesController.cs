using Microsoft.AspNetCore.Mvc;
using TicTacToe.Business.Models;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.Common.Dtos;

namespace TicTacToe.WebApi.Controllers
{
    /// <summary>
    /// Партии и статистика.
    /// Поле board: 9 символов по строкам, X, O или '-'.
    /// Числа в ответах: currentPlayer 1 = X, 2 = O; mode 0 = два игрока, 1 = компьютер (лёгкий), 2 = компьютер (сложный);
    /// result 0 = идёт игра, 1 = победили X, 2 = победили O, 3 = ничья.
    /// </summary>
    [ApiController]
    [Route("api/games")]
    [Produces("application/json")]
    public class GamesController : ControllerBase
    {
        private readonly IGameSessionService _games;

        public GamesController(IGameSessionService games)
        {
            _games = games;
        }

        public class NewGameRequest
        {
            /// <summary>
            /// Id игрока из api/users/login.
            /// </summary>
            /// <example>1</example>
            public int UserId { get; set; }

            /// <summary>
            /// 0 = два игрока, 1 = компьютер (лёгкий), 2 = компьютер (сложный).
            /// </summary>
            /// <example>1</example>
            public GameMode Mode { get; set; }
        }

        public class MoveRequest
        {
            /// <summary>
            /// Строка, от 0 до 2.
            /// </summary>
            /// <example>1</example>
            public int Row { get; set; }

            /// <summary>
            /// Столбец, от 0 до 2.
            /// </summary>
            /// <example>1</example>
            public int Column { get; set; }
        }

        /// <summary>
        /// Текущая партия игрока: незаконченная из базы или новая.
        /// </summary>
        /// <param name="userId">Id игрока.</param>
        [HttpGet("current/{userId}")]
        public GameDto GetCurrent(int userId) => _games.GetCurrentGame(userId);

        /// <summary>
        /// Начать новую партию (незаконченная старая удаляется).
        /// </summary>
        [HttpPost("new")]
        public GameDto New(NewGameRequest request) => _games.NewGame(request.UserId, request.Mode);

        /// <summary>
        /// Сделать ход. При игре с компьютером ответ уже содержит и его ход.
        /// </summary>
        /// <param name="id">Id партии.</param>
        /// <param name="request">Клетка хода.</param>
        /// <response code="200">Партия после хода (если клетка занята, без изменений).</response>
        /// <response code="400">Партия не найдена.</response>
        [HttpPost("{id}/move")]
        [ProducesResponseType(typeof(GameDto), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public GameDto Move(int id, MoveRequest request) => _games.MakeMove(id, request.Row, request.Column);

        /// <summary>
        /// Статистика игрока по законченным партиям.
        /// </summary>
        /// <param name="userId">Id игрока.</param>
        [HttpGet("stats/{userId}")]
        public StatsDto GetStats(int userId) => _games.GetStats(userId);

        /// <summary>
        /// Статистика всех игроков.
        /// </summary>
        [HttpGet("stats")]
        public IEnumerable<StatsDto> GetAllStats() => _games.GetAllStats();
    }
}
