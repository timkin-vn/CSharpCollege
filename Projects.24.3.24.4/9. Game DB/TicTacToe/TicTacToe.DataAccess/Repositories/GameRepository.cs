using Npgsql;
using System.Collections.Generic;
using TicTacToe.Business.Models;
using TicTacToe.Common.Contracts.Repositories;
using TicTacToe.Common.Dtos;

namespace TicTacToe.DataAccess.Repositories
{
    public class GameRepository : IGameRepository
    {
        private const string SelectColumns = "SELECT id, user_id, board, current_player, mode, result FROM games";

        private readonly string _connectionString;

        public GameRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public GameDto GetById(int id)
        {
            return ReadSingle(SelectColumns + " WHERE id = @id", command => command.Parameters.AddWithValue("id", id));
        }

        public GameDto GetUnfinished(int userId)
        {
            return ReadSingle(
                SelectColumns + " WHERE user_id = @userId AND result = @inProgress ORDER BY id DESC LIMIT 1",
                command =>
                {
                    command.Parameters.AddWithValue("userId", userId);
                    command.Parameters.AddWithValue("inProgress", (int)GameResult.InProgress);
                });
        }

        public GameDto Create(GameDto game)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                const string sql = @"
INSERT INTO games (user_id, board, current_player, mode, result)
VALUES (@userId, @board, @player, @mode, @result)
RETURNING id";

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    AddGameParameters(command, game);
                    command.Parameters.AddWithValue("userId", game.UserId);
                    game.Id = (int)command.ExecuteScalar();
                }
            }

            return game;
        }

        public void Update(GameDto game)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                // Время окончания ставится один раз, когда партия завершилась
                const string sql = @"
UPDATE games
SET board = @board,
    current_player = @player,
    mode = @mode,
    result = @result,
    finished_at = CASE WHEN @result <> 0 AND finished_at IS NULL THEN now() ELSE finished_at END
WHERE id = @id";

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    AddGameParameters(command, game);
                    command.Parameters.AddWithValue("id", game.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteUnfinished(int userId)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("DELETE FROM games WHERE user_id = @userId AND result = @inProgress", connection))
                {
                    command.Parameters.AddWithValue("userId", userId);
                    command.Parameters.AddWithValue("inProgress", (int)GameResult.InProgress);
                    command.ExecuteNonQuery();
                }
            }
        }

        public StatsDto GetStats(int userId)
        {
            foreach (var stats in ReadStats("WHERE u.id = @userId", command => command.Parameters.AddWithValue("userId", userId)))
            {
                return stats;
            }

            return new StatsDto { UserId = userId };
        }

        public IEnumerable<StatsDto> GetAllStats()
        {
            return ReadStats("", null);
        }

        private List<StatsDto> ReadStats(string where, System.Action<NpgsqlCommand> addParameters)
        {
            // Считаем законченные партии каждого игрока по результатам; игроки без партий тоже попадают в список
            var sql = $@"
SELECT u.id, u.name,
       COUNT(g.id) FILTER (WHERE g.result = {(int)GameResult.XWins}) AS x_wins,
       COUNT(g.id) FILTER (WHERE g.result = {(int)GameResult.OWins}) AS o_wins,
       COUNT(g.id) FILTER (WHERE g.result = {(int)GameResult.Draw}) AS draws
FROM users u
LEFT JOIN games g ON g.user_id = u.id
{where}
GROUP BY u.id, u.name
ORDER BY x_wins DESC, draws DESC, u.name";

            var result = new List<StatsDto>();
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand(sql, connection))
                {
                    addParameters?.Invoke(command);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new StatsDto
                            {
                                UserId = reader.GetInt32(0),
                                UserName = reader.GetString(1),
                                XWins = (int)reader.GetInt64(2),
                                OWins = (int)reader.GetInt64(3),
                                Draws = (int)reader.GetInt64(4),
                            });
                        }
                    }
                }
            }

            return result;
        }

        private GameDto ReadSingle(string sql, System.Action<NpgsqlCommand> addParameters)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand(sql, connection))
                {
                    addParameters(command);
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        return new GameDto
                        {
                            Id = reader.GetInt32(0),
                            UserId = reader.GetInt32(1),
                            Board = reader.GetString(2),
                            CurrentPlayer = reader.GetString(3) == "O" ? CellValue.O : CellValue.X,
                            Mode = (GameMode)reader.GetInt32(4),
                            Result = (GameResult)reader.GetInt32(5),
                        };
                    }
                }
            }
        }

        private static void AddGameParameters(NpgsqlCommand command, GameDto game)
        {
            command.Parameters.AddWithValue("board", game.Board);
            command.Parameters.AddWithValue("player", game.CurrentPlayer == CellValue.O ? "O" : "X");
            command.Parameters.AddWithValue("mode", (int)game.Mode);
            command.Parameters.AddWithValue("result", (int)game.Result);
        }
    }
}
