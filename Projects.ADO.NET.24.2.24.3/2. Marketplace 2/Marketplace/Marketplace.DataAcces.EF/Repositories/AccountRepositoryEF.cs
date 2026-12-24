using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAcces.EF.DataContext;
using Marketplace.DataAcces.EF.Entities;
using Microsoft.EntityFrameworkCore;
using ProductCount = Marketplace.DataAcces.EF.Entities.ProductCount;
using ProductPrice = Marketplace.DataAcces.EF.Entities.ProductPrice;
using ProductImage = Marketplace.DataAcces.EF.Entities.ProductImage;
using ProductCharacteristic = Marketplace.DataAcces.EF.Entities.ProductCharacteristic;
using Client = Marketplace.DataAcces.EF.Entities.Client;
using Product = Marketplace.DataAcces.EF.Entities.Product;
using ProductCategory = Marketplace.DataAcces.EF.Entities.ProductCategory;
using Order = Marketplace.DataAcces.EF.Entities.Order;
using OrderProduct = Marketplace.DataAcces.EF.Entities.OrderProduct;
using OrderStatus = Marketplace.DataAcces.EF.Entities.OrderStatus;

namespace Marketplace.DataAcces.EF.Repositories
{
    public class AccountRepositoryEF : IAccountRepository
    {
        public (int Id, string? PasswordHash)? FindByLogin(string login)
        {
            using var db = new MarketplaceContext();
            var value = login.ToLower();
            var client = db.Clients.FirstOrDefault(c => c.Login.ToLower() == value);
            return client == null ? null : (client.Id, client.PasswordHash);
        }

        public int Create(ClientProfile profile, string passwordHash)
        {
            using var db = new MarketplaceContext();
            var client = new Client { Login = profile.Login, PasswordHash = passwordHash };
            Copy(profile, client);
            db.Clients.Add(client);
            db.SaveChanges();
            return client.Id;
        }

        public ClientProfile? Get(int clientId)
        {
            using var db = new MarketplaceContext();
            var c = db.Clients.FirstOrDefault(x => x.Id == clientId);
            return c == null
                ? null
                : new ClientProfile
                {
                    Id = c.Id, Login = c.Login, FirstName = c.FirstName, LastName = c.LastName,
                    Address = c.Address, Email = c.Email, Phone = c.Phone,
                };
        }

        public string? GetPasswordHash(int clientId)
        {
            using var db = new MarketplaceContext();
            return db.Clients.FirstOrDefault(c => c.Id == clientId)?.PasswordHash;
        }

        public bool Update(ClientProfile profile)
        {
            using var db = new MarketplaceContext();
            var client = db.Clients.FirstOrDefault(c => c.Id == profile.Id);
            if (client == null)
            {
                return false;
            }

            Copy(profile, client);
            db.SaveChanges();
            return true;
        }

        public void SetPasswordHash(int clientId, string passwordHash)
        {
            using var db = new MarketplaceContext();
            db.Clients.First(c => c.Id == clientId).PasswordHash = passwordHash;
            db.SaveChanges();
        }

        public bool EmailExists(string email, int excludeClientId)
        {
            using var db = new MarketplaceContext();
            var value = email.ToLower();
            return db.Clients.Any(c => c.Email.ToLower() == value && c.Id != excludeClientId);
        }

        private static void Copy(ClientProfile from, Client to)
        {
            to.FirstName = from.FirstName;
            to.LastName = from.LastName;
            to.Address = from.Address;
            to.Email = from.Email;
            to.Phone = from.Phone;
        }
    }
}
