using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;
using LightsOutGame.DataAccess.EF.DataContext;
using LightsOutGame.DataAccess.EF.Entities;

namespace LightsOutGame.DataAccess.EF.Repositories;

/// <summary>Игроки через Entity Framework Core. На каждую операцию — свой короткий контекст.</summary>
public class PlayerRepositoryEF(Func<LightsOutDataContext> createContext) : IPlayerRepository
{
    public IReadOnlyList<PlayerDto> GetAll()
    {
        using var context = createContext();
        return context.Players.OrderBy(p => p.Name).Select(ToDto).ToList();
    }

    public PlayerDto? GetById(int id)
    {
        using var context = createContext();
        var player = context.Players.Find(id);
        return player == null ? null : ToDto(player);
    }

    public PlayerDto? GetByName(string name)
    {
        using var context = createContext();
        var lower = name.ToLower();
        var player = context.Players.FirstOrDefault(p => p.Name.ToLower() == lower);
        return player == null ? null : ToDto(player);
    }

    public int Create(PlayerDto player)
    {
        using var context = createContext();
        var entity = new Player
        {
            Name = player.Name,
            CreatedAt = ToUtc(player.CreatedAt),
        };
        context.Players.Add(entity);
        context.SaveChanges();
        return entity.Id;
    }

    public bool Delete(int id)
    {
        using var context = createContext();
        var player = context.Players.Find(id);
        if (player == null)
        {
            return false;
        }

        context.Players.Remove(player);
        context.SaveChanges();
        return true;
    }

    private static PlayerDto ToDto(Player player) => new()
    {
        Id = player.Id,
        Name = player.Name,
        CreatedAt = player.CreatedAt,
    };

    internal static DateTime ToUtc(DateTime value) =>
        value.Kind == DateTimeKind.Utc ? value : (value == default ? DateTime.UtcNow : value.ToUniversalTime());
}
