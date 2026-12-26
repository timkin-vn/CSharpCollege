using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System.Collections.Generic;

namespace Marketplace.DataAccess.Repositories
{
    public class ClientRepository : IClientRepository
    {
        public int Create(ClientDto clientDto)
        {
            var insertQuery = """
                insert into "Clients" ("Login", "Password", "FirstName", "LastName", "Address")
                values (@login, @password, @firstName, @lastName, @address)
                returning "Id"
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(insertQuery, connection);
            command.Parameters.AddWithValue("login", clientDto.Login);
            command.Parameters.AddWithValue("password", clientDto.Password ?? string.Empty);
            command.Parameters.AddWithValue("firstName", clientDto.FirstName);
            command.Parameters.AddWithValue("lastName", clientDto.LastName);
            command.Parameters.AddWithValue("address", clientDto.Address);

            return (int)command.ExecuteScalar();
        }

        public bool Delete(int clientId)
        {
            var deleteQuery = """delete from "Clients" where "Id" = @clientId""";
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(deleteQuery, connection);
            command.Parameters.AddWithValue("clientId", clientId);
            return command.ExecuteNonQuery() == 1;
        }

        public IEnumerable<ClientDto> GetAll()
        {
            var selectQuery = """select "Id", "Login", "Password", "FirstName", "LastName", "Address" from "Clients" """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(selectQuery, connection);
            using var reader = command.ExecuteReader();
            var result = new List<ClientDto>();
            while (reader.Read())
            {
                result.Add(new ClientDto
                {
                    Id = reader.GetInt32(0),
                    Login = reader.GetString(1),
                    Password = reader.GetString(2),
                    FirstName = reader.GetString(3),
                    LastName = reader.GetString(4),
                    Address = reader.GetString(5),
                });
            }
            return result;
        }

        public ClientDto GetById(int clientId)
        {
            var selectQuery = """select "Id", "Login", "Password", "FirstName", "LastName", "Address" from "Clients" where "Id" = @clientId""";
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(selectQuery, connection);
            command.Parameters.AddWithValue("clientId", clientId);
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return new ClientDto
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                Password = reader.GetString(2),
                FirstName = reader.GetString(3),
                LastName = reader.GetString(4),
                Address = reader.GetString(5),
            };
        }

        public ClientDto GetByLogin(string clientLogin)
        {
            var selectQuery = """select "Id", "Login", "Password", "FirstName", "LastName", "Address" from "Clients" where "Login" = @clientLogin""";
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(selectQuery, connection);
            command.Parameters.AddWithValue("clientLogin", clientLogin);
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return new ClientDto
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                Password = reader.GetString(2),
                FirstName = reader.GetString(3),
                LastName = reader.GetString(4),
                Address = reader.GetString(5),
            };
        }

        public bool Update(ClientDto clientDto)
        {
            var updateQuery = """
                update "Clients"
                set "Login" = @login, "Password" = @password, "FirstName" = @firstName, "LastName" = @lastName, "Address" = @address
                where "Id" = @clientId
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(updateQuery, connection);
            command.Parameters.AddWithValue("clientId", clientDto.Id);
            command.Parameters.AddWithValue("login", clientDto.Login);
            command.Parameters.AddWithValue("password", clientDto.Password ?? string.Empty);
            command.Parameters.AddWithValue("firstName", clientDto.FirstName);
            command.Parameters.AddWithValue("lastName", clientDto.LastName);
            command.Parameters.AddWithValue("address", clientDto.Address);

            return command.ExecuteNonQuery() == 1;
        }
    }
}
