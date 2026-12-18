using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;

namespace Marketplace.DataAccess.Dapper.Repositories
{
    public class AdministratorRepositoryDapper : IAdministratorRepository
    {
        public int Create(AdministratorDto administrator)
        {
            var createQuery = """
                insert into "Administrators"
                ("FirstName", "MiddleName", "LastName", "Login", "Age", "Phone", "Password")
                values (@FirstName, @MiddleName, @LastName, @Login, @Age, @Phone, @Password) returning "Id"
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.ExecuteScalar<int>(createQuery, administrator);
        }

        public int CreateProduct(ProductAdministratorDto productAdministrator)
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

        public bool Delete(AdministratorDto administrator)
        {
            var deleteQuery = """
                delete from "Administrators"
                where "Id" = @Id
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(deleteQuery, administrator) > 0;
        }

        public IEnumerable<AdministratorDto> GetAll()
        {
            var query = """
                select "Id", "FirstName", "MiddleName", "LastName", "Login", "Age", "Phone", "Password"
                from "Administrators" 
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Query<AdministratorDto>(query);
        }

        public AdministratorDto GetById(int id)
        {
            var query = """
                select "Id", "FirstName", "MiddleName", "LastName", "Login", "Age", "Phone", "Password"
                from "Administrators" where "Id" = @Id
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.QueryFirstOrDefault<AdministratorDto>(query, new { Id = id });
        }

        public AdministratorDto GetByLoginAndPassword(string login, string password)
        {
            var query = """
                select "Id", "FirstName", "MiddleName", "LastName", "Login", "Age", "Phone", "Password"
                from "Administrators" where "Login" = @Login and "Password" = @Password
                """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.QueryFirstOrDefault<AdministratorDto>(query, new
            {
                Login = login, Password = password
            });
        }

        public bool Update(AdministratorDto administrator)
        {
            var updateQuery = """
        update "Administrators"
        set "FirstName" = @FirstName,
            "MiddleName" = @MiddleName,
            "LastName" = @LastName,
            "Login" = @Login,
            "Age" = @Age,
            "Phone" = @Phone,
            "Password" = @Password
        where "Id" = @Id
        """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            return connection.Execute(updateQuery, administrator) > 0;
        }
    }
}
