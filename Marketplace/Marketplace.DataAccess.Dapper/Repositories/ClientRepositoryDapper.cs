using Dapper;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Dapper.Infrastructure;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class ClientRepositoryDapper : IClientRepository
    {
        public int Create(ClientDto clientDto)
        {
            var insertQuery = """
                insert into "Clients" ("Login", "FirstName", "LastName", "Address")
                values (@Login, @FirstName, @LastName, @Address)
                returning "Id"
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                var insertResult = connection.ExecuteScalar<int>(insertQuery, clientDto);
                return insertResult;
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
                return connection.Execute(deleteQuery, new { clientId, }) > 0;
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
                return connection.Query<ClientDto>(selectQuery).ToList();
            }
        }

        public ClientDto GetById(int clientId)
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
                return connection.Query<ClientDto>(selectQuery, new { clientId, }).FirstOrDefault();
            }
        }

        public ClientDto GetByLogin(string clientLogin)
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
                return connection.Query<ClientDto>(selectQuery, new { clientLogin, }).FirstOrDefault();
            }
        }

        public bool Update(ClientDto clientDto)
        {
            var updateQuery = """
                update "Clients"
                set 
                    "Login" = @Login, 
                    "FirstName" = @FirstName, 
                    "LastName" = @LastName, 
                    "Address" = @Address
                where
                    "Id" = @Id
                """;

            using (var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString()))
            {
                connection.Open();
                return connection.Execute(updateQuery, clientDto) > 0;
            }
        }
    }
}
