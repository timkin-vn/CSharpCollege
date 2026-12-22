using LightsOutGame.Business.Models;

namespace LightsOutGame.Business.Services;

/// <summary>Правила игры: новая партия, ход, отмена хода, подсказка.</summary>
public class GameService
{
    private readonly Random _random;

    public GameService()
        : this(new Random())
    {
    }

    public GameService(Random random)
    {
        _random = random;
    }

    /// <summary>
    /// Новая партия. Поле получается из погашенного случайными нажатиями,
    /// поэтому любую партию можно выиграть.
    /// </summary>
    public GameModel NewGame(int size, Difficulty difficulty)
    {
        var game = new GameModel(size) { Difficulty = difficulty };
        var cells = size * size;
        var presses = difficulty switch
        {
            Difficulty.Easy => Math.Max(3, size - 1),
            Difficulty.Normal => cells / 3,
            _ => cells * 2 / 3,
        };

        do
        {
            // разные клетки: повторное нажатие той же клетки отменило бы первое
            foreach (var index in Enumerable.Range(0, cells).OrderBy(_ => _random.Next()).Take(presses))
            {
                game.Toggle(new CellPosition(index / size, index % size));
            }
        }
        while (game.IsWon);

        game.StartedAt = DateTime.Now;
        return game;
    }

    /// <summary>Нажатие на клетку. Возвращает true, если этим ходом партия выиграна.</summary>
    public bool Press(GameModel game, CellPosition cell)
    {
        if (game.IsWon || !game.IsInside(cell.Row, cell.Column))
        {
            return false;
        }

        game.Toggle(cell);
        game.PushHistory(cell);

        if (game.IsWon)
        {
            game.FinishedAt = DateTime.Now;
            return true;
        }

        return false;
    }

    /// <summary>Отменяет последний ход. Возвращает false, если отменять нечего.</summary>
    public bool Undo(GameModel game)
    {
        if (game.IsWon || !game.TryPopHistory(out var cell))
        {
            return false;
        }

        game.Toggle(cell);
        return true;
    }

    /// <summary>Клетка, которую стоит нажать следующей (часть кратчайшего решения), или null.</summary>
    public CellPosition? GetHint(GameModel game)
    {
        if (game.IsWon)
        {
            return null;
        }

        var solution = LightsOutSolver.Solve(game.CopyLights());
        return solution is { Count: > 0 } ? solution[0] : null;
    }

    /// <summary>Сколько ходов минимум осталось до победы.</summary>
    public int GetMovesLeft(GameModel game) =>
        LightsOutSolver.Solve(game.CopyLights())?.Count ?? 0;
}
