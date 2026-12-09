using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;
using Npgsql;

namespace LightsOutGame.DataAccess.Repositories;

/// <summary>Партии через ADO.NET: SQL-запросы с параметрами.</summary>
public class GameRepository(string connectionString) : IGameRepository
{
    private const string SelectColumns =
        "SELECT id, player_id, size, difficulty, lights, history, move_count, elapsed_seconds, is_won, created_at, updated_at FROM games";

    public GameDto? GetById(int id)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand($"{SelectColumns} WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        return ReadAll(command).FirstOrDefault();
    }

    public IReadOnlyList<GameDto> GetByPlayer(int playerId, bool onlyUnfinished)
    {
        using var connection = Open();
        var sql = $"{SelectColumns} WHERE player_id = @playerId" +
                  (onlyUnfinished ? " AND NOT is_won" : string.Empty) +
                  " ORDER BY updated_at DESC, id DESC";
        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("playerId", playerId);
        return ReadAll(command);
    }

    public int Create(GameDto game)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand(
            """
            INSERT INTO games (player_id, size, difficulty, lights, history, move_count, elapsed_seconds, is_won, created_at, updated_at)
            VALUES (@playerId, @size, @difficulty, @lights, @history, @moveCount, @elapsedSeconds, @isWon, @createdAt, @updatedAt)
            RETURNING id
            """,
            connection);
        AddParameters(command, game);
        command.Parameters.AddWithValue("createdAt", PlayerRepository.ToUtc(game.CreatedAt));
        return (int)command.ExecuteScalar()!;
    }

    public bool Update(GameDto game)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand(
            """
            UPDATE games
            SET player_id = @playerId, size = @size, difficulty = @difficulty, lights = @lights, history = @history,
                move_count = @moveCount, elapsed_seconds = @elapsedSeconds, is_won = @isWon, updated_at = @updatedAt
            WHERE id = @id
            """,
            connection);
        AddParameters(command, game);
        command.Parameters.AddWithValue("id", game.Id);
        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand("DELETE FROM games WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public IReadOnlyList<RecordDto> GetRecords(int? size, int count)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand(
            """
            SELECT g.id, p.name, g.size, g.difficulty, g.move_count, g.elapsed_seconds, g.updated_at
            FROM games g
            JOIN players p ON p.id = g.player_id
            WHERE g.is_won AND (@size IS NULL OR g.size = @size)
            ORDER BY g.size, g.move_count, g.elapsed_seconds, g.updated_at
            LIMIT @count
            """,
            connection);
        command.Parameters.Add(new NpgsqlParameter<int?>("size", size));
        command.Parameters.AddWithValue("count", count);

        var result = new List<RecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new RecordDto
            {
                GameId = reader.GetInt32(0),
                PlayerName = reader.GetString(1),
                Size = reader.GetInt32(2),
                Difficulty = reader.GetInt32(3),
                MoveCount = reader.GetInt32(4),
                ElapsedSeconds = reader.GetInt32(5),
                FinishedAt = reader.GetDateTime(6),
            });
        }

        return result;
    }

    private NpgsqlConnection Open()
    {
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    private static void AddParameters(NpgsqlCommand command, GameDto game)
    {
        command.Parameters.AddWithValue("playerId", game.PlayerId);
        command.Parameters.AddWithValue("size", game.Size);
        command.Parameters.AddWithValue("difficulty", game.Difficulty);
        command.Parameters.AddWithValue("lights", game.Lights);
        command.Parameters.AddWithValue("history", game.History);
        command.Parameters.AddWithValue("moveCount", game.MoveCount);
        command.Parameters.AddWithValue("elapsedSeconds", game.ElapsedSeconds);
        command.Parameters.AddWithValue("isWon", game.IsWon);
        command.Parameters.AddWithValue("updatedAt", PlayerRepository.ToUtc(game.UpdatedAt));
    }

    private static List<GameDto> ReadAll(NpgsqlCommand command)
    {
        var result = new List<GameDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new GameDto
            {
                Id = reader.GetInt32(0),
                PlayerId = reader.GetInt32(1),
                Size = reader.GetInt32(2),
                Difficulty = reader.GetInt32(3),
                Lights = reader.GetString(4),
                History = reader.GetString(5),
                MoveCount = reader.GetInt32(6),
                ElapsedSeconds = reader.GetInt32(7),
                IsWon = reader.GetBoolean(8),
                CreatedAt = reader.GetDateTime(9),
                UpdatedAt = reader.GetDateTime(10),
            });
        }

        return result;
    }
}
