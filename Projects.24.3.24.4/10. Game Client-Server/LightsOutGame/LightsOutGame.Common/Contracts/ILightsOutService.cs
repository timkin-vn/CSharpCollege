using LightsOutGame.Common.BusinessDtos;
using LightsOutGame.Common.Dtos;

namespace LightsOutGame.Common.Contracts;

/// <summary>
/// Всё, что умеет игра. На сервере это реализует бизнес-логика с базой,
/// у клиента — прокси, который вызывает Web API по HTTP.
/// </summary>
public interface ILightsOutService
{
    Task<IReadOnlyList<PlayerDto>> GetPlayersAsync();

    Task<PlayerDto?> GetPlayerAsync(int id);

    Task<PlayerDto> LoginAsync(string name);

    Task<bool> DeletePlayerAsync(int id);

    Task<IReadOnlyList<GameStateDto>> GetGamesAsync(int playerId, bool onlyUnfinished);

    Task<GameStateDto?> GetGameAsync(int id);

    Task<GameStateDto> NewGameAsync(NewGameRequest request);

    Task<GameStateDto?> PressAsync(int gameId, PressRequest request);

    Task<GameStateDto?> UndoAsync(int gameId);

    Task<HintReply?> GetHintAsync(int gameId);

    Task<bool> DeleteGameAsync(int gameId);

    Task<IReadOnlyList<RecordDto>> GetRecordsAsync(int? size, int count);
}
