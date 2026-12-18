using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.Dtos;

namespace Marketplace.Common.Contracts.Repositories
{
    public interface IAdministratorRepository
    {
        int Create(AdministratorDto administrator);

        IEnumerable<AdministratorDto> GetAll();


        AdministratorDto GetById(int id);

        AdministratorDto GetByLoginAndPassword(string login, string password);

        bool Update(AdministratorDto administrator);

        bool Delete(AdministratorDto administrator);
    }
}
