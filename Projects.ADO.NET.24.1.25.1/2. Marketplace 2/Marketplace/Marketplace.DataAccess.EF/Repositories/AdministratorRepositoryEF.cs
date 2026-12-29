using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.EF.DataContext;
using Marketplace.DataAccess.EF.Entities;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.DataAccess.EF.Repositories
{
    public class AdministratorRepositoryEF : IAdministratorRepository
    {
        public int Create(AdministratorDto administrator)
        {
            using var context = new MarketplaceContext();
            var entity = FromDto(administrator);
            context.Administrators.Add(entity);
            context.SaveChanges();
            return entity.Id;
        }

        public bool Delete(AdministratorDto administrator)
        {
            using var context = new MarketplaceContext();
            var entity = context.Administrators.Find(administrator.Id);
            if (entity is null) return false;
            context.Administrators.Remove(entity);
            context.SaveChanges();
            return true;
        }

        public IEnumerable<AdministratorDto> GetAll()
        {
            using var context = new MarketplaceContext();
            return context.Administrators
                .AsNoTracking()
                .Select(a => ToDto(a));
        }

        public AdministratorDto GetById(int id)
        {
            using var context = new MarketplaceContext();
            var query = from a in context.Administrators
                        where a.Id == id
                        select a;
            var result = query.FirstOrDefault();
            if (result == null) return null;
            return ToDto(result);

        }

        public AdministratorDto GetByLoginAndPassword(string login, string password)
        {
            using var context = new MarketplaceContext();
            var query = from a in context.Administrators
                        where a.Login == login && a.Password == password
                        select a;
            var result = query.FirstOrDefault();
            if (result == null) return null;
            return ToDto(result);
        }

        public bool Update(AdministratorDto administrator)
        {
            using var context = new MarketplaceContext();
            var entity = context.Administrators.Find(administrator.Id);
            if (entity is null) return false;
            entity.FirstName = administrator.FirstName;
            entity.MiddleName = administrator.MiddleName;
            entity.LastName = administrator.LastName;
            entity.Login = administrator.Login;
            entity.Age = administrator.Age;
            entity.Phone = administrator.Phone;
            entity.Password = administrator.Password;
            context.SaveChanges();
            return true;
        }

        private static AdministratorDto ToDto(Administrator administrator) => administrator is null ? null : new()
        {
            Id = administrator.Id,
            FirstName = administrator.FirstName,
            MiddleName = administrator.MiddleName,
            LastName = administrator.LastName,
            Login = administrator.Login,
            Age = administrator.Age,
            Phone = administrator.Phone,
            Password = administrator.Password,
        };
        private static Administrator FromDto(AdministratorDto administrator) => administrator is null ? null : new()
        {
            Id = administrator.Id,
            FirstName = administrator.FirstName,
            MiddleName = administrator.MiddleName,
            LastName = administrator.LastName,
            Login = administrator.Login,
            Age = administrator.Age,
            Phone = administrator.Phone,
            Password = administrator.Password,
        };
    }
}
