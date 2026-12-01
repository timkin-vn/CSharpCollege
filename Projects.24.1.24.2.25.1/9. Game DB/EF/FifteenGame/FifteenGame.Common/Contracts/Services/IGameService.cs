using FifteenGame.Common.BusinessModels;

namespace FifteenGame.Common.Contracts.Services
{
    public interface IGameService
    {
        GameModel GetByGameId(int gameId);

        GameModel GetByUserId(int userId);

        GameModel StartNewGame(int userId);

        bool? IsGameOver(int gameId);

        GameModel MakeMove(int gameId, int row, int column, int cellValue);

        void RemoveGame(int gameId);
    }
}
