using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Repositories;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            var dto = _repository.GetByGameId(gameId);
            return FromDto(dto);
        }

        public GameModel GetByUserId(int userId)
        {
            var dtos = _repository.GetByUserId(userId);
            var dto = dtos.LastOrDefault();
            if (dto != null)
            {
                return FromDto(dto);
            }

            var game = new GameModel
            {
                UserId = userId,
            };

            Shuffle(game);
            var gameId = _repository.Save(ToDto(game));

            return GetByGameId(gameId);
        }

        public void Initialize(GameModel model)
        {
            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    model[row, column] = row * Constants.ColumnCount + column + 1;
                }
            }

            model.FreeCellRow = -1;
            model.FreeCellColumn = -1;
        }

        public bool IsGameOver(int gameId)
        {
            var dto = _repository.GetByGameId(gameId);
            return IsGameOver(FromDto(dto));
        }

        public bool IsGameOver(GameModel model)
        {
            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    if (model[row, column] > 100)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public GameModel MakeMove(int gameId, MoveDirection direction)
        {
            var dto = _repository.GetByGameId(gameId);
            var model = FromDto(dto);

            MakeMove(model, direction);

            _repository.Save(ToDto(model));
            return model;
        }

        public bool MakeMove(GameModel model, MoveDirection direction)
        {
            int packed = (int)direction;
            int row = (packed >> 2) & 3;
            int column = packed & 3;

            ToggleLamp(model, row, column);
            model.MoveCount++;
            return true;
        }

        public void ToggleLamp(GameModel model, int row, int column)
        {
            ToggleSingle(model, row, column);
            ToggleSingle(model, row - 1, column);
            ToggleSingle(model, row + 1, column);
            ToggleSingle(model, row, column - 1);
            ToggleSingle(model, row, column + 1);
        }

        private void ToggleSingle(GameModel model, int row, int column)
        {
            if (row >= 0 && row < Constants.RowCount && column >= 0 && column < Constants.ColumnCount)
            {
                int baseVal = row * Constants.ColumnCount + column + 1;
                model[row, column] = model[row, column] > 100 ? baseVal : baseVal + 100;
            }
        }

        public void RemoveGame(int gameId)
        {
            _repository.Remove(gameId);
        }

        public void Shuffle(GameModel model)
        {
            Initialize(model);

            var rnd = new Random();
            for (int i = 0; i < 15; i++)
            {
                int r = rnd.Next(Constants.RowCount);
                int c = rnd.Next(Constants.ColumnCount);
                ToggleLamp(model, r, c);
            }

            if (IsGameOver(model))
            {
                ToggleLamp(model, 0, 0);
            }

            model.MoveCount = 0;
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
                FreeCellRow = -1,
                FreeCellColumn = -1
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
