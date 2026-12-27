using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.Infrastructure;
using Npgsql;
using NpgsqlTypes;

namespace Marketplace.DataAccess.Repositories
{
    public class AdministratorRepository : IAdministratorRepository
    {
        public int Create(AdministratorDto administrator)
        {
            var createQuery = """
            insert into "Administrators"
            ("FirstName", "MiddleName", "LastName", "Login", "Age", "Phone", "Password")
            values (@FirstName, @MiddleName, @LastName, @Login, @Age, @Phone, @Password)
            returning "Id"
            """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(createQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("FirstName", administrator.FirstName);
            command.Parameters.AddWithValue("MiddleName", administrator.MiddleName ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("LastName", administrator.LastName);
            command.Parameters.AddWithValue("Age", administrator.Age);
            command.Parameters.AddWithValue("Login", administrator.Login);
            command.Parameters.AddWithValue("Phone", administrator.Phone ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("Password", administrator.Password);
            var insertResult = command.ExecuteScalar();
            return Convert.ToInt32(insertResult);
        }

        public bool Delete(AdministratorDto administrator)
        {
            const string deleteQuery = """
            delete from "Administrators"
            where "Id" = @Id
            """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(deleteQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("Id", administrator.Id);
            var affected = command.ExecuteNonQuery();
            return affected > 0;
        }

        public IEnumerable<AdministratorDto> GetAll()
        {
            const string getAllQuery = """
            select "Id", "FirstName", "MiddleName", "LastName", "Login", "Age", "Phone", "Password"
            from "Administrators"
            """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(getAllQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            using var reader = command.ExecuteReader();
            var result = new List<AdministratorDto>();
            while (reader.Read())
            {
                result.Add(MapFromReader(reader));
            }
            return result;
        }

        public AdministratorDto GetById(int id)
        {
            const string getByIdQuery = """
            select "Id", "FirstName", "MiddleName", "LastName", "Login", "Age", "Phone", "Password"
            from "Administrators"
            where "Id" = @Id
            """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(getByIdQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("Id", id);
            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }
            return MapFromReader(reader);
        }

        public AdministratorDto GetByLoginAndPassword(string login, string password)
        {
            const string getByLoginQuery = """
            select "Id", "FirstName", "MiddleName", "LastName", "Login", "Age", "Phone", "Password"
            from "Administrators"
            where "Login" = @Login
            """;
            using var connection = new NpgsqlConnection(ConnectionStringFactory.GetConnectionString());
            connection.Open();
            using var command = new NpgsqlCommand(getByLoginQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };

            // имя совпадает с @Login в тексте запроса — по регистру, символ в символ
            var loginParam = command.Parameters.Add("Login", NpgsqlDbType.Varchar);
            loginParam.Value = login ?? (object)DBNull.Value;

            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            var admin = MapFromReader(reader);

            // пароль проверяется в коде, не в SQL: в базе должен лежать хеш, а не plain-text
            if (!VerifyPassword(password, admin.Password))
            {
                return null;
            }

            return admin;
        }

        public bool Update(AdministratorDto administrator)
        {
            const string updateQuery = """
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
            using var command = new NpgsqlCommand(updateQuery, connection)
            {
                CommandType = System.Data.CommandType.Text
            };
            command.Parameters.AddWithValue("Id", administrator.Id);
            command.Parameters.AddWithValue("FirstName", administrator.FirstName);
            command.Parameters.AddWithValue("MiddleName", administrator.MiddleName ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("LastName", administrator.LastName);
            command.Parameters.AddWithValue("Age", administrator.Age);
            command.Parameters.AddWithValue("Login", administrator.Login);
            command.Parameters.AddWithValue("Phone", administrator.Phone ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("Password", administrator.Password);
            var affected = command.ExecuteNonQuery();
            return affected > 0;
        }

        private static AdministratorDto MapFromReader(NpgsqlDataReader reader)
        {
            return new AdministratorDto
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                MiddleName = reader.IsDBNull(reader.GetOrdinal("MiddleName"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("MiddleName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                Login = reader.GetString(reader.GetOrdinal("Login")),
                Age = reader.GetInt32(reader.GetOrdinal("Age")),
                Phone = reader.IsDBNull(reader.GetOrdinal("Phone"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Phone")),
                Password = reader.GetString(reader.GetOrdinal("Password"))
            };
        }

        private static bool VerifyPassword(string input, string stored)
        {
            // пока в базе plain-text — прямое сравнение; при появлении хеша
            // меняется только эта строка (BCrypt.Verify / Argon2), SQL не трогается
            return string.Equals(input, stored, StringComparison.Ordinal);
        }
    }
}