namespace LightsOutGame.Common.Dtos;

/// <summary>Строка таблицы рекордов: выигранная партия и имя игрока.</summary>
public class RecordDto
{
    public int GameId { get; set; }

    public string PlayerName { get; set; } = string.Empty;

    public int Size { get; set; }

    public int Difficulty { get; set; }

    public int MoveCount { get; set; }

    public int ElapsedSeconds { get; set; }

    public DateTime FinishedAt { get; set; }
}
