using Npgsql;
using System.Collections.Generic;
using TicTacToe.Common.Contracts.Repositories;
using TicTacToe.Common.Dtos;

namespace TicTacToe.DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public UserDto GetOrCreate(string name)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                // Если имя уже есть, ON CONFLICT ничего не вставляет, и игрок берётся из второго запроса
                const string sql = @"
INSERT INTO users (name) VALUES (@name) ON CONFLICT (name) DO NOTHING;
SELECT id, name FROM users WHERE name = @name;";

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("name", name);
                    using (var reader = command.ExecuteReader())
                    {
                        reader.Read();
                        return new UserDto { Id = reader.GetInt32(0), Name = reader.GetString(1) };
                    }
                }
            }
        }

        public UserDto GetById(int id)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("SELECT id, name FROM users WHERE id = @id", connection))
                {
                    command.Parameters.AddWithValue("id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        return reader.Read() ? new UserDto { Id = reader.GetInt32(0), Name = reader.GetString(1) } : null;
                    }
                }
            }
        }

        public IEnumerable<UserDto> GetAll()
        {
            var result = new List<UserDto>();
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("SELECT id, name FROM users ORDER BY name", connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new UserDto { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                    }
                }
            }

            return result;
        }
    }
}
