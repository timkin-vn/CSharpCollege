using FifteenGame.Common.Contracts.Repositories;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Dtos;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifteenGame.DataAccess.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly string ConnectionString = ConfigurationManager.ConnectionStrings["Main"].ConnectionString;

        public GameDto GetByGameId(int gameId)
        {
            var selectQuery = @"
select
    g.""Id"",
    g.""UserId"",
    g.""MoveCount"",
    c.""Row"",
    c.""Column"",
    c.""Value"",
    g.""DeadlineUnixMilliseconds""
from 
    ""Games"" g
    join ""Cells"" c on g.""Id"" = c.""GameId""
where
    g.""Id"" = @gameId
";

            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                GameDto result = null;

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("gameId", gameId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (result == null)
                            {
                                result = new GameDto
                                {
                                    Id = reader.GetInt32(0),
                                    UserId = reader.GetInt32(1),
                                    MoveCount = reader.GetInt32(2),
                                    DeadlineUnixMilliseconds = reader.IsDBNull(6) ? (long?)null : reader.GetInt64(6),
                                };

                                for (int row = 0; row < Constants.RowCount; row++)
                                {
                                    for (int column = 0; column < Constants.ColumnCount; column++)
                                    {
                                        result.Cells[row, column] = Constants.FreeCellValue;
                                    }
                                }
                            }

                            var rowVal = reader.GetInt32(3);
                            var columnVal = reader.GetInt32(4);
                            var value = reader.GetInt32(5);

                            result.Cells[rowVal, columnVal] = value;
                        }
                    }
                }

                return result;
            }
        }

        public IEnumerable<GameDto> GetByUserId(int userId)
        {
            var selectQuery = @"
select
    g.""Id"",
    g.""UserId"",
    g.""MoveCount"",
    c.""Row"",
    c.""Column"",
    c.""Value"",
    g.""DeadlineUnixMilliseconds""
from 
    ""Games"" g
    join ""Cells"" c on g.""Id"" = c.""GameId""
where
    g.""UserId"" = @userId
order by
    g.""Id""
";

            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                List<GameDto> result = new List<GameDto>();

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("userId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        GameDto gameDto = null;

                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            gameDto = result.FirstOrDefault(g => g.Id == id);

                            if (gameDto == null)
                            {
                                gameDto = new GameDto
                                {
                                    Id = id,
                                    UserId = reader.GetInt32(1),
                                    MoveCount = reader.GetInt32(2),
                                    DeadlineUnixMilliseconds = reader.IsDBNull(6) ? (long?)null : reader.GetInt64(6),
                                };

                                result.Add(gameDto);

                                for (int row = 0; row < Constants.RowCount; row++)
                                {
                                    for (int column = 0; column < Constants.ColumnCount; column++)
                                    {
                                        gameDto.Cells[row, column] = Constants.FreeCellValue;
                                    }
                                }
                            }

                            var rowVal = reader.GetInt32(3);
                            var columnVal = reader.GetInt32(4);
                            var value = reader.GetInt32(5);

                            gameDto.Cells[rowVal, columnVal] = value;
                        }
                    }
                }

                return result;
            }
        }

        public void Remove(int gameId)
        {
            var deleteCellsQuery = @"
delete from ""Cells""
where ""GameId"" = @gameId
";

            var deleteGameQuery = @"
delete from ""Games""
where ""Id"" = @gameId
";

            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(deleteCellsQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("gameId", gameId);
                    command.ExecuteNonQuery();
                }

                using (var command = new NpgsqlCommand(deleteGameQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("gameId", gameId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public int Save(GameDto gameDto)
        {
            if (gameDto.Id == 0)
            {
                return Create(gameDto);
            }

            return Update(gameDto);
        }

        public long StartClock(int gameId, long deadline)
        {
            const string query = @"
update ""Games""
set ""DeadlineUnixMilliseconds"" = coalesce(""DeadlineUnixMilliseconds"", @deadline)
where ""Id"" = @gameId
returning ""DeadlineUnixMilliseconds""";
            using (var connection = new NpgsqlConnection(ConnectionString))
            using (var command = new NpgsqlCommand(query, connection))
            {
                connection.Open();
                command.Parameters.AddWithValue("gameId", gameId);
                command.Parameters.AddWithValue("deadline", deadline);
                return (long)command.ExecuteScalar();
            }
        }

        private int Create(GameDto gameDto)
        {
            var insertGameQuery = @"
insert into ""Games"" (""UserId"", ""MoveCount"", ""DeadlineUnixMilliseconds"")
values (@userId, @moveCount, @deadline)
returning ""Id""
";

            var insertCellQuery = @"
insert into ""Cells"" (""GameId"", ""Row"", ""Column"", ""Value"")
values (@gameId, @row, @column, @value)
";

            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    int gameId;


                    using (var command = new NpgsqlCommand(insertGameQuery, connection, transaction) { CommandType = System.Data.CommandType.Text })
                    {
                        command.Parameters.AddWithValue("userId", gameDto.UserId);
                        command.Parameters.AddWithValue("moveCount", gameDto.MoveCount);
                        command.Parameters.AddWithValue("deadline", NpgsqlTypes.NpgsqlDbType.Bigint,
                            (object)gameDto.DeadlineUnixMilliseconds ?? DBNull.Value);
                        var insertResult = command.ExecuteScalar();
                        gameId = (int)insertResult;
                    }

                    for (int row = 0; row < Constants.RowCount; row++)
                    {
                        for (int column = 0; column < Constants.ColumnCount; column++)
                        {
                            if (gameDto.Cells[row, column] == Constants.FreeCellValue)
                            {
                                continue;
                            }

                            using (var command = new NpgsqlCommand(insertCellQuery, connection, transaction) { CommandType = System.Data.CommandType.Text })
                            {
                                command.Parameters.AddWithValue("gameId", gameId);
                                command.Parameters.AddWithValue("row", row);
                                command.Parameters.AddWithValue("column", column);
                                command.Parameters.AddWithValue("value", gameDto.Cells[row, column]);

                                command.ExecuteNonQuery();
                            }
                        }
                    }

                    transaction.Commit();
                    return gameId;
                }
            }
        }

        private int Update(GameDto gameDto)
        {
            var updateGameQuery = @"
update ""Games""
set 
    ""MoveCount"" = @moveCount
where
    ""Id"" = @gameId
";

            var selectCellsQuery = @"
select
    ""Id"",
    ""Row"",
    ""Column"",
    ""Value""
from ""Cells""
where ""GameId"" = @gameId
";

            var updateCellQuery = @"
update ""Cells""
set
    ""Row"" = @row,
    ""Column"" = @column
where
    ""Id"" = @cellId
";

            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    int gameId = gameDto.Id;

                    using (var command = new NpgsqlCommand(updateGameQuery, connection, transaction) { CommandType = System.Data.CommandType.Text })
                    {
                        command.Parameters.AddWithValue("gameId", gameId);
                        command.Parameters.AddWithValue("moveCount", gameDto.MoveCount);
                        command.ExecuteNonQuery();
                    }

                    var cells = new List<Cell>();
                    using (var command = new NpgsqlCommand(selectCellsQuery, connection, transaction) { CommandType = System.Data.CommandType.Text })
                    {
                        command.Parameters.AddWithValue("gameId", gameId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cells.Add(new Cell
                                {
                                    Id = reader.GetInt32(0),
                                    Row = reader.GetInt32(1),
                                    Column = reader.GetInt32(2),
                                    Value = reader.GetInt32(3),
                                });
                            }
                        }
                    }

                    int row = -1;
                    int column = -1;
                    Cell selectedCell = null;

                    for (row = 0; row < Constants.RowCount; row++)
                    {
                        for (column = 0; column < Constants.ColumnCount; column++)
                        {
                            if (gameDto.Cells[row, column] == Constants.FreeCellValue)
                            {
                                continue;
                            }

                            selectedCell = cells.First(c => c.Value == gameDto.Cells[row, column]);
                            if (selectedCell.Row != row || selectedCell.Column != column)
                            {
                                goto cellFound;
                            }
                        }
                    }

                    transaction.Commit();
                    return gameId;

                cellFound:
                    using (var command = new NpgsqlCommand(updateCellQuery, connection, transaction) { CommandType = System.Data.CommandType.Text })
                    {
                        command.Parameters.AddWithValue("row", row);
                        command.Parameters.AddWithValue("column", column);
                        command.Parameters.AddWithValue("cellId", selectedCell.Id);
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return gameId;
                }
            }
        }

        class Cell
        {
            public int Id { get; set; }

            public int Row { get; set; }

            public int Column { get; set; }

            public int Value { get; set; }
        }
    }
}
