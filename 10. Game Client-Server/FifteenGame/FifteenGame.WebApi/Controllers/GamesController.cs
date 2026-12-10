using FifteenGame.Business.Services;
using FifteenGame.Common.Contracts.Repositories;
using FifteenGame.Common.Dtos;
using FifteenGame.Common.BusinessDtos;
using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Infrastucture;
using Ninject;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace FifteenGame.WebApi.Controllers
{
    public class GamesController : ApiController
    {
        private const int MoveLimit = 250;
        private static readonly object GameLock = new object();

        private readonly IGameService _gameService = NinjectKernel.Instance.Get<IGameService>();

        [HttpGet]
        [Route("api/games/get-by-user-id/{userId}")]
        public GameReply GetByUserId(int userId)
        {
            lock (GameLock) return ToDto(_gameService.GetByUserId(userId));
        }

        [HttpGet]
        [Route("api/games/get-by-game-id/{gameId}")]
        public GameReply GetByGameId(int gameId)
        {
            lock (GameLock) return ToDto(GetGame(gameId));
        }

        [HttpPost]
        [Route("api/games/new/{userId}")]
        public GameReply NewGame(int userId)
        {
            lock (GameLock) return ToDto(((GameService)_gameService).NewGame(userId));
        }

        [HttpPost]
        [Route("api/games/make-move")]
        public GameReply MakeMove([FromBody] MakeMoveRequest request, int? expectedMoveCount = null)
        {
            MoveDirection direction;
            if (request == null || !Enum.TryParse(request.Direction, out direction)
                || direction == MoveDirection.None || !Enum.IsDefined(typeof(MoveDirection), direction))
                throw new HttpResponseException(HttpStatusCode.BadRequest);

            lock (GameLock)
            {
                var model = GetGame(request.GameId);
                if ((expectedMoveCount.HasValue && expectedMoveCount != model.MoveCount)
                    || IsFinished(model)
                    || !CanMove(model, direction))
                    return ToDto(model);
                return ToDto(_gameService.MakeMove(request.GameId, direction));
            }
        }

        private GameModel GetGame(int id)
        {
            var model = _gameService.GetByGameId(id);
            if (model == null) throw new HttpResponseException(HttpStatusCode.NotFound);
            return model;
        }

        private static bool CanMove(GameModel model, MoveDirection direction)
        {
            switch (direction)
            {
                case MoveDirection.Left: return model.FreeCellColumn < Constants.ColumnCount - 1;
                case MoveDirection.Right: return model.FreeCellColumn > 0;
                case MoveDirection.Up: return model.FreeCellRow < Constants.RowCount - 1;
                case MoveDirection.Down: return model.FreeCellRow > 0;
                default: return false;
            }
        }

        [HttpGet]
        [Route("api/games/is-over/{gameId}")]
        public BooleanReply IsOver(int gameId)
        {
            return new BooleanReply
            {
                IsTrue = IsFinished(gameId),
            };
        }

        private bool IsFinished(int id)
        {
            lock (GameLock)
            {
                var model = GetGame(id);
                return IsFinished(model);
            }
        }

        private bool IsFinished(GameModel model)
        {
            return model.MoveCount >= MoveLimit || GameClock.IsExpired(model.DeadlineUnixMilliseconds)
                || ((GameService)_gameService).IsGameOver(model);
        }

        [HttpDelete]
        [Route("api/games/remove/{gameId}")]
        public void Remove(int gameId)
        {
            lock (GameLock) _gameService.RemoveGame(gameId);
        }

        private GameReply ToDto(GameModel model)
        {
            if (model == null)
            {
                return null;
            }

            var dto = new GameReply
            {
                Id = model.Id,
                UserId = model.UserId,
                MoveCount = model.MoveCount,
                DeadlineUnixMilliseconds = model.DeadlineUnixMilliseconds,
                FreeCellColumn = model.FreeCellColumn,
                FreeCellRow = model.FreeCellRow,
                Cells = new int[Constants.RowCount * Constants.ColumnCount],
            };

            int cellIndex = 0;
            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    dto.Cells[cellIndex++] = model[row, column];
                }
            }

            return dto;
        }
    }
}
