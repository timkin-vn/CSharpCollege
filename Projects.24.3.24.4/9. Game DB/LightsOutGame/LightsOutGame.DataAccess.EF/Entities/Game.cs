namespace LightsOutGame.DataAccess.EF.Entities;

public class Game
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public Player? Player { get; set; }

    public int Size { get; set; }

    public int Difficulty { get; set; }

    public string Lights { get; set; } = string.Empty;

    public string History { get; set; } = string.Empty;

    public int MoveCount { get; set; }

    public int ElapsedSeconds { get; set; }

    public bool IsWon { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
