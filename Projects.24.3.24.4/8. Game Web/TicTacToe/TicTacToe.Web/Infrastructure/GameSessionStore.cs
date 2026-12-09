using Microsoft.AspNetCore.Http;
using TicTacToe.Business.Models;
using TicTacToe.Business.Services;

namespace TicTacToe.Web.Infrastructure
{
    /// <summary>
    /// Сохраняет партию и счёт в сессии браузера.
    /// </summary>
    public class GameSessionStore
    {
        private const string BoardKey = "Board";
        private const string PlayerKey = "Player";
        private const string ModeKey = "Mode";
        private const string XWinsKey = "XWins";
        private const string OWinsKey = "OWins";
        private const string DrawsKey = "Draws";

        private readonly GameService _service;

        public GameSessionStore(GameService service)
        {
            _service = service;
        }

        public GameModel Load(ISession session)
        {
            var model = new GameModel();
            var board = session.GetString(BoardKey);
            if (board == null)
            {
                _service.Initialize(model, GameMode.ComputerEasy);
                return model;
            }

            GameService.LoadBoardString(model, board);
            model.CurrentPlayer = (CellValue)(session.GetInt32(PlayerKey) ?? (int)CellValue.X);
            model.Mode = (GameMode)(session.GetInt32(ModeKey) ?? (int)GameMode.ComputerEasy);
            _service.UpdateResult(model);
            return model;
        }

        public void Save(ISession session, GameModel model)
        {
            session.SetString(BoardKey, GameService.ToBoardString(model));
            session.SetInt32(PlayerKey, (int)model.CurrentPlayer);
            session.SetInt32(ModeKey, (int)model.Mode);
        }

        public (int XWins, int OWins, int Draws) LoadScore(ISession session) =>
            (session.GetInt32(XWinsKey) ?? 0, session.GetInt32(OWinsKey) ?? 0, session.GetInt32(DrawsKey) ?? 0);

        public void AddResult(ISession session, GameResult result)
        {
            var key = result == GameResult.XWins ? XWinsKey : result == GameResult.OWins ? OWinsKey : DrawsKey;
            session.SetInt32(key, (session.GetInt32(key) ?? 0) + 1);
        }

        public void ResetScore(ISession session)
        {
            session.Remove(XWinsKey);
            session.Remove(OWinsKey);
            session.Remove(DrawsKey);
        }
    }
}
