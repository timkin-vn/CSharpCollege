using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;

namespace Marketplace.DataAccess.Repositories
{
    public class ProductAdministratorRepository : IProductAdministratorRepository
    {
        public int Create(ProductAdministratorDto productAdministrator)
        {
            const string createQuery = """
            insert into "ProductAdministrators"
            ("ProductId", "AdministratorId", "Date") values
            (@ProductId, @AdministratorId, @Date) returning "Id"
            """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(createQuery, connection);
            command.Parameters.AddWithValue("@ProductId", productAdministrator.ProductId);
            command.Parameters.AddWithValue("@AdministratorId", productAdministrator.AdministratorId);
            command.Parameters.AddWithValue("@Date", productAdministrator.Date);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public bool Update(ProductAdministratorDto productAdministrator)
        {
            const string updateQuery = """
            update "ProductAdministrators"
            set "ProductId" = @ProductId,
                "AdministratorId" = @AdministratorId,
                "Date" = @Date
            where "Id" = @Id
            """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(updateQuery, connection);
            command.Parameters.AddWithValue("@ProductId", productAdministrator.ProductId);
            command.Parameters.AddWithValue("@AdministratorId", productAdministrator.AdministratorId);
            command.Parameters.AddWithValue("@Date", productAdministrator.Date);
            command.Parameters.AddWithValue("@Id", productAdministrator.Id);

            return command.ExecuteNonQuery() > 0;
        }

        public IEnumerable<ProductAdministratorDto> GetAll()
        {
            const string query = """
            select "Id", "ProductId", "AdministratorId", "Date"
            from "ProductAdministrators"
            """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                yield return Map(reader);
            }
        }

        public IEnumerable<ProductAdministratorDto> GetByOwner(int administratorId)
        {
            const string query = """
            select "Id", "ProductId", "AdministratorId", "Date"
            from "ProductAdministrators"
            where "AdministratorId" = @AdministratorId
            """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("@AdministratorId", administratorId);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                yield return Map(reader);
            }
        }

        public bool Delete(ProductAdministratorDto productAdministratorDto)
        {
            const string query = """
            delete from "ProductAdministrators"
            where "Id" = @Id
            """;

            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();

            using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", productAdministratorDto.Id);

            return command.ExecuteNonQuery() > 0;
        }

        private static ProductAdministratorDto Map(NpgsqlDataReader reader)
        {
            return new ProductAdministratorDto
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                AdministratorId = reader.GetInt32(reader.GetOrdinal("AdministratorId")),
                Date = reader.GetDateTime(reader.GetOrdinal("Date"))
            };
        }
    }
}
