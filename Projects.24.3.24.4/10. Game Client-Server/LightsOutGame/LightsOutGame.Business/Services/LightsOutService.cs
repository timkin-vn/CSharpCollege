using LightsOutGame.Business.Models;
using LightsOutGame.Common.BusinessDtos;
using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;

namespace LightsOutGame.Business.Services;

/// <summary>Серверная реализация игры: правила + хранение в базе.</summary>
public class LightsOutService(PlayerService players, GameStorageService games) : ILightsOutService
{
    public Task<IReadOnlyList<PlayerDto>> GetPlayersAsync() => Task.FromResult(players.GetAll());

    public Task<PlayerDto?> GetPlayerAsync(int id) => Task.FromResult(players.GetById(id));

    public Task<PlayerDto> LoginAsync(string name) => Task.FromResult(players.Login(name));

    public Task<bool> DeletePlayerAsync(int id) => Task.FromResult(players.Delete(id));

    public Task<IReadOnlyList<GameStateDto>> GetGamesAsync(int playerId, bool onlyUnfinished)
    {
        var list = (onlyUnfinished ? games.GetUnfinished(playerId) : games.GetAll(playerId))
            .Select(dto =>
            {
                var state = ToState(GameStorageService.FromDto(dto));
                state.UpdatedAt = dto.UpdatedAt;
                return state;
            })
            .ToList();
        return Task.FromResult<IReadOnlyList<GameStateDto>>(list);
    }

    public Task<GameStateDto?> GetGameAsync(int id)
    {
        var game = games.Load(id);
        return Task.FromResult(game == null ? null : ToState(game));
    }

    public Task<GameStateDto> NewGameAsync(NewGameRequest request)
    {
        if (players.GetById(request.PlayerId) == null)
        {
            throw new ArgumentException($"Игрок {request.PlayerId} не найден.", nameof(request));
        }

        if (request.Size < GameModel.MinSize || request.Size > GameModel.MaxSize)
        {
            throw new ArgumentException($"Размер поля должен быть от {GameModel.MinSize} до {GameModel.MaxSize}.", nameof(request));
        }

        if (!Enum.IsDefined((Difficulty)request.Difficulty))
        {
            throw new ArgumentException("Сложность: 0 — лёгкая, 1 — средняя, 2 — сложная.", nameof(request));
        }

        var game = games.Start(request.PlayerId, request.Size, (Difficulty)request.Difficulty);
        return Task.FromResult(ToState(game));
    }

    public Task<GameStateDto?> PressAsync(int gameId, PressRequest request)
    {
        var game = games.Load(gameId);
        if (game == null)
        {
            return Task.FromResult<GameStateDto?>(null);
        }

        if (!game.IsInside(request.Row, request.Column))
        {
            throw new ArgumentException($"Клетка ({request.Row}, {request.Column}) вне поля {game.Size}×{game.Size}.", nameof(request));
        }

        games.Press(game, new CellPosition(request.Row, request.Column));
        return Task.FromResult<GameStateDto?>(ToState(game));
    }

    public Task<GameStateDto?> UndoAsync(int gameId)
    {
        var game = games.Load(gameId);
        if (game == null)
        {
            return Task.FromResult<GameStateDto?>(null);
        }

        games.Undo(game);
        return Task.FromResult<GameStateDto?>(ToState(game));
    }

    public Task<HintReply?> GetHintAsync(int gameId)
    {
        var game = games.Load(gameId);
        var hint = game == null ? null : games.GetHint(game);
        return Task.FromResult(hint == null
            ? null
            : new HintReply { Row = hint.Value.Row, Column = hint.Value.Column, MovesLeft = games.GetMovesLeft(game!) });
    }

    public Task<bool> DeleteGameAsync(int gameId) => Task.FromResult(games.Delete(gameId));

    public Task<IReadOnlyList<RecordDto>> GetRecordsAsync(int? size, int count) =>
        Task.FromResult(games.GetRecords(size, Math.Clamp(count, 1, 100)));

    private GameStateDto ToState(GameModel game)
    {
        var dto = GameStorageService.ToDto(game);
        return new GameStateDto
        {
            Id = game.Id,
            PlayerId = game.PlayerId,
            Size = game.Size,
            Difficulty = (int)game.Difficulty,
            Lights = dto.Lights,
            MoveCount = game.MoveCount,
            LitCount = game.LitCount,
            ElapsedSeconds = dto.ElapsedSeconds,
            IsWon = game.IsWon,
            MovesLeft = games.GetMovesLeft(game),
            CanUndo = !game.IsWon && game.MoveCount > 0,
            UpdatedAt = DateTime.UtcNow,
        };
    }
}
