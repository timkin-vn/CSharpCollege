using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;
using Npgsql;

namespace LightsOutGame.DataAccess.Repositories;

/// <summary>Игроки через ADO.NET: SQL-запросы с параметрами.</summary>
public class PlayerRepository(string connectionString) : IPlayerRepository
{
    private const string SelectColumns = "SELECT id, name, created_at FROM players";

    public IReadOnlyList<PlayerDto> GetAll()
    {
        using var connection = Open();
        using var command = new NpgsqlCommand($"{SelectColumns} ORDER BY name", connection);
        return ReadAll(command);
    }

    public PlayerDto? GetById(int id)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand($"{SelectColumns} WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        return ReadAll(command).FirstOrDefault();
    }

    public PlayerDto? GetByName(string name)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand($"{SelectColumns} WHERE lower(name) = lower(@name)", connection);
        command.Parameters.AddWithValue("name", name);
        return ReadAll(command).FirstOrDefault();
    }

    public int Create(PlayerDto player)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand(
            "INSERT INTO players (name, created_at) VALUES (@name, @createdAt) RETURNING id", connection);
        command.Parameters.AddWithValue("name", player.Name);
        command.Parameters.AddWithValue("createdAt", ToUtc(player.CreatedAt));
        return (int)command.ExecuteScalar()!;
    }

    public bool Delete(int id)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand("DELETE FROM players WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        return command.ExecuteNonQuery() > 0;
    }

    private NpgsqlConnection Open()
    {
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    private static List<PlayerDto> ReadAll(NpgsqlCommand command)
    {
        var result = new List<PlayerDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new PlayerDto
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                CreatedAt = reader.GetDateTime(2),
            });
        }

        return result;
    }

    internal static DateTime ToUtc(DateTime value) =>
        value.Kind == DateTimeKind.Utc ? value : (value == default ? DateTime.UtcNow : value.ToUniversalTime());
}
