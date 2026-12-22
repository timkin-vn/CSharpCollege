using LightsOutGame.Business.Models;
using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;

namespace LightsOutGame.Business.Services;

/// <summary>
/// Партии, которые хранятся в базе: на сервере каждый запрос загружает партию,
/// делает ход и сразу сохраняет её обратно.
/// </summary>
public class GameStorageService(GameService rules, IGameRepository repository)
{
    public static readonly TimeSpan IdleLimit = TimeSpan.FromMinutes(2);

    public GameModel Start(int playerId, int size, Difficulty difficulty)
    {
        var game = rules.NewGame(size, difficulty);
        game.PlayerId = playerId;
        var dto = ToDto(game);
        dto.CreatedAt = dto.UpdatedAt;
        game.Id = repository.Create(dto);
        return game;
    }

    public GameModel? Load(int id)
    {
        var dto = repository.GetById(id);
        return dto == null ? null : FromDto(dto);
    }

    /// <summary>Ход. Возвращает true, если этим ходом партия выиграна.</summary>
    public bool Press(GameModel game, CellPosition cell)
    {
        var won = rules.Press(game, cell);
        Save(game);
        return won;
    }

    public bool Undo(GameModel game)
    {
        if (!rules.Undo(game))
        {
            return false;
        }

        Save(game);
        return true;
    }

    public CellPosition? GetHint(GameModel game) => rules.GetHint(game);

    public int GetMovesLeft(GameModel game) => rules.GetMovesLeft(game);

    public void Save(GameModel game)
    {
        var dto = ToDto(game);
        if (game.Id == 0)
        {
            dto.CreatedAt = dto.UpdatedAt;
            game.Id = repository.Create(dto);
        }
        else
        {
            repository.Update(dto);
        }
    }

    public IReadOnlyList<GameDto> GetUnfinished(int playerId) => repository.GetByPlayer(playerId, true);

    public IReadOnlyList<GameDto> GetAll(int playerId) => repository.GetByPlayer(playerId, false);

    public IReadOnlyList<RecordDto> GetRecords(int? size, int count = 10) => repository.GetRecords(size, count);

    public bool Delete(int id) => repository.Delete(id);

    public static GameDto ToDto(GameModel game)
    {
        var snapshot = game.ToSnapshot();
        var elapsed = (game.FinishedAt ?? DateTime.Now) - game.StartedAt;

        return new GameDto
        {
            Id = game.Id,
            PlayerId = game.PlayerId,
            Size = game.Size,
            Difficulty = (int)game.Difficulty,
            Lights = snapshot.Lights,
            History = string.Join(";", snapshot.History.Select(c => $"{c.Row},{c.Column}")),
            MoveCount = game.MoveCount,
            ElapsedSeconds = Math.Max(0, (int)elapsed.TotalSeconds),
            IsWon = game.IsWon,
            UpdatedAt = DateTime.UtcNow,
        };
    }

    public static GameModel FromDto(GameDto dto)
    {
        var history = dto.History
            .Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split(','))
            .Select(pair => new CellPosition(int.Parse(pair[0]), int.Parse(pair[1])))
            .ToList();

        // Время партии = сохранённое время + сколько прошло с последнего хода.
        // Перерыв больше IdleLimit (игрок ушёл и вернулся позже) засчитывается как IdleLimit.
        var now = DateTime.Now;
        var pause = dto.IsWon || dto.UpdatedAt == default
            ? TimeSpan.Zero
            : DateTime.UtcNow - dto.UpdatedAt.ToUniversalTime();
        pause = pause < TimeSpan.Zero ? TimeSpan.Zero : pause > IdleLimit ? IdleLimit : pause;
        var startedAt = now - TimeSpan.FromSeconds(dto.ElapsedSeconds) - pause;

        var game = GameModel.FromSnapshot(new GameSnapshot(
            dto.Size,
            (Difficulty)dto.Difficulty,
            dto.Lights,
            history,
            startedAt,
            dto.IsWon ? now : null));

        game.Id = dto.Id;
        game.PlayerId = dto.PlayerId;
        return game;
    }
}
