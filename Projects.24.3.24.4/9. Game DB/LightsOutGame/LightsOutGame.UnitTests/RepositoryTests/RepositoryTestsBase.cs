using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;

namespace LightsOutGame.UnitTests.RepositoryTests;

/// <summary>
/// Одинаковые проверки для ADO.NET и EF. Нужен запущенный PostgreSQL (localhost:5432, postgres/Qwerty123);
/// тесты работают в отдельных тестовых базах и без сервера помечаются как Inconclusive.
/// </summary>
public abstract class RepositoryTestsBase
{
    public const string ServerConnectionString = "Host=localhost;Port=5432;Username=postgres;Password=Qwerty123;Timeout=3";

    protected IPlayerRepository Players { get; set; } = null!;

    protected IGameRepository Games { get; set; } = null!;

    [TestMethod]
    public void Player_CreateFindDelete()
    {
        var name = "Тест " + Guid.NewGuid().ToString("N")[..8];
        var id = Players.Create(new PlayerDto { Name = name, CreatedAt = DateTime.UtcNow });

        Assert.IsTrue(id > 0);
        Assert.AreEqual(name, Players.GetById(id)!.Name);
        Assert.AreEqual(id, Players.GetByName(name.ToUpper())!.Id, "поиск по имени без учёта регистра");
        Assert.IsTrue(Players.GetAll().Any(p => p.Id == id));

        Assert.IsTrue(Players.Delete(id));
        Assert.IsNull(Players.GetById(id));
    }

    [TestMethod]
    public void Game_CreateUpdateRecordsAndCascadeDelete()
    {
        var playerId = Players.Create(new PlayerDto { Name = "Рекорд " + Guid.NewGuid().ToString("N")[..8], CreatedAt = DateTime.UtcNow });
        var game = new GameDto
        {
            PlayerId = playerId,
            Size = 4,
            Difficulty = 1,
            Lights = "1100100000000000",
            History = string.Empty,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        game.Id = Games.Create(game);
        Assert.AreEqual(1, Games.GetByPlayer(playerId, onlyUnfinished: true).Count);

        game.Lights = new string('0', 16);
        game.History = "0,0";
        game.MoveCount = 1;
        game.ElapsedSeconds = 1;
        game.IsWon = true;
        game.UpdatedAt = DateTime.UtcNow;
        Assert.IsTrue(Games.Update(game));

        var loaded = Games.GetById(game.Id)!;
        Assert.IsTrue(loaded.IsWon);
        Assert.AreEqual("0,0", loaded.History);
        Assert.AreEqual(0, Games.GetByPlayer(playerId, onlyUnfinished: true).Count);
        Assert.AreEqual(1, Games.GetByPlayer(playerId, onlyUnfinished: false).Count);

        // 1 ход за 1 секунду — лучший возможный результат на поле 4×4
        var record = Games.GetRecords(4, 1000).FirstOrDefault(r => r.GameId == game.Id);
        Assert.IsNotNull(record);
        Assert.IsTrue(Games.GetRecords(null, 1000).Any(r => r.GameId == game.Id));
        Assert.IsFalse(Games.GetRecords(5, 1000).Any(r => r.GameId == game.Id));

        // удаление игрока удаляет и его партии
        Players.Delete(playerId);
        Assert.IsNull(Games.GetById(game.Id));
    }

    protected static void RequireServer(Action prepare)
    {
        try
        {
            prepare();
        }
        catch (Exception ex) when (ex is Npgsql.NpgsqlException or System.Net.Sockets.SocketException or TimeoutException
                                       || ex.InnerException is Npgsql.NpgsqlException or System.Net.Sockets.SocketException)
        {
            Assert.Inconclusive("PostgreSQL недоступен: " + ex.Message);
        }
    }
}
