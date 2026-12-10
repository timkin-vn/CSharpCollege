using System;
using System.Collections.Generic;
using System.Linq;
using TicTacToe.Business.Models;
using TicTacToe.Business.Services;
using TicTacToe.Common.Contracts.Repositories;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.Common.Dtos;

namespace TicTacToe.Services
{
    /// <summary>
    /// Правила берутся из GameService (как в проекте 7), а партии читаются и записываются через репозиторий.
    /// </summary>
    public class GameSessionService : IGameSessionService
    {
        public const GameMode DefaultMode = GameMode.ComputerEasy;

        private readonly IGameRepository _repository;
        private readonly GameService _rules = new GameService();

        public GameSessionService(IGameRepository repository)
        {
            _repository = repository;
        }

        public GameDto GetCurrentGame(int userId)
        {
            var game = _repository.GetUnfinished(userId);
            return game != null ? WithWinningCells(game) : CreateGame(userId, DefaultMode);
        }

        public GameDto NewGame(int userId, GameMode mode)
        {
            _repository.DeleteUnfinished(userId);
            return CreateGame(userId, mode);
        }

        public GameDto MakeMove(int gameId, int row, int column)
        {
            var game = _repository.GetById(gameId);
            if (game == null)
            {
                throw new ArgumentException($"Партия {gameId} не найдена");
            }

            var model = ToModel(game);
            if (_rules.MakeMove(model, row, column))
            {
                var updated = ToDto(model, game.Id, game.UserId);
                _repository.Update(updated);
                return updated;
            }

            // Ход невозможен (клетка занята или игра окончена): возвращаем партию без изменений
            return ToDto(model, game.Id, game.UserId);
        }

        public StatsDto GetStats(int userId) => _repository.GetStats(userId);

        public IEnumerable<StatsDto> GetAllStats() => _repository.GetAllStats();

        private GameDto CreateGame(int userId, GameMode mode)
        {
            var model = new GameModel();
            _rules.Initialize(model, mode);
            return _repository.Create(ToDto(model, 0, userId));
        }

        private GameDto WithWinningCells(GameDto game) => ToDto(ToModel(game), game.Id, game.UserId);

        private GameModel ToModel(GameDto game)
        {
            var model = new GameModel
            {
                Mode = game.Mode,
                CurrentPlayer = game.CurrentPlayer,
            };

            GameService.LoadBoardString(model, game.Board);
            _rules.UpdateResult(model);
            return model;
        }

        private static GameDto ToDto(GameModel model, int id, int userId)
        {
            return new GameDto
            {
                Id = id,
                UserId = userId,
                Board = GameService.ToBoardString(model),
                CurrentPlayer = model.CurrentPlayer,
                Mode = model.Mode,
                Result = model.Result,
                WinningCells = model.WinningCells.ToArray(),
            };
        }
    }
}
