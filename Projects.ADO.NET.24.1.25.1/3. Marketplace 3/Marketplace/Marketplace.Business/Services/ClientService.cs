using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Business.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public int Create(Client client)
        {
            return _clientRepository.Create(ToDto(client));
        }

        public bool Delete(int clientId)
        {
            return _clientRepository.Delete(clientId);
        }

        public IEnumerable<Client> GetAll()
        {
            return _clientRepository.GetAll().Select(FromDto).ToList();
        }

        public Client GetById(int clientId)
        {
            return FromDto(_clientRepository.GetById(clientId));
        }

        public Client GetByLogin(string clientLogin)
        {
            return FromDto(_clientRepository.GetByLogin(clientLogin));
        }

        public bool Update(Client client)
        {
            return _clientRepository.Update(ToDto(client));
        }

        private ClientDto ToDto(Client client)
        {
            return new ClientDto
            {
                Id = client.Id,
                Login = client.Login,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Address = client.Address,
            };
        }

        private Client FromDto(ClientDto clientDto)
        {
            if (clientDto == null)
            {
                return null;
            }

            return new Client
            {
                Id = clientDto.Id,
                Login = clientDto.Login,
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Address = clientDto.Address,
            };
        }
    }
}
