using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Repositories
{
    public class ClientRepository : IClientRepository
    {
        public int Create(ClientDto clientDto)
        {
            var insertQuery = """
                insert into "Clients" ("Login", "FirstName", "LastName", "Address")
                values (@login, @firstName, @lastName, @address)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(insertQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("login", clientDto.Login);
                    command.Parameters.AddWithValue("firstName", clientDto.FirstName);
                    command.Parameters.AddWithValue("lastName", clientDto.LastName);
                    command.Parameters.AddWithValue("address", clientDto.Address);

                    var insertResult = command.ExecuteScalar();
                    return insertResult is int id ? id : throw new InvalidOperationException("Не удалось создать клиента.");
                }
            }
        }

        public bool Delete(int clientId)
        {
            var deleteQuery = """
                delete
                from
                    "Clients"
                where
                    "Id" = @clientId
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(deleteQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("clientId", clientId);

                    var count = command.ExecuteNonQuery();

                    return count == 1;
                }
            }
        }

        public IEnumerable<ClientDto> GetAll()
        {
            var selectQuery = """
                select
                    "Id",
                    "Login",
                    "FirstName",
                    "LastName",
                    "Address"
                from
                    "Clients"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                var result = new List<ClientDto>();

                using (var command = new NpgsqlCommand(selectQuery, connection))
                {
                    command.CommandType = System.Data.CommandType.Text;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new ClientDto
                            {
                                Id = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                FirstName = reader.GetString(2),
                                LastName = reader.GetString(3),
                                Address = reader.GetString(4),
                            });
                        }
                    }
                }

                return result;
            }
        }

        public ClientDto? GetById(int clientId)
        {
            var selectQuery = """
                select
                    "Id",
                    "Login",
                    "FirstName",
                    "LastName",
                    "Address"
                from
                    "Clients"
                where
                    "Id" = @clientId
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("clientId", clientId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ClientDto
                            {
                                Id = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                FirstName = reader.GetString(2),
                                LastName = reader.GetString(3),
                                Address = reader.GetString(4),
                            };
                        }
                    }
                }
            }

            return null;
        }

        public ClientDto? GetByLogin(string clientLogin)
        {
            var selectQuery = """
                select
                    "Id",
                    "Login",
                    "FirstName",
                    "LastName",
                    "Address"
                from
                    "Clients"
                where
                    "Login" = @clientLogin
                """;
            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(selectQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("clientLogin", clientLogin);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ClientDto
                            {
                                Id = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                FirstName = reader.GetString(2),
                                LastName = reader.GetString(3),
                                Address = reader.GetString(4),
                            };
                        }
                    }
                }
            }

            return null;
        }

        public bool Update(ClientDto clientDto)
        {
            var updateQuery = """
                update "Clients"
                set
                    "Login" = @login,
                    "FirstName" = @firstName,
                    "LastName" = @lastName,
                    "Address" = @address
                where
                    "Id" = @clientId
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(updateQuery, connection) { CommandType = System.Data.CommandType.Text })
                {
                    command.Parameters.AddWithValue("clientId", clientDto.Id);
                    command.Parameters.AddWithValue("login", clientDto.Login);
                    command.Parameters.AddWithValue("firstName", clientDto.FirstName);
                    command.Parameters.AddWithValue("lastName", clientDto.LastName);
                    command.Parameters.AddWithValue("address", clientDto.Address);

                    var updateResult = command.ExecuteNonQuery();
                    return updateResult == 1;
                }
            }
        }
    }
}
