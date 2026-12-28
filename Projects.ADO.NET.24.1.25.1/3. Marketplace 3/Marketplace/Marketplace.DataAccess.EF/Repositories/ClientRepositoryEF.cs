using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.EF.DataContext;
using Marketplace.DataAccess.EF.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.DataAccess.EF.Repositories
{
    public class ClientRepositoryEF : IClientRepository
    {
        public int Create(ClientDto clientDto)
        {
            using (var context = new MarketplaceContext())
            {
                var client = FromDto(clientDto);
                context.Clients.Add(client);
                context.SaveChanges();

                return client.Id;
            }
        }

        public bool Delete(int clientId)
        {
            using (var context = new MarketplaceContext())
            {
                var client = context.Clients.FirstOrDefault(c => c.Id == clientId);
                if (client == null)
                {
                    return false;
                }

                context.Clients.Remove(client);
                context.SaveChanges();

                return true;
            }
        }

        public IEnumerable<ClientDto> GetAll()
        {
            using (var context = new MarketplaceContext())
            {
                return context.Clients.Select(ToDto).ToList();
            }
        }

        public ClientDto GetById(int clientId)
        {
            using (var context = new MarketplaceContext())
            {
                return ToDto(context.Clients.FirstOrDefault(c => c.Id == clientId));
            }
        }

        public ClientDto GetByLogin(string clientLogin)
        {
            using (var context = new MarketplaceContext())
            {
                return ToDto(context.Clients.FirstOrDefault(c => c.Login == clientLogin));
            }
        }

        public bool Update(ClientDto clientDto)
        {
            using (var context = new MarketplaceContext())
            {
                var client = context.Clients.FirstOrDefault(c => c.Id == clientDto.Id);
                if (client == null)
                {
                    return false;
                }

                client.Login = clientDto.Login;
                client.Password = clientDto.Password;
                client.FirstName = clientDto.FirstName;
                client.LastName = clientDto.LastName;
                client.Address = clientDto.Address;
                client.IsAdmin = clientDto.IsAdmin;

                context.SaveChanges();
                return true;
            }
        }

        private Client FromDto(ClientDto clientDto)
        {
            return new Client
            {
                Id = clientDto.Id,
                Login = clientDto.Login,
                Password = clientDto.Password ?? "1234",
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Address = clientDto.Address,
                IsAdmin = clientDto.IsAdmin,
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
                Password = client.Password,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Address = client.Address,
                IsAdmin = client.IsAdmin,
            };
        }
    }
}
