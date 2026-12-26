using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Repositories
{
    public interface IClientRepository
    {
        // CRUD = Create, Read, Update, Delete

        int Create(ClientDto clientDto);

        IEnumerable<ClientDto> GetAll();

        ClientDto GetById(int clientId);

        ClientDto GetByLogin(string clientLogin);

        bool Update(ClientDto clientDto);

        bool Delete(int clientId);
        
    }
}
