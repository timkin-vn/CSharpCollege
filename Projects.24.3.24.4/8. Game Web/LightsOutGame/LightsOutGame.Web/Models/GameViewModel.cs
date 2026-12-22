using LightsOutGame.Business.Models;
using LightsOutGame.Web.Infrastructure;

namespace LightsOutGame.Web.Models;

public class GameViewModel
{
    /// <summary>Поле всегда 5×5.</summary>
    public const int BoardSize = 5;

    public required int Size { get; init; }

    public required Difficulty Difficulty { get; init; }

    /// <summary>Лампочки по строкам: Lights[row][column].</summary>
    public required bool[][] Lights { get; init; }

    public required int MoveCount { get; init; }

    public required int LitCount { get; init; }

    public required bool IsWon { get; init; }

    public required long StartedAtUnixMs { get; init; }

    public required int ElapsedSeconds { get; init; }

    public required int MovesLeft { get; init; }

    public CellPosition? Hint { get; init; }

    public required IReadOnlyList<RecordModel> Records { get; init; }

    public static string DifficultyTitle(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => "Лёгкая",
        Difficulty.Normal => "Средняя",
        _ => "Сложная",
    };

    public static string Moves(int count)
    {
        var lastTwo = count % 100;
        var last = count % 10;
        var word = lastTwo is >= 11 and <= 14 ? "ходов"
            : last == 1 ? "ход"
            : last is >= 2 and <= 4 ? "хода"
            : "ходов";
        return $"{count} {word}";
    }
}
