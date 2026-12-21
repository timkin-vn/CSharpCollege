using Marketplace.Common.Contracts.Repositories;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using NpgsqlTypes;

namespace Marketplace.DataAccess.Repositories;

public class AdminRepository : IAdminRepository
{
    public bool IsAdmin(string login)
    {
        const string sql = """
            select "IsAdmin" from "Clients" where lower("Login") = lower(@login)
            """;

        using var connection = Db.Open();
        using var command = new NpgsqlCommand(sql, connection);
        command.AddParam("login", NpgsqlDbType.Text, login);

        var result = command.ExecuteScalar();
        return result is bool isAdmin && isAdmin;
    }
}
