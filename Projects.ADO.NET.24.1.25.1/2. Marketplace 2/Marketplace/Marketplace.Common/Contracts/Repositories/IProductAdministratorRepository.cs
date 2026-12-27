using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.Dtos;

namespace Marketplace.Common.Contracts.Repositories
{
    public interface IProductAdministratorRepository
    {
        int Create(ProductAdministratorDto productAdministrator);
        bool Update(ProductAdministratorDto productAdministrator);
        IEnumerable<ProductAdministratorDto> GetAll();
        IEnumerable<ProductAdministratorDto> GetByOwner(int administratorId);
        bool Delete(ProductAdministratorDto productAdministratorDto);
    }
}
