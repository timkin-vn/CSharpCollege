using LightsOutGame.Business.Models;
using LightsOutGame.Business.Services;

namespace LightsOutGame.UnitTests.ServiceTests;

[TestClass]
public class GameServiceTests
{
    [TestMethod]
    public void Press_TogglesCellAndItsNeighbours()
    {
        var game = new GameModel(5);
        game[4, 4] = true; // на пустом поле партия уже выиграна и ходы не принимаются
        var service = new GameService();

        service.Press(game, new CellPosition(0, 0));

        Assert.IsTrue(game[0, 0]);
        Assert.IsTrue(game[0, 1]);
        Assert.IsTrue(game[1, 0]);
        Assert.IsFalse(game[1, 1]);
        Assert.AreEqual(4, game.LitCount);
        Assert.AreEqual(1, game.MoveCount);
    }

    [TestMethod]
    public void Undo_RestoresBoard()
    {
        var service = new GameService(new Random(1));
        var game = service.NewGame(5, Difficulty.Normal);
        var before = game.CopyLights();

        service.Press(game, new CellPosition(2, 2));
        Assert.IsTrue(service.Undo(game));

        CollectionAssert.AreEqual(before, game.CopyLights());
        Assert.AreEqual(0, game.MoveCount);
        Assert.IsFalse(service.Undo(game));
    }

    [TestMethod]
    public void NewGame_IsNeverSolvedAndAlwaysSolvable()
    {
        var service = new GameService(new Random(7));

        for (var size = GameModel.MinSize; size <= GameModel.MaxSize; size++)
        {
            foreach (var difficulty in Enum.GetValues<Difficulty>())
            {
                for (var i = 0; i < 20; i++)
                {
                    var game = service.NewGame(size, difficulty);
                    Assert.IsFalse(game.IsWon);
                    Assert.IsNotNull(LightsOutSolver.Solve(game.CopyLights()));
                }
            }
        }
    }

    [TestMethod]
    public void FollowingHints_WinsInMinimalMoves()
    {
        var service = new GameService(new Random(3));

        for (var size = GameModel.MinSize; size <= GameModel.MaxSize; size++)
        {
            var game = service.NewGame(size, Difficulty.Hard);
            var minimum = service.GetMovesLeft(game);

            while (!game.IsWon)
            {
                var hint = service.GetHint(game);
                Assert.IsNotNull(hint);
                service.Press(game, hint.Value);
            }

            Assert.AreEqual(minimum, game.MoveCount);
            Assert.IsNotNull(game.FinishedAt);
        }
    }

    [TestMethod]
    public void Solver_ReturnsNullForUnsolvableBoard()
    {
        // на поле 5×5 одна горящая лампочка в углу не гасится никакой комбинацией нажатий
        var lights = new bool[5, 5];
        lights[0, 0] = true;

        Assert.IsNull(LightsOutSolver.Solve(lights));
    }

    [TestMethod]
    public void Press_AfterWin_IsIgnored()
    {
        var game = new GameModel(4);
        var service = new GameService();
        Assert.IsTrue(game.IsWon);

        Assert.IsFalse(service.Press(game, new CellPosition(1, 1)));
        Assert.AreEqual(0, game.MoveCount);
        Assert.AreEqual(0, game.LitCount);
    }
}
