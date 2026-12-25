using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Marketplace.DataAccess.Dapper.Infrastructure
{
    internal static class Db
    {
        public static NpgsqlConnection Open()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettingsdapper.json")
                .Build();
            var connection = new NpgsqlConnection(config.GetConnectionString("Main"));
            connection.Open();
            return connection;
        }
    }
}
