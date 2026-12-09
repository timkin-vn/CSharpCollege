using LightsOutGame.Common.BusinessDtos;
using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace LightsOutGame.BusinessProxy;

/// <summary>
/// Клиентская сторона: тот же интерфейс, что и у серверной бизнес-логики,
/// но каждый метод — это HTTP-запрос к Web API.
/// </summary>
public class LightsOutServiceProxy(HttpClient http) : ILightsOutService
{
    public LightsOutServiceProxy(string serverUrl)
        : this(new HttpClient { BaseAddress = new Uri(serverUrl.TrimEnd('/') + "/"), Timeout = TimeSpan.FromSeconds(10) })
    {
    }

    public async Task<IReadOnlyList<PlayerDto>> GetPlayersAsync() =>
        await GetAsync<List<PlayerDto>>("api/players") ?? [];

    public Task<PlayerDto?> GetPlayerAsync(int id) => GetAsync<PlayerDto>($"api/players/{id}");

    public async Task<PlayerDto> LoginAsync(string name) =>
        (await PostAsync<PlayerDto>("api/players/login", new LoginRequest { Name = name }))!;

    public Task<bool> DeletePlayerAsync(int id) => DeleteAsync($"api/players/{id}");

    public async Task<IReadOnlyList<GameStateDto>> GetGamesAsync(int playerId, bool onlyUnfinished) =>
        await GetAsync<List<GameStateDto>>($"api/games?playerId={playerId}&unfinished={onlyUnfinished.ToString().ToLowerInvariant()}") ?? [];

    public Task<GameStateDto?> GetGameAsync(int id) => GetAsync<GameStateDto>($"api/games/{id}");

    public async Task<GameStateDto> NewGameAsync(NewGameRequest request) =>
        (await PostAsync<GameStateDto>("api/games", request))!;

    public Task<GameStateDto?> PressAsync(int gameId, PressRequest request) =>
        PostAsync<GameStateDto>($"api/games/{gameId}/press", request);

    public Task<GameStateDto?> UndoAsync(int gameId) =>
        PostAsync<GameStateDto>($"api/games/{gameId}/undo", null);

    public Task<HintReply?> GetHintAsync(int gameId) => GetAsync<HintReply>($"api/games/{gameId}/hint");

    public Task<bool> DeleteGameAsync(int gameId) => DeleteAsync($"api/games/{gameId}");

    public async Task<IReadOnlyList<RecordDto>> GetRecordsAsync(int? size, int count) =>
        await GetAsync<List<RecordDto>>($"api/records?count={count}" + (size == null ? string.Empty : $"&size={size}")) ?? [];

    private async Task<T?> GetAsync<T>(string url) where T : class
    {
        using var response = await http.GetAsync(url);
        return await ReadAsync<T>(response);
    }

    private async Task<T?> PostAsync<T>(string url, object? body) where T : class
    {
        using var response = body == null
            ? await http.PostAsync(url, null)
            : await http.PostAsJsonAsync(url, body);
        return await ReadAsync<T>(response);
    }

    private async Task<bool> DeleteAsync(string url)
    {
        using var response = await http.DeleteAsync(url);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        await EnsureSuccess(response);
        return true;
    }

    /// <summary>404 — null; 400 — ArgumentException с текстом от сервера, как у серверной логики.</summary>
    private static async Task<T?> ReadAsync<T>(HttpResponseMessage response) where T : class
    {
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureSuccess(response);
        return await response.Content.ReadFromJsonAsync<T>();
    }

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var text = await response.Content.ReadAsStringAsync();
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            string? title = null;
            try
            {
                using var json = JsonDocument.Parse(text);
                title = json.RootElement.TryGetProperty("title", out var t) ? t.GetString() : null;
            }
            catch (JsonException)
            {
            }

            throw new ArgumentException(title ?? text);
        }

        throw new HttpRequestException($"Сервер ответил {(int)response.StatusCode}: {text}", null, response.StatusCode);
    }
}
