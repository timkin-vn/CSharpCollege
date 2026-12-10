using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Repositories;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FifteenGame.Business.Services
{
    public class GameService : IGameService
    {
        private const int ScrambleMoveCount = 9;
        private readonly IGameRepository _repository;
        private readonly Random _random = new Random();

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
            var savedGame = _repository.GetByUserId(userId)
                .LastOrDefault(IsSignalGame);
            if (savedGame != null)
            {
                return FromDto(savedGame);
            }

            var model = new GameModel { UserId = userId };
            Initialize(model);
            return GetByGameId(_repository.Save(ToDto(model)));
        }

        public bool IsGameOver(int gameId)
        {
            var model = GetByGameId(gameId);
            return model == null || model.IsFinished;
        }

        public GameModel MakeMove(int gameId, int row, int column)
        {
            var model = GetByGameId(gameId);
            if (model == null)
            {
                return null;
            }

            if (MakeMove(model, row, column))
            {
                _repository.Save(ToDto(model));
            }

            return model;
        }

        public bool MakeMove(GameModel model, int row, int column)
        {
            if (model == null || model.IsFinished ||
                row < 0 || row >= Constants.RowCount ||
                column < 0 || column >= Constants.ColumnCount)
            {
                return false;
            }

            TogglePattern(model, row, column);
            model.MoveCount++;
            return true;
        }

        public void RemoveGame(int gameId)
        {
            _repository.Remove(gameId);
        }

        public void Initialize(GameModel model)
        {
            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    model[row, column] = Constants.DarkCellValue;
                }
            }

            var positions = new List<int>();
            for (int position = 0; position < Constants.RowCount * Constants.ColumnCount; position++)
            {
                positions.Add(position);
            }

            for (int index = 0; index < ScrambleMoveCount; index++)
            {
                int swapIndex = _random.Next(index, positions.Count);
                int position = positions[swapIndex];
                positions[swapIndex] = positions[index];
                positions[index] = position;
                TogglePattern(model, position / Constants.ColumnCount, position % Constants.ColumnCount);
            }

            if (model.IsWon)
            {
                TogglePattern(model, Constants.RowCount / 2, Constants.ColumnCount / 2);
            }

            model.MoveCount = 0;
        }

        public void Shuffle(GameModel model)
        {
            Initialize(model);
        }

        private static bool IsSignalGame(GameDto dto)
        {
            if (dto == null) return false;

            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    int value = dto.Cells[row, column];
                    if (value != Constants.DarkCellValue && value != Constants.LitCellValue)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static void TogglePattern(GameModel model, int row, int column)
        {
            model.Toggle(row, column);
            if (row > 0) model.Toggle(row - 1, column);
            if (row < Constants.RowCount - 1) model.Toggle(row + 1, column);
            if (column > 0) model.Toggle(row, column - 1);
            if (column < Constants.ColumnCount - 1) model.Toggle(row, column + 1);

            if (!Constants.IsRelayCell(row, column)) return;
            model.Toggle(row - 1, column - 1);
            model.Toggle(row - 1, column + 1);
            model.Toggle(row + 1, column - 1);
            model.Toggle(row + 1, column + 1);
        }

        private static GameModel FromDto(GameDto dto)
        {
            if (dto == null) return null;

            var model = new GameModel
            {
                Id = dto.Id,
                UserId = dto.UserId,
                MoveCount = dto.MoveCount,
            };

            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    model[row, column] = dto.Cells[row, column];
                }
            }

            return model;
        }

        private static GameDto ToDto(GameModel model)
        {
            var dto = new GameDto
            {
                Id = model.Id,
                UserId = model.UserId,
                MoveCount = model.MoveCount,
            };

            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    dto.Cells[row, column] = model[row, column];
                }
            }

            return dto;
        }
    }
}
