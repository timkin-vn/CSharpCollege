using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;
using LightsOutGame.DataAccess.EF.DataContext;
using LightsOutGame.DataAccess.EF.Entities;

namespace LightsOutGame.DataAccess.EF.Repositories;

/// <summary>Партии через Entity Framework Core.</summary>
public class GameRepositoryEF(Func<LightsOutDataContext> createContext) : IGameRepository
{
    public GameDto? GetById(int id)
    {
        using var context = createContext();
        var game = context.Games.Find(id);
        return game == null ? null : ToDto(game);
    }

    public IReadOnlyList<GameDto> GetByPlayer(int playerId, bool onlyUnfinished)
    {
        using var context = createContext();
        var query = context.Games.Where(g => g.PlayerId == playerId);
        if (onlyUnfinished)
        {
            query = query.Where(g => !g.IsWon);
        }

        return query
            .OrderByDescending(g => g.UpdatedAt)
            .ThenByDescending(g => g.Id)
            .AsEnumerable()
            .Select(ToDto)
            .ToList();
    }

    public int Create(GameDto game)
    {
        using var context = createContext();
        var entity = new Game { CreatedAt = PlayerRepositoryEF.ToUtc(game.CreatedAt) };
        Copy(game, entity);
        context.Games.Add(entity);
        context.SaveChanges();
        return entity.Id;
    }

    public bool Update(GameDto game)
    {
        using var context = createContext();
        var entity = context.Games.Find(game.Id);
        if (entity == null)
        {
            return false;
        }

        Copy(game, entity);
        context.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        using var context = createContext();
        var entity = context.Games.Find(id);
        if (entity == null)
        {
            return false;
        }

        context.Games.Remove(entity);
        context.SaveChanges();
        return true;
    }

    public IReadOnlyList<RecordDto> GetRecords(int? size, int count)
    {
        using var context = createContext();
        return context.Games
            .Where(g => g.IsWon && (size == null || g.Size == size))
            .OrderBy(g => g.Size)
            .ThenBy(g => g.MoveCount)
            .ThenBy(g => g.ElapsedSeconds)
            .ThenBy(g => g.UpdatedAt)
            .Take(count)
            .Select(g => new RecordDto
            {
                GameId = g.Id,
                PlayerName = g.Player!.Name,
                Size = g.Size,
                Difficulty = g.Difficulty,
                MoveCount = g.MoveCount,
                ElapsedSeconds = g.ElapsedSeconds,
                FinishedAt = g.UpdatedAt,
            })
            .ToList();
    }

    private static void Copy(GameDto source, Game target)
    {
        target.PlayerId = source.PlayerId;
        target.Size = source.Size;
        target.Difficulty = source.Difficulty;
        target.Lights = source.Lights;
        target.History = source.History;
        target.MoveCount = source.MoveCount;
        target.ElapsedSeconds = source.ElapsedSeconds;
        target.IsWon = source.IsWon;
        target.UpdatedAt = PlayerRepositoryEF.ToUtc(source.UpdatedAt);
    }

    private static GameDto ToDto(Game game) => new()
    {
        Id = game.Id,
        PlayerId = game.PlayerId,
        Size = game.Size,
        Difficulty = game.Difficulty,
        Lights = game.Lights,
        History = game.History,
        MoveCount = game.MoveCount,
        ElapsedSeconds = game.ElapsedSeconds,
        IsWon = game.IsWon,
        CreatedAt = game.CreatedAt,
        UpdatedAt = game.UpdatedAt,
    };
}
