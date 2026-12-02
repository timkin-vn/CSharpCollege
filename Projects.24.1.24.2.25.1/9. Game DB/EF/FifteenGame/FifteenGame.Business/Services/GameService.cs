using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Repositories;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Dtos;
using System.Linq;

namespace FifteenGame.Business.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _repository;

        private static readonly int[][] WinLines =
        {
            new[] { 0, 1, 2 },
            new[] { 3, 4, 5 },
            new[] { 6, 7, 8 },
            new[] { 0, 3, 6 },
            new[] { 1, 4, 7 },
            new[] { 2, 5, 8 },
            new[] { 0, 4, 8 },
            new[] { 2, 4, 6 }
        };

        public GameService(IGameRepository repository)
        {
            _repository = repository;
        }

        public GameModel GetByGameId(int gameId)
        {
            var dto = _repository.GetByGameId(gameId);
            return FromDto(dto);
        }

        public GameModel GetByUserId(int userId)
        {
            var dtos = _repository.GetByUserId(userId);
            var dto = dtos.LastOrDefault();
            if (dto != null)
            {
                var existing = FromDto(dto);
                if (!IsGameOver(existing))
                {
                    return existing;
                }
            }

            return StartNewGame(userId);
        }

        public GameModel StartNewGame(int userId)
        {
            var game = new GameModel
            {
                UserId = userId,
                MoveCount = 0
            };

            var gameId = _repository.Save(ToDto(game));
            return GetByGameId(gameId);
        }

        public bool? IsGameOver(int gameId)
        {
            var dto = _repository.GetByGameId(gameId);
            if (dto == null)
            {
                return null;
            }

            return IsGameOver(FromDto(dto));
        }

        public bool IsGameOver(GameModel model)
        {
            foreach (var line in WinLines)
            {
                int a = model[line[0] / 3, line[0] % 3];
                int b = model[line[1] / 3, line[1] % 3];
                int c = model[line[2] / 3, line[2] % 3];

                if (a != Constants.FreeCellValue && a == b && a == c)
                {
                    return true;
                }
            }

            for (int r = 0; r < Constants.RowCount; r++)
            {
                for (int c = 0; c < Constants.ColumnCount; c++)
                {
                    if (model[r, c] == Constants.FreeCellValue)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public GameModel MakeMove(int gameId, int row, int column, int cellValue)
        {
            var dto = _repository.GetByGameId(gameId);
            if (dto == null) return null;

            var model = FromDto(dto);
            if (row < 0 || row >= Constants.RowCount || column < 0 || column >= Constants.ColumnCount)
            {
                return model;
            }

            if (model[row, column] != Constants.FreeCellValue)
            {
                return model;
            }

            model[row, column] = cellValue;
            model.MoveCount++;

            _repository.Save(ToDto(model));
            return model;
        }

        public void RemoveGame(int gameId)
        {
            _repository.Remove(gameId);
        }

        private GameModel FromDto(GameDto dto)
        {
            if (dto == null) return null;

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
