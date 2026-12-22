using LightsOutGame.BusinessProxy;
using LightsOutGame.Common.BusinessDtos;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LightsOutGame.UnitTests.ApiTests;

/// <summary>
/// Клиент и сервер вместе: сервер запускается в памяти (WebApplicationFactory), клиентский прокси
/// ходит к нему по HTTP, данные пишутся в тестовую базу lightsout10_test.
/// Нужен запущенный PostgreSQL (localhost:5432, postgres/Qwerty123); без него тесты — Inconclusive.
/// </summary>
[TestClass]
public class ClientServerTests
{
    private const string ConnectionString =
        "Host=localhost;Port=5432;Database=lightsout10_test;Username=postgres;Password=Qwerty123;Timeout=3";

    private static WebApplicationFactory<Program>? _factory;

    private LightsOutServiceProxy _proxy = null!;

    [ClassInitialize]
    public static void StartServer(TestContext _)
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("ConnectionStrings:LightsOut", ConnectionString));

        try
        {
            _factory.CreateClient().Dispose();
        }
        catch (Exception ex) when (ex is Npgsql.NpgsqlException || ex.InnerException is Npgsql.NpgsqlException or System.Net.Sockets.SocketException)
        {
            _factory = null;
        }
    }

    [ClassCleanup]
    public static void StopServer() => _factory?.Dispose();

    [TestInitialize]
    public void Init()
    {
        if (_factory == null)
        {
            Assert.Inconclusive("PostgreSQL недоступен.");
        }

        _proxy = new LightsOutServiceProxy(_factory.CreateClient());
    }

    [TestMethod]
    public async Task Login_TwiceWithSameName_ReturnsSamePlayer()
    {
        var name = "Клиент " + Guid.NewGuid().ToString("N")[..6];

        var first = await _proxy.LoginAsync(name);
        var second = await _proxy.LoginAsync(name.ToUpper());

        Assert.AreEqual(first.Id, second.Id);
        Assert.IsTrue((await _proxy.GetPlayersAsync()).Any(p => p.Id == first.Id));
        Assert.IsTrue(await _proxy.DeletePlayerAsync(first.Id));
        Assert.IsNull(await _proxy.GetPlayerAsync(first.Id));
    }

    [TestMethod]
    public async Task FullGame_OverHttp_IsWonAndAppearsInRecords()
    {
        var player = await _proxy.LoginAsync("Игрок " + Guid.NewGuid().ToString("N")[..6]);
        var game = await _proxy.NewGameAsync(new NewGameRequest { PlayerId = player.Id, Size = 5, Difficulty = 2 });
        var minimum = game.MovesLeft;
        Assert.IsFalse(game.IsWon);
        Assert.AreEqual(25, game.Lights.Length);

        // ход и его отмена возвращают поле к исходному
        var pressed = await _proxy.PressAsync(game.Id, new PressRequest { Row = 0, Column = 0 });
        Assert.AreEqual(1, pressed!.MoveCount);
        var undone = await _proxy.UndoAsync(game.Id);
        Assert.AreEqual(game.Lights, undone!.Lights);

        while (!game.IsWon)
        {
            var hint = await _proxy.GetHintAsync(game.Id);
            Assert.IsNotNull(hint);
            game = (await _proxy.PressAsync(game.Id, new PressRequest { Row = hint.Row, Column = hint.Column }))!;
        }

        Assert.AreEqual(minimum, game.MoveCount);
        Assert.IsNull(await _proxy.GetHintAsync(game.Id), "у выигранной партии подсказки нет");
        Assert.AreEqual(0, (await _proxy.GetGamesAsync(player.Id, onlyUnfinished: true)).Count);
        Assert.IsTrue((await _proxy.GetRecordsAsync(5, 100)).Any(r => r.GameId == game.Id) ||
                      (await _proxy.GetRecordsAsync(5, 100)).Count == 100);

        await _proxy.DeletePlayerAsync(player.Id);
        Assert.IsNull(await _proxy.GetGameAsync(game.Id));
    }

    [TestMethod]
    public async Task BadRequests_BecomeArgumentExceptions()
    {
        var player = await _proxy.LoginAsync("Ошибки " + Guid.NewGuid().ToString("N")[..6]);

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _proxy.NewGameAsync(new NewGameRequest { PlayerId = player.Id, Size = 10 }));
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => _proxy.LoginAsync("   "));

        var game = await _proxy.NewGameAsync(new NewGameRequest { PlayerId = player.Id, Size = 4 });
        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _proxy.PressAsync(game.Id, new PressRequest { Row = 4, Column = 0 }));
        Assert.IsNull(await _proxy.PressAsync(int.MaxValue, new PressRequest()));

        await _proxy.DeletePlayerAsync(player.Id);
    }
}
