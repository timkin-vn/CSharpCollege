namespace LightsOutGame.Business.Models;

/// <summary>
/// Состояние партии Lights Out: квадратное поле лампочек, счётчик ходов и история нажатий.
/// </summary>
public class GameModel
{
    public const int MinSize = 4;

    public const int MaxSize = 7;

    private readonly bool[,] _lights;

    private readonly Stack<CellPosition> _history = new();

    public GameModel(int size)
    {
        if (size < MinSize || size > MaxSize)
        {
            throw new ArgumentOutOfRangeException(nameof(size), $"Размер поля должен быть от {MinSize} до {MaxSize}.");
        }

        Size = size;
        _lights = new bool[size, size];
    }

    /// <summary>Id партии в базе (0 — партия ещё не сохранена).</summary>
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public int Size { get; }

    public Difficulty Difficulty { get; set; }

    /// <summary>Сколько ходов сделано (отменённые ходы не считаются).</summary>
    public int MoveCount => _history.Count;

    public DateTime StartedAt { get; set; } = DateTime.Now;

    public DateTime? FinishedAt { get; set; }

    public bool IsWon => LitCount == 0;

    public int LitCount
    {
        get
        {
            var count = 0;
            foreach (var light in _lights)
            {
                if (light)
                {
                    count++;
                }
            }

            return count;
        }
    }

    public IReadOnlyCollection<CellPosition> History => _history;

    public bool this[int row, int column]
    {
        get => _lights[row, column];
        set => _lights[row, column] = value;
    }

    public bool IsInside(int row, int column) =>
        row >= 0 && row < Size && column >= 0 && column < Size;

    /// <summary>Переключает лампочку и её соседей сверху, снизу, слева и справа.</summary>
    public void Toggle(CellPosition cell)
    {
        foreach (var (dr, dc) in new[] { (0, 0), (-1, 0), (1, 0), (0, -1), (0, 1) })
        {
            var row = cell.Row + dr;
            var column = cell.Column + dc;
            if (IsInside(row, column))
            {
                _lights[row, column] = !_lights[row, column];
            }
        }
    }

    internal void PushHistory(CellPosition cell) => _history.Push(cell);

    internal bool TryPopHistory(out CellPosition cell) => _history.TryPop(out cell);

    internal void ClearHistory() => _history.Clear();

    public bool[,] CopyLights() => (bool[,])_lights.Clone();

    public GameSnapshot ToSnapshot()
    {
        var lights = new char[Size * Size];
        for (var row = 0; row < Size; row++)
        {
            for (var column = 0; column < Size; column++)
            {
                lights[row * Size + column] = _lights[row, column] ? '1' : '0';
            }
        }

        // стек перечисляется с последнего хода, а в снимке ходы идут по порядку
        return new GameSnapshot(Size, Difficulty, new string(lights), _history.Reverse().ToList(), StartedAt, FinishedAt);
    }

    public static GameModel FromSnapshot(GameSnapshot snapshot)
    {
        var game = new GameModel(snapshot.Size)
        {
            Difficulty = snapshot.Difficulty,
            StartedAt = snapshot.StartedAt,
            FinishedAt = snapshot.FinishedAt,
        };

        if (snapshot.Lights.Length != snapshot.Size * snapshot.Size)
        {
            throw new ArgumentException("Длина строки лампочек не совпадает с размером поля.", nameof(snapshot));
        }

        for (var i = 0; i < snapshot.Lights.Length; i++)
        {
            game._lights[i / snapshot.Size, i % snapshot.Size] = snapshot.Lights[i] == '1';
        }

        foreach (var cell in snapshot.History)
        {
            game._history.Push(cell);
        }

        return game;
    }
}
