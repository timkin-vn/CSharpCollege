namespace LightsOutGame.Common.Dtos;

/// <summary>Партия, как она хранится в базе.</summary>
public class GameDto
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public int Size { get; set; }

    /// <summary>0 — лёгкая, 1 — средняя, 2 — сложная.</summary>
    public int Difficulty { get; set; }

    /// <summary>Лампочки по строкам поля: '1' — горит, '0' — нет.</summary>
    public string Lights { get; set; } = string.Empty;

    /// <summary>Сделанные ходы по порядку: "строка,столбец;строка,столбец".</summary>
    public string History { get; set; } = string.Empty;

    public int MoveCount { get; set; }

    /// <summary>Сколько секунд игрок провёл в партии.</summary>
    public int ElapsedSeconds { get; set; }

    public bool IsWon { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
