namespace LightsOutGame.Wpf.Infrastructure;

public static class RussianPlural
{
    /// <summary>«1 ход», «3 хода», «5 ходов».</summary>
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
