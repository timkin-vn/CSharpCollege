namespace LightsOutGame.Common.Dtos;

/// <summary>Игрок, как он хранится в базе.</summary>
public class PlayerDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
