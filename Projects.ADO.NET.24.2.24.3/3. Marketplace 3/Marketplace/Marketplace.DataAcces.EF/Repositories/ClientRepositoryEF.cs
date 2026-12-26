using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.DataContext;
using Marketplace.DataAcces.EF.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAcces.EF.Repositories
{
    public class ClientRepositoryEF : IClientRepository
    {
        public int Create(ClientDto clientDto)
        {
            using (var db = new MarketplaceContext())
            {
                var client = FromDto(clientDto);
                db.Clients.Add(client);
                db.SaveChanges();
                return client.Id;
            }
        }

        public bool Delete(int clientId)
        {
            using (var db = new MarketplaceContext())
            {
                var client = db.Clients.FirstOrDefault(c => c.Id == clientId);
                if (client == null)
                {
                    return false;
                }

                db.Clients.Remove(client);
                db.SaveChanges();

                return true;
            }
        }

        public IEnumerable<ClientDto> GetAll()
        {
            using (var db = new MarketplaceContext())
            {
                return db.Clients.Select(ToDto).ToList();
            }
        }

        public ClientDto GetById(int clientId)
        {
            using (var db = new MarketplaceContext())
            {
                return ToDto(db.Clients.FirstOrDefault(c => c.Id == clientId));
            }
        }

        public ClientDto GetByLogin(string clientLogin)
        {
            using (var db = new MarketplaceContext())
            {
                return ToDto(db.Clients.FirstOrDefault(c => c.Login == clientLogin));
            }
        }

        public bool Update(ClientDto clientDto)
        {
            using (var db = new MarketplaceContext())
            {
                var client = db.Clients.FirstOrDefault(c => c.Id == clientDto.Id);
                if (client == null)
                {
                    return false;
                }

                client.Login = clientDto.Login;
                client.FirstName = clientDto.FirstName;
                client.LastName = clientDto.LastName;
                client.Address = clientDto.Address;

                db.SaveChanges();
                return true;
            }
        }

        private Client FromDto(ClientDto clientDto)
        {
            return new Client
            {
                Id = clientDto.Id,
                Login = clientDto.Login,
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Address = clientDto.Address,
            };
        }

        private ClientDto ToDto(Client client)
        {
            if (client == null)
            {
                return null;
            }

            return new ClientDto
            {
                Id = client.Id,
                Login = client.Login,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Address = client.Address,
            };
        }
    }
}
