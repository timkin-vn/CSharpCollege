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
    public class AdminRepositoryDapper : IAdminRepository
    {
        public bool IsAdmin(string login)
        {
            using var db = Db.Open();
            return db.ExecuteScalar<bool>(
                """select exists(select 1 from "Clients" where "IsAdmin" and lower("Login") = lower(@login))""", new { login });
        }
    }
}
