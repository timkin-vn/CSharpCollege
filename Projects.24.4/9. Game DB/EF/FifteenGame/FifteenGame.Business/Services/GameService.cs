using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Repositories;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Dtos;
using System;
using System.Linq;

namespace FifteenGame.Business.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _repository;

        public GameService(IGameRepository repository)
        {
            _repository = repository;
        }

        public GameModel GetByGameId(int gameId)
        {
            return FromDto(_repository.GetByGameId(gameId));
        }

        public GameModel GetByUserId(int userId)
        {
            var game = FromDto(_repository.GetByUserId(userId).LastOrDefault());
            if (game == null || !HasMemoryMatchState(game))
            {
                game = new GameModel { UserId = userId };
                Initialize(game);
                game.Id = _repository.Save(ToDto(game));
            }

            return game;
        }

        public void Initialize(GameModel model)
        {
            var cards = Enumerable.Range(1, 8)
                .SelectMany(value => new[] { value, value })
                .ToList();
            var random = new Random();

            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int value = cards[i];
                cards[i] = cards[j];
                cards[j] = value;
            }

            for (int i = 0; i < cards.Count; i++)
            {
                model[i / Constants.ColumnCount, i % Constants.ColumnCount] = cards[i];
            }

            model.MoveCount = 0;
        }

        public bool IsGameOver(int gameId)
        {
            return IsGameOver(GetByGameId(gameId));
        }

        public bool IsGameOver(GameModel model)
        {
            if (model == null)
            {
                return false;
            }

            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    if (model[row, column] < 100)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public GameModel MakeMove(int gameId, MoveDirection direction)
        {
            var model = GetByGameId(gameId);
            if (model != null && MakeMove(model, direction))
            {
                _repository.Save(ToDto(model));
            }

            return model;
        }

        public bool MakeMove(GameModel model, MoveDirection direction)
        {
            int cardIndex = (int)direction - 1;
            if (model == null || cardIndex < 0 || cardIndex >= Constants.RowCount * Constants.ColumnCount)
            {
                return false;
            }

            int row = cardIndex / Constants.ColumnCount;
            int column = cardIndex % Constants.ColumnCount;
            int selected = model[row, column];
            if (selected <= 0 || selected >= 100)
            {
                return false;
            }

            int previousRow = -1;
            int previousColumn = -1;
            for (int currentRow = 0; currentRow < Constants.RowCount; currentRow++)
            {
                for (int currentColumn = 0; currentColumn < Constants.ColumnCount; currentColumn++)
                {
                    if (model[currentRow, currentColumn] < 0)
                    {
                        previousRow = currentRow;
                        previousColumn = currentColumn;
                    }
                }
            }

            if (previousRow >= 0)
            {
                model.MoveCount++;
                int previousValue = -model[previousRow, previousColumn];
                if (previousValue == selected)
                {
                    model[previousRow, previousColumn] = 100 + previousValue;
                    model[row, column] = 100 + selected;
                }
                else
                {
                    model[previousRow, previousColumn] = previousValue;
                    model[row, column] = -selected;
                }

                return true;
            }

            model[row, column] = -selected;
            return true;
        }

        public void RemoveGame(int gameId)
        {
            _repository.Remove(gameId);
        }

        private bool HasMemoryMatchState(GameModel model)
        {
            if (model == null)
            {
                return false;
            }

            var values = Enumerable.Range(0, Constants.RowCount)
                .SelectMany(row => Enumerable.Range(0, Constants.ColumnCount)
                    .Select(column => Math.Abs(model[row, column]) % 100));
            return values.All(value => value >= 1 && value <= 8);
        }

        private GameModel FromDto(GameDto dto)
        {
            if (dto == null)
            {
                return null;
            }

            var result = new GameModel
            {
                Id = dto.Id,
                UserId = dto.UserId,
                MoveCount = dto.MoveCount,
            };

            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    result[row, column] = dto.Cells[row, column];
                }
            }

            return result;
        }

        private GameDto ToDto(GameModel model)
        {
            var result = new GameDto
            {
                Id = model.Id,
                UserId = model.UserId,
                MoveCount = model.MoveCount,
            };

            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    result.Cells[row, column] = model[row, column];
                }
            }

            return result;
        }
    }
}
