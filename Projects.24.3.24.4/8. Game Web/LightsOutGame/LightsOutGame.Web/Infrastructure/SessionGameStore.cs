using LightsOutGame.Business.Models;
using System.Text.Json;

namespace LightsOutGame.Web.Infrastructure;

/// <summary>Хранит текущую партию и лучшие результаты игрока в сессии (cookie + память сервера).</summary>
public class SessionGameStore(IHttpContextAccessor accessor)
{
    private const string GameKey = "LightsOut.Game";

    private const string RecordsKey = "LightsOut.Records";

    private ISession Session => accessor.HttpContext!.Session;

    public GameModel? LoadGame()
    {
        var json = Session.GetString(GameKey);
        return json == null ? null : GameModel.FromSnapshot(JsonSerializer.Deserialize<GameSnapshot>(json)!);
    }

    public void SaveGame(GameModel game) =>
        Session.SetString(GameKey, JsonSerializer.Serialize(game.ToSnapshot()));

    public List<RecordModel> LoadRecords()
    {
        var json = Session.GetString(RecordsKey);
        return json == null ? [] : JsonSerializer.Deserialize<List<RecordModel>>(json)!;
    }

    public void AddRecord(RecordModel record)
    {
        var records = LoadRecords();
        records.Add(record);
        records = records
            .OrderBy(r => r.Size)
            .ThenBy(r => r.Moves)
            .ThenBy(r => r.Seconds)
            .Take(20)
            .ToList();
        Session.SetString(RecordsKey, JsonSerializer.Serialize(records));
    }
}

public record RecordModel(int Size, Difficulty Difficulty, int Moves, int Seconds, DateTime FinishedAt);
