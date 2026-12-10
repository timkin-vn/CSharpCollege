using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;

namespace LightsOutGame.Business.Services;

public class PlayerService(IPlayerRepository repository)
{
    public const int MaxNameLength = 50;

    /// <summary>Находит игрока по имени, а если такого нет — создаёт.</summary>
    public PlayerDto Login(string name)
    {
        name = (name ?? string.Empty).Trim();
        if (name.Length == 0)
        {
            throw new ArgumentException("Введите имя игрока.", nameof(name));
        }

        if (name.Length > MaxNameLength)
        {
            throw new ArgumentException($"Имя не длиннее {MaxNameLength} символов.", nameof(name));
        }

        var player = repository.GetByName(name);
        if (player != null)
        {
            return player;
        }

        player = new PlayerDto { Name = name, CreatedAt = DateTime.UtcNow };
        player.Id = repository.Create(player);
        return player;
    }

    public IReadOnlyList<PlayerDto> GetAll() => repository.GetAll();

    public PlayerDto? GetById(int id) => repository.GetById(id);

    public bool Delete(int id) => repository.Delete(id);
}
