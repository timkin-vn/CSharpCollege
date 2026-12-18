using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class ProductAdministratorRepositoryDapper : IProductAdministratorRepository
    {
        public int Create(ProductAdministratorDto productAdministrator)
        {
            var createQuery = """
                insert into "ProductAdministrators"
                ("ProductId", "AdministratorId", "Date") values
                (@ProductId, @AdministratorId, @Date) returning "Id"
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.ExecuteScalar<int>(createQuery, productAdministrator);
        }
        public bool Update(ProductAdministratorDto productAdministrator)
        {
            var updateQuery = """
                update "ProductAdministrators"
                set "ProductId" = @ProductId,
                "AdministratorId" = @AdministratorId, "Date" = @Date
                where "Id" = @Id
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(updateQuery, productAdministrator) > 0;
        }
        public IEnumerable<ProductAdministratorDto> GetAll()
        {
            var query = """
                select "Id", "ProductId", "AdministratorId", "Date"
                from "ProductAdministrators"
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Query<ProductAdministratorDto>(query);
        }

        public IEnumerable<ProductAdministratorDto> GetByOwner(int administratorId)
        {
            var query = """
                select "Id", "ProductId", "AdministratorId", "Date"
                from "ProductAdministrators"
                where "AdministratorId" = @AdministratorId
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Query<ProductAdministratorDto>(query, new
            {
                AdministratorId = administratorId
            });
        }
        public bool Delete(ProductAdministratorDto productAdministratorDto)
        {
            var query = """
                delete from "ProductAdministrators"
                where "Id" = @Id;
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(query, productAdministratorDto) > 0;
        }
    }
}
