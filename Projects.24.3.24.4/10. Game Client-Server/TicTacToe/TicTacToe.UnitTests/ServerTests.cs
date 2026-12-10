using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using TicTacToe.Business.Models;
using TicTacToe.Common.Dtos;

namespace TicTacToe.UnitTests
{
    /// <summary>
    /// Запускает сервер прямо в тесте и проверяет API с отдельной тестовой базой.
    /// </summary>
    [TestClass]
    public class ServerTests
    {
        private const string TestConnectionString =
            "Host=localhost;Port=5432;Database=TicTacToe.ServerTests.24.3.24.4;Username=postgres;Password=Qwerty123";

        private static WebApplicationFactory<Program> _factory;
        private static HttpClient _client;

        [ClassInitialize]
        public static void Start(TestContext context)
        {
            _factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder => builder.UseSetting("ConnectionStrings:TicTacToe", TestConnectionString));
            _client = _factory.CreateClient();
        }

        [ClassCleanup]
        public static void Stop()
        {
            _client?.Dispose();
            _factory?.Dispose();
        }

        private static UserDto Login(string name)
        {
            var response = _client.PostAsJsonAsync("api/users/login", new { Name = name }).Result;
            response.EnsureSuccessStatusCode();
            return response.Content.ReadFromJsonAsync<UserDto>().Result;
        }

        private static GameDto Post(string path, object body) =>
            _client.PostAsJsonAsync(path, body).Result.Content.ReadFromJsonAsync<GameDto>().Result;

        private static string UniqueName() => "test_" + Guid.NewGuid().ToString("N").Substring(0, 10);

        [TestMethod]
        public void HomePage_ShowsStatsTable()
        {
            Login(UniqueName());
            var html = _client.GetStringAsync("/").Result;
            StringAssert.Contains(html, "<table>");
            StringAssert.Contains(html, "test_");
        }

        [TestMethod]
        public void EmptyName_Returns400WithText()
        {
            var response = _client.PostAsJsonAsync("api/users/login", new { Name = "  " }).Result;
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.AreEqual("Введите имя игрока", response.Content.ReadAsStringAsync().Result);
        }

        [TestMethod]
        public void FullGame_IsSavedAndCounted()
        {
            var user = Login(UniqueName());
            var game = Post("api/games/new", new { UserId = user.Id, Mode = GameMode.TwoPlayers });

            foreach (var c in new[] { 0, 3, 1, 4, 2 })
            {
                game = Post($"api/games/{game.Id}/move", new { Row = c / 3, Column = c % 3 });
            }

            Assert.AreEqual(GameResult.XWins, game.Result);
            Assert.AreEqual("XXXOO----", game.Board);

            var stats = _client.GetFromJsonAsync<StatsDto>($"api/games/stats/{user.Id}").Result;
            Assert.AreEqual(1, stats.XWins);
            Assert.AreEqual(1, stats.Total);
        }

        [TestMethod]
        public void UnfinishedGame_IsReturnedAsCurrent()
        {
            var user = Login(UniqueName());
            var game = Post("api/games/new", new { UserId = user.Id, Mode = GameMode.ComputerHard });
            game = Post($"api/games/{game.Id}/move", new { Row = 1, Column = 1 });

            var current = _client.GetFromJsonAsync<GameDto>($"api/games/current/{user.Id}").Result;
            Assert.AreEqual(game.Id, current.Id);
            Assert.AreEqual(game.Board, current.Board);
            Assert.AreEqual(2, current.Board.Replace("-", "").Length);
        }
    }
}
