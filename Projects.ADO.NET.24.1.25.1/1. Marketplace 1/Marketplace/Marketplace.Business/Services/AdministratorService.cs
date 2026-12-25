using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;

namespace Marketplace.Business.Services
{
    public class AdministratorService : IAdministratorService
    {
        private readonly IAdministratorRepository _administratorRepository;

        public AdministratorService(IAdministratorRepository administratorRepository)
        {
            _administratorRepository = administratorRepository;
        }

        public int Create(Administrator administrator) => _administratorRepository.Create(ToDto(administrator));

        public bool Delete(Administrator administrator) => _administratorRepository.Delete(ToDto(administrator));

        public IEnumerable<Administrator> GetAll() => _administratorRepository.GetAll().Select(FromDto).ToList();

        public Administrator GetById(int id) => FromDto(_administratorRepository.GetById(id));

        public Administrator GetByLoginAndPassword(string login, string password) => FromDto(_administratorRepository.GetByLoginAndPassword(login, password));

        public bool Update(Administrator administrator)
        {
            throw new NotImplementedException();
        }
        private static AdministratorDto ToDto(Administrator administrator) => new AdministratorDto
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
        private static Administrator FromDto(AdministratorDto administrator) => administrator != null ? new Administrator
        {
            Id = administrator.Id,
            FirstName = administrator.FirstName,
            MiddleName = administrator.MiddleName,
            LastName = administrator.LastName,
            Login = administrator.Login,
            Age = administrator.Age,
            Phone = administrator.Phone,
            Password = administrator.Password,
        } : null;
    }
}
