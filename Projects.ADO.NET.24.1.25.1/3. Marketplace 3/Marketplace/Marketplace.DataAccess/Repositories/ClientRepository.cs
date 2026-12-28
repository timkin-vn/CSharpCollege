using Dapper;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;

namespace Marketplace.DataAccess.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private static NpgsqlConnection CreateConnection()
            => new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());

        public int Create(ClientDto clientDto)
        {
            const string sql = """
                insert into "Clients" ("Login", "FirstName", "LastName", "Address")
                values (@Login, @FirstName, @LastName, @Address)
                returning "Id"
                """;

            using var connection = CreateConnection();
            return connection.ExecuteScalar<int>(sql, clientDto);
        }

        public bool Delete(int clientId)
        {
            const string sql = """
                delete from "Clients" where "Id" = @clientId
                """;

            using var connection = CreateConnection();
            return connection.Execute(sql, new { clientId }) == 1;
        }

        public IEnumerable<ClientDto> GetAll()
        {
            const string sql = """
                select "Id", "Login", "FirstName", "LastName", "Address"
                from "Clients"
                """;

            using var connection = CreateConnection();
            return connection.Query<ClientDto>(sql).ToList();
        }

        public ClientDto GetById(int clientId)
        {
            const string sql = """
                select "Id", "Login", "FirstName", "LastName", "Address"
                from "Clients"
                where "Id" = @clientId
                """;

            using var connection = CreateConnection();
            return connection.QuerySingleOrDefault<ClientDto>(sql, new { clientId })!;
        }

        public ClientDto GetByLogin(string clientLogin)
        {
            const string sql = """
                select "Id", "Login", "FirstName", "LastName", "Address"
                from "Clients"
                where "Login" = @clientLogin
                """;

            using var connection = CreateConnection();
            return connection.QuerySingleOrDefault<ClientDto>(sql, new { clientLogin })!;
        }

        public bool Update(ClientDto clientDto)
        {
            const string sql = """
                update "Clients"
                set "Login" = @Login,
                    "FirstName" = @FirstName,
                    "LastName" = @LastName,
                    "Address" = @Address
                where "Id" = @Id
                """;

            using var connection = CreateConnection();
            return connection.Execute(sql, clientDto) == 1;
        }
    }
}