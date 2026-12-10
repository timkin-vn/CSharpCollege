using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TicTacToe.Business.Models;
using TicTacToe.DataAccess;
using TicTacToe.DataAccess.Repositories;
using TicTacToe.Services;

namespace TicTacToe.UnitTests
{
    /// <summary>
    /// Проверки с настоящей базой PostgreSQL (база создаётся автоматически).
    /// </summary>
    [TestClass]
    public class GameSessionServiceTests
    {
        private const string ConnectionString =
            "Host=localhost;Port=5432;Database=TicTacToe.Dev.24.3.24.4;Username=postgres;Password=Qwerty123";

        private UserService _users;
        private GameSessionService _games;

        [TestInitialize]
        public void Setup()
        {
            DatabaseInitializer.EnsureCreated(ConnectionString);
            _users = new UserService(new UserRepository(ConnectionString));
            _games = new GameSessionService(new GameRepository(ConnectionString));
        }

        private string UniqueName() => "test_" + Guid.NewGuid().ToString("N").Substring(0, 10);

        [TestMethod]
        public void Login_SameName_ReturnsSameUser()
        {
            var name = UniqueName();
            Assert.AreEqual(_users.Login(name).Id, _users.Login("  " + name + " ").Id);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Login_EmptyName_Throws()
        {
            _users.Login("   ");
        }

        [TestMethod]
        public void UnfinishedGame_IsRestored()
        {
            var user = _users.Login(UniqueName());
            var game = _games.NewGame(user.Id, GameMode.TwoPlayers);
            _games.MakeMove(game.Id, 1, 1);

            var restored = _games.GetCurrentGame(user.Id);
            Assert.AreEqual(game.Id, restored.Id);
            Assert.AreEqual("----X----", restored.Board);
            Assert.AreEqual(CellValue.O, restored.CurrentPlayer);
        }

        [TestMethod]
        public void FinishedGame_CountsInStats()
        {
            var user = _users.Login(UniqueName());
            var game = _games.NewGame(user.Id, GameMode.TwoPlayers);
            // X: 0,1,2; O: 3,4
            int[] cells = { 0, 3, 1, 4, 2 };
            foreach (var c in cells)
            {
                game = _games.MakeMove(game.Id, c / 3, c % 3);
            }

            Assert.AreEqual(GameResult.XWins, game.Result);
            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, game.WinningCells);

            var stats = _games.GetStats(user.Id);
            Assert.AreEqual(1, stats.XWins);
            Assert.AreEqual(0, stats.OWins);

            // Законченная партия не продолжается: начинается новая
            Assert.AreNotEqual(game.Id, _games.GetCurrentGame(user.Id).Id);
        }

        [TestMethod]
        public void VsComputer_ComputerAnswersInSameCall()
        {
            var user = _users.Login(UniqueName());
            var game = _games.NewGame(user.Id, GameMode.ComputerHard);
            game = _games.MakeMove(game.Id, 0, 0);

            Assert.AreEqual(2, game.Board.Replace("-", "").Length);
            Assert.AreEqual(CellValue.X, game.CurrentPlayer);
        }
    }
}
