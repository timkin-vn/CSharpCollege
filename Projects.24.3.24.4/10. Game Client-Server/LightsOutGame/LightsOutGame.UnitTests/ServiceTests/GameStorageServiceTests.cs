using LightsOutGame.Business.Models;
using LightsOutGame.Business.Services;
using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;

namespace LightsOutGame.UnitTests.ServiceTests;

/// <summary>Сохранение партии без базы: репозиторий в памяти.</summary>
[TestClass]
public class GameStorageServiceTests
{
    [TestMethod]
    public void SavedGame_LoadsBackWithBoardAndHistory()
    {
        var repository = new InMemoryGameRepository();
        var storage = new GameStorageService(new GameService(new Random(5)), repository);

        var game = storage.Start(playerId: 1, size: 6, Difficulty.Normal);
        storage.Press(game, new CellPosition(1, 2));
        storage.Press(game, new CellPosition(3, 4));

        var loaded = storage.Load(game.Id)!;

        CollectionAssert.AreEqual(game.CopyLights(), loaded.CopyLights());
        Assert.AreEqual(2, loaded.MoveCount);
        Assert.AreEqual(Difficulty.Normal, loaded.Difficulty);

        // отмена в загруженной партии отменяет последний сохранённый ход
        Assert.IsTrue(storage.Undo(loaded));
        Assert.AreEqual(1, repository.GetById(game.Id)!.MoveCount);
        Assert.AreEqual("1,2", repository.GetById(game.Id)!.History);
    }

    [TestMethod]
    public void WonGame_IsMarkedAndLeavesUnfinishedList()
    {
        var repository = new InMemoryGameRepository();
        var storage = new GameStorageService(new GameService(new Random(9)), repository);
        var game = storage.Start(1, 4, Difficulty.Easy);
        Assert.AreEqual(1, storage.GetUnfinished(1).Count);

        while (!game.IsWon)
        {
            storage.Press(game, storage.GetHint(game)!.Value);
        }

        Assert.IsTrue(repository.GetById(game.Id)!.IsWon);
        Assert.AreEqual(0, storage.GetUnfinished(1).Count);
    }

    private sealed class InMemoryGameRepository : IGameRepository
    {
        private readonly Dictionary<int, GameDto> _games = [];

        public GameDto? GetById(int id) => _games.TryGetValue(id, out var g) ? Clone(g) : null;

        public IReadOnlyList<GameDto> GetByPlayer(int playerId, bool onlyUnfinished) =>
            _games.Values.Where(g => g.PlayerId == playerId && (!onlyUnfinished || !g.IsWon)).Select(Clone).ToList();

        public int Create(GameDto game)
        {
            var id = _games.Count + 1;
            _games[id] = Clone(game);
            _games[id].Id = id;
            return id;
        }

        public bool Update(GameDto game)
        {
            if (!_games.ContainsKey(game.Id))
            {
                return false;
            }

            _games[game.Id] = Clone(game);
            return true;
        }

        public bool Delete(int id) => _games.Remove(id);

        public IReadOnlyList<RecordDto> GetRecords(int? size, int count) => [];

        private static GameDto Clone(GameDto g) => (GameDto)typeof(GameDto)
            .GetMethod("MemberwiseClone", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(g, null)!;
    }
}
