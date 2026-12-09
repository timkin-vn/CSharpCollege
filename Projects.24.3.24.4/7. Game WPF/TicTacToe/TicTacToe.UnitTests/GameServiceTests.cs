using Microsoft.VisualStudio.TestTools.UnitTesting;
using TicTacToe.Business.Models;
using TicTacToe.Business.Services;

namespace TicTacToe.UnitTests
{
    [TestClass]
    public class GameServiceTests
    {
        private readonly GameService _service = new GameService();

        private GameModel NewGame(GameMode mode = GameMode.TwoPlayers)
        {
            var model = new GameModel();
            _service.Initialize(model, mode);
            return model;
        }

        [TestMethod]
        public void MovesAlternateBetweenPlayers()
        {
            var model = NewGame();

            Assert.IsTrue(_service.MakeMove(model, 0, 0));
            Assert.AreEqual(CellValue.X, model[0, 0]);
            Assert.AreEqual(CellValue.O, model.CurrentPlayer);

            Assert.IsTrue(_service.MakeMove(model, 1, 1));
            Assert.AreEqual(CellValue.O, model[1, 1]);
            Assert.AreEqual(CellValue.X, model.CurrentPlayer);
        }

        [TestMethod]
        public void OccupiedCellIsRejected()
        {
            var model = NewGame();
            _service.MakeMove(model, 0, 0);

            Assert.IsFalse(_service.MakeMove(model, 0, 0));
            Assert.AreEqual(CellValue.O, model.CurrentPlayer);
        }

        [TestMethod]
        public void RowWinIsDetected()
        {
            var model = NewGame();
            // X: 0,0  0,1  0,2   O: 1,0  1,1
            _service.MakeMove(model, 0, 0);
            _service.MakeMove(model, 1, 0);
            _service.MakeMove(model, 0, 1);
            _service.MakeMove(model, 1, 1);
            _service.MakeMove(model, 0, 2);

            Assert.AreEqual(GameResult.XWins, model.Result);
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, model.WinningCells);
            Assert.IsFalse(_service.MakeMove(model, 2, 2), "После победы ходить нельзя");
        }

        [TestMethod]
        public void DiagonalWinForOIsDetected()
        {
            var model = NewGame();
            GameService.LoadBoardString(model, "OX-XO-X--");
            model.CurrentPlayer = CellValue.O;

            _service.MakeMove(model, 2, 2);

            Assert.AreEqual(GameResult.OWins, model.Result);
            CollectionAssert.AreEquivalent(new[] { 0, 4, 8 }, model.WinningCells);
        }

        [TestMethod]
        public void FullBoardWithoutLineIsDraw()
        {
            var model = NewGame();
            GameService.LoadBoardString(model, "XOXXOOOX-");

            _service.MakeMove(model, 2, 2);

            Assert.AreEqual(GameResult.Draw, model.Result);
        }

        [TestMethod]
        public void BoardStringRoundTrips()
        {
            var model = NewGame();
            GameService.LoadBoardString(model, "X-O-X-O--");

            Assert.AreEqual("X-O-X-O--", GameService.ToBoardString(model));
        }

        [TestMethod]
        public void ComputerAnswersRightAfterPlayer()
        {
            var model = NewGame(GameMode.ComputerEasy);

            _service.MakeMove(model, 1, 1);

            Assert.AreEqual(2, GameService.ToBoardString(model).Replace("-", "").Length);
            Assert.AreEqual(CellValue.X, model.CurrentPlayer);
        }

        [TestMethod]
        public void EasyComputerBlocksWinningLine()
        {
            var model = NewGame(GameMode.ComputerEasy);
            GameService.LoadBoardString(model, "XX--O----");
            model.CurrentPlayer = CellValue.O;

            _service.MakeComputerMove(model);

            Assert.AreEqual(CellValue.O, model[0, 2]);
        }

        [TestMethod]
        public void HardComputerTakesWin()
        {
            var model = NewGame(GameMode.ComputerHard);
            GameService.LoadBoardString(model, "XX-OO-X--");
            model.CurrentPlayer = CellValue.O;

            _service.MakeComputerMove(model);

            Assert.AreEqual(GameResult.OWins, model.Result);
        }

        [TestMethod]
        public void HardComputerNeverLoses()
        {
            // Перебираем все партии, где человек ходит любыми способами: компьютер не должен проиграть ни одной
            int games = PlayAllGames(NewGame(GameMode.ComputerHard));
            Assert.IsTrue(games > 0);
        }

        private int PlayAllGames(GameModel model)
        {
            if (model.IsOver)
            {
                Assert.AreNotEqual(GameResult.XWins, model.Result, "Компьютер проиграл: " + GameService.ToBoardString(model));
                return 1;
            }

            int games = 0;
            var board = GameService.ToBoardString(model);
            for (int cell = 0; cell < 9; cell++)
            {
                if (board[cell] != '-')
                {
                    continue;
                }

                var copy = NewGame(GameMode.ComputerHard);
                GameService.LoadBoardString(copy, board);
                _service.MakeMove(copy, cell / 3, cell % 3);
                games += PlayAllGames(copy);
            }

            return games;
        }
    }
}
