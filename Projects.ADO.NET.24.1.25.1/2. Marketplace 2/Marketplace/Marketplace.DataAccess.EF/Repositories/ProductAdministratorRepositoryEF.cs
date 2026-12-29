
using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.DataAccess.EF.DataContext;
using Marketplace.DataAccess.EF.Entities;

namespace Marketplace.DataAccess.EF.Repositories
{
    public class ProductAdministratorRepositoryEF : IProductAdministratorRepository
    {
        public int Create(ProductAdministratorDto productAdministrator)
        {
            using var context = new MarketplaceContext();
            var entity = FromDto(productAdministrator);
            context.ProductAdministrators.Add(entity);
            context.SaveChanges();
            return entity.Id;
        }

        public bool Delete(ProductAdministratorDto productAdministratorDto)
        {
            using var context = new MarketplaceContext();
            var entity = context.ProductAdministrators.Find(productAdministratorDto.Id);
            if (entity is null) return false;
            context.ProductAdministrators.Remove(entity);
            context.SaveChanges();
            return true;
        }

        public IEnumerable<ProductAdministratorDto> GetAll()
        {
            using var context = new MarketplaceContext();
            return from pa in context.ProductAdministrators
                   select ToDto(pa);
        }

        public IEnumerable<ProductAdministratorDto> GetByOwner(int administratorId)
        {
            using (var context = new MarketplaceContext())
            {
                return from pa in context.ProductAdministrators
                       where pa.AdministratorId == administratorId
                       select ToDto(pa);
            }
        }

        public bool Update(ProductAdministratorDto productAdministrator)
        {
            using var context = new MarketplaceContext();
            var entity = context.ProductAdministrators.Find(productAdministrator.Id);
            if(entity is null) return false;
            entity.Id = productAdministrator.Id;
            entity.AdministratorId = productAdministrator.AdministratorId;
            entity.ProductId = productAdministrator.ProductId;
            entity.Date = productAdministrator.Date;
            return context.SaveChanges() > 0;
        }
        private static ProductAdministratorDto ToDto(ProductAdministrator productAdministrator) => productAdministrator is null ? null : new()
        {
            Id = productAdministrator.Id,
            AdministratorId = productAdministrator.AdministratorId,
            ProductId = productAdministrator.ProductId,
            Date = productAdministrator.Date,
        };
        private static ProductAdministrator FromDto(ProductAdministratorDto productAdministrator) => productAdministrator is null ? null : new()
        {
            Id = productAdministrator.Id,
            AdministratorId = productAdministrator.AdministratorId,
            ProductId = productAdministrator.ProductId,
            Date = productAdministrator.Date,
        };
    }
}
