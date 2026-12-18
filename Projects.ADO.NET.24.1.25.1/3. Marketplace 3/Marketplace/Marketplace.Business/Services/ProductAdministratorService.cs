using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;

namespace Marketplace.Business.Services
{
    public class ProductAdministratorService : IProductAdministratorService
    {
        readonly IProductAdministratorRepository _productAdministratorRepository;

        public ProductAdministratorService(IProductAdministratorRepository productAdministratorRepository)
        {
            _productAdministratorRepository = productAdministratorRepository;
        }
        ProductAdministrator FromDto(ProductAdministratorDto dto) =>
            dto != null ? new ProductAdministrator
            {
                Id = dto.Id,
                ProductId = dto.ProductId,
                AdministratorId = dto.AdministratorId,
                Date = dto.Date,
            } : null;

        ProductAdministratorDto ToDto(ProductAdministrator productAdministrator) =>
            new ProductAdministratorDto
            {
                Id = productAdministrator.Id,
                ProductId = productAdministrator.ProductId,
                AdministratorId = productAdministrator.AdministratorId,
                Date = productAdministrator.Date,
            };

        public int Create(ProductAdministrator productAdministrator) =>
            _productAdministratorRepository.Create(ToDto(productAdministrator));

        public IEnumerable<ProductAdministrator> GetAll() =>
            _productAdministratorRepository.GetAll().Select(FromDto);

        public IEnumerable<ProductAdministrator> GetByOwner(int administratorId) =>
            _productAdministratorRepository.GetByOwner(administratorId).Select(FromDto);

        public bool Delete(ProductAdministrator productAdministrator) =>
            _productAdministratorRepository.Delete(ToDto(productAdministrator));

        public bool Update(ProductAdministrator productAdministrator) =>
            _productAdministratorRepository.Update(ToDto(productAdministrator));
    }
}
