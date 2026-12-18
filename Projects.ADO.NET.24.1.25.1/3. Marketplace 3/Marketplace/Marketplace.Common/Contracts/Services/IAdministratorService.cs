using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Services
{
    public interface IAdministratorService
    {
        int Create(Administrator administrator);

        IEnumerable<Administrator> GetAll();

        Administrator GetById(int id);

        Administrator GetByLoginAndPassword(string login, string password);

        bool Update(Administrator administrator);

        bool Delete(Administrator administrator);
    }
}
