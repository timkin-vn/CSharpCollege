namespace LightsOutGame.Common.BusinessDtos;

/// <summary>Состояние партии, которое сервер отдаёт клиенту.</summary>
public class GameStateDto
{
    /// <summary>Id партии.</summary>
    public int Id { get; set; }

    /// <summary>Id игрока.</summary>
    public int PlayerId { get; set; }

    /// <summary>Размер поля (4–7).</summary>
    public int Size { get; set; }

    /// <summary>0 — лёгкая, 1 — средняя, 2 — сложная.</summary>
    public int Difficulty { get; set; }

    /// <summary>Лампочки по строкам поля: '1' — горит, '0' — нет. Длина Size × Size.</summary>
    public string Lights { get; set; } = string.Empty;

    /// <summary>Сколько ходов сделано.</summary>
    public int MoveCount { get; set; }

    /// <summary>Сколько лампочек горит.</summary>
    public int LitCount { get; set; }

    /// <summary>Время партии в секундах.</summary>
    public int ElapsedSeconds { get; set; }

    /// <summary>Все лампочки погашены.</summary>
    public bool IsWon { get; set; }

    /// <summary>Сколько ходов минимум осталось до победы.</summary>
    public int MovesLeft { get; set; }

    /// <summary>Можно ли отменить ход.</summary>
    public bool CanUndo { get; set; }

    /// <summary>Когда партия последний раз менялась (UTC).</summary>
    public DateTime UpdatedAt { get; set; }

    public bool IsOn(int row, int column) => Lights[row * Size + column] == '1';
}
