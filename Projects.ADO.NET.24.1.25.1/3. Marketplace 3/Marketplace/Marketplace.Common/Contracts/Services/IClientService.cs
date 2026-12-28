using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Contracts.Services
{
    public interface IClientService
    {
        int Create(Client client);

        IEnumerable<Client> GetAll();

        Client GetById(int clientId);

        Client GetByLogin(string clientLogin);

        bool Update(Client client);

        bool Delete(int clientId);
        
        Client Login(string login, string password);

    }
}
