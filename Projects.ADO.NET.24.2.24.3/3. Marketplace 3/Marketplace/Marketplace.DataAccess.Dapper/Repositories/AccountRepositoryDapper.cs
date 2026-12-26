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
    public class AccountRepositoryDapper : IAccountRepository
    {
        public (int Id, string? PasswordHash)? FindByLogin(string login)
        {
            using var db = Db.Open();
            var row = db.QueryFirstOrDefault<Credentials>(
                """select "Id", "PasswordHash" from "Clients" where lower("Login") = lower(@login) order by "Id" """, new { login });
            return row == null ? null : (row.Id, row.PasswordHash);
        }

        public int Create(ClientProfile profile, string passwordHash)
        {
            using var db = Db.Open();
            var parameters = new DynamicParameters(profile);
            parameters.Add("hash", passwordHash);
            return db.ExecuteScalar<int>("""
                insert into "Clients" ("Login", "FirstName", "LastName", "Address", "Email", "Phone", "PasswordHash")
                values (@Login, @FirstName, @LastName, @Address, @Email, @Phone, @hash) returning "Id"
                """, parameters);
        }

        public ClientProfile? Get(int clientId)
        {
            using var db = Db.Open();
            return db.QueryFirstOrDefault<ClientProfile>("""
                select "Id", "Login", "FirstName", "LastName", "Address", "Email", "Phone" from "Clients" where "Id" = @clientId
                """, new { clientId });
        }

        public string? GetPasswordHash(int clientId)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<string?>("""select "PasswordHash" from "Clients" where "Id" = @clientId""", new { clientId });
        }

        public bool Update(ClientProfile profile)
        {
            using var db = Db.Open();
            return db.Execute("""
                update "Clients" set "FirstName" = @FirstName, "LastName" = @LastName, "Address" = @Address,
                    "Email" = @Email, "Phone" = @Phone
                where "Id" = @Id
                """, profile) > 0;
        }

        public void SetPasswordHash(int clientId, string passwordHash)
        {
            using var db = Db.Open();
            db.Execute("""update "Clients" set "PasswordHash" = @passwordHash where "Id" = @clientId""",
                new { clientId, passwordHash });
        }

        public bool EmailExists(string email, int excludeClientId)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<bool>(
                """select exists(select 1 from "Clients" where lower("Email") = lower(@email) and "Id" <> @excludeClientId)""",
                new { email, excludeClientId });
        }

        private class Credentials
        {
            public int Id { get; set; }
            public string? PasswordHash { get; set; }
        }
    }
}
