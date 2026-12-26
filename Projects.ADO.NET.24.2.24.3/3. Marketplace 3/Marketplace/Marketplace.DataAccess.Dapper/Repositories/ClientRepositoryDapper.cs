using System.Data;
using Dapper;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;
using Marketplace.DataAccess.Dapper.Infrastructure;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class ClientRepositoryDapper : IClientRepository
    {
        private const string Select = """select "Id", "Login", "FirstName", "LastName", "Address" from "Clients" """;

        public int Create(ClientDto clientDto)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<int>("""
                insert into "Clients" ("Login", "FirstName", "LastName", "Address")
                values (@Login, @FirstName, @LastName, @Address) returning "Id"
                """, clientDto);
        }

        public ClientDto GetById(int clientId)
        {
            using var db = Db.Open();
            return db.QueryFirstOrDefault<ClientDto>(Select + """where "Id" = @clientId""", new { clientId })!;
        }

        public ClientDto GetByLogin(string clientLogin)
        {
            using var db = Db.Open();
            return db.QueryFirstOrDefault<ClientDto>(Select + """where "Login" = @clientLogin""", new { clientLogin })!;
        }

        public IEnumerable<ClientDto> GetAll()
        {
            using var db = Db.Open();
            return db.Query<ClientDto>(Select + """order by "Id" """).ToList();
        }

        public bool Update(ClientDto clientDto)
        {
            using var db = Db.Open();
            return db.Execute("""
                update "Clients" set "Login" = @Login, "FirstName" = @FirstName, "LastName" = @LastName, "Address" = @Address
                where "Id" = @Id
                """, clientDto) > 0;
        }

        public bool Delete(int clientId)
        {
            using var db = Db.Open();
            return db.Execute("""delete from "Clients" where "Id" = @clientId""", new { clientId }) > 0;
        }
    }
}
