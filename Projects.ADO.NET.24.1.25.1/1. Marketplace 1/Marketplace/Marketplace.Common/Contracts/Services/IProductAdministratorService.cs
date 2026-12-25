using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Services
{
    public interface IProductAdministratorService
    {
        int Create(ProductAdministrator productAdministrator);
        IEnumerable<ProductAdministrator> GetAll();
        IEnumerable<ProductAdministrator> GetByOwner(int administratorId);
        bool Delete(ProductAdministrator productAdministrator);
        bool Update(ProductAdministrator productAdministrator);
    }
}
