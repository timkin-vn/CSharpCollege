using Dapper;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class ClientRepositoryDapper : IClientRepository
    {
        public int Create(ClientDto clientDto)
        {
            var insertQuery = """
                insert into "Clients" ("Login", "Password", "FirstName", "LastName", "Address", "IsAdmin")
                values (@Login, @Password, @FirstName, @LastName, @Address, @IsAdmin)
                returning "Id"
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.ExecuteScalar<int>(insertQuery, new
            {
                clientDto.Login,
                Password = clientDto.Password ?? "1234",
                clientDto.FirstName,
                clientDto.LastName,
                clientDto.Address,
                clientDto.IsAdmin
            });
        }

        public bool Delete(int clientId)
        {
            var deleteQuery = """delete from "Clients" where "Id" = @clientId""";

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(deleteQuery, new { clientId }) > 0;
        }

        public IEnumerable<ClientDto> GetAll()
        {
            var selectQuery = """
                select "Id", "Login", "Password", "FirstName", "LastName", "Address", "IsAdmin"
                from "Clients"
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Query<ClientDto>(selectQuery).ToList();
        }

        public ClientDto GetById(int clientId)
        {
            var selectQuery = """
                select "Id", "Login", "Password", "FirstName", "LastName", "Address", "IsAdmin"
                from "Clients"
                where "Id" = @clientId
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Query<ClientDto>(selectQuery, new { clientId }).FirstOrDefault();
        }

        public ClientDto GetByLogin(string clientLogin)
        {
            var selectQuery = """
                select "Id", "Login", "Password", "FirstName", "LastName", "Address", "IsAdmin"
                from "Clients"
                where "Login" = @clientLogin
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Query<ClientDto>(selectQuery, new { clientLogin }).FirstOrDefault();
        }

        public bool Update(ClientDto clientDto)
        {
            var updateQuery = """
                update "Clients"
                set "Login" = @Login,
                    "Password" = @Password,
                    "FirstName" = @FirstName,
                    "LastName" = @LastName,
                    "Address" = @Address,
                    "IsAdmin" = @IsAdmin
                where "Id" = @Id
                """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(updateQuery, clientDto) > 0;
        }
    }
}
