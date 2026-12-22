namespace LightsOutGame.DataAccess.EF.Entities;

public class Player
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public List<Game> Games { get; set; } = [];
}
