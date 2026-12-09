using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TicTacToe.Business.Models;
using TicTacToe.BusinessProxy;

namespace TicTacToe.ClientUnitTests
{
    /// <summary>
    /// Проверяет, какие запросы прокси отправляет серверу и как разбирает ответы. Сервер не нужен.
    /// </summary>
    [TestClass]
    public class ProxyTests
    {
        private class FakeHandler : HttpMessageHandler
        {
            private readonly HttpStatusCode _status;
            private readonly string _response;

            public FakeHandler(HttpStatusCode status, string response)
            {
                _status = status;
                _response = response;
            }

            public HttpRequestMessage LastRequest { get; private set; }

            public string LastBody { get; private set; }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                LastBody = request.Content == null ? null : await request.Content.ReadAsStringAsync();
                var type = _status == HttpStatusCode.OK ? "application/json" : "text/plain";
                return new HttpResponseMessage(_status) { Content = new StringContent(_response, Encoding.UTF8, type) };
            }
        }

        private static ApiClient CreateApi(FakeHandler handler) =>
            new ApiClient(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5168/") });

        [TestMethod]
        public void Login_PostsNameAndReadsUser()
        {
            var handler = new FakeHandler(HttpStatusCode.OK, "{\"id\":7,\"name\":\"Дима\"}");
            var user = new UserServiceProxy(CreateApi(handler)).Login("Дима");

            Assert.AreEqual(HttpMethod.Post, handler.LastRequest.Method);
            Assert.AreEqual("/api/users/login", handler.LastRequest.RequestUri.AbsolutePath);
            StringAssert.Contains(handler.LastBody, "\"name\"");
            Assert.AreEqual(7, user.Id);
            Assert.AreEqual("Дима", user.Name);
        }

        [TestMethod]
        public void MakeMove_PostsCellAndReadsGame()
        {
            var handler = new FakeHandler(HttpStatusCode.OK,
                "{\"id\":3,\"userId\":7,\"board\":\"XXX-OO---\",\"currentPlayer\":2,\"mode\":0,\"result\":1,\"winningCells\":[0,1,2]}");
            var game = new GameSessionServiceProxy(CreateApi(handler)).MakeMove(3, 0, 2);

            Assert.AreEqual("/api/games/3/move", handler.LastRequest.RequestUri.AbsolutePath);
            StringAssert.Contains(handler.LastBody, "\"row\":0");
            StringAssert.Contains(handler.LastBody, "\"column\":2");
            Assert.AreEqual(GameResult.XWins, game.Result);
            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, game.WinningCells);
        }

        [TestMethod]
        public void BadRequest_BecomesArgumentExceptionWithServerText()
        {
            var handler = new FakeHandler(HttpStatusCode.BadRequest, "Введите имя игрока");
            var ex = Assert.ThrowsException<ArgumentException>(() => new UserServiceProxy(CreateApi(handler)).Login(""));
            Assert.AreEqual("Введите имя игрока", ex.Message);
        }

        [TestMethod]
        public void NoServer_GivesClearMessage()
        {
            // Порт 1 никто не слушает
            var api = new ApiClient("http://127.0.0.1:1/");
            var ex = Assert.ThrowsException<InvalidOperationException>(() => new UserServiceProxy(api).GetAll());
            StringAssert.Contains(ex.Message, "недоступен");
        }
    }
}
