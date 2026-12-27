using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class AdministratorRegisterPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;
        private readonly ApplicationData _applicationData;
        private IAdministratorService _administratorService;
        private AdministratorPage _administratorPage;

        public Action<string> ErrorMessage;
        private RelayCommand _createAdminitratorCommand;
        public AdministratorRegisterPageViewModel()
        {

        }

        public AdministratorRegisterPageViewModel(ContentManager contentManager, ApplicationData applicationData, IAdministratorService administratorService,
            AdministratorPage administratorPage)
        {
            _contentManager = contentManager;
            _applicationData = applicationData;
            _administratorService = administratorService;
            _administratorPage = administratorPage;
        }

        public RelayCommand CreateAdminitratorCommand => _createAdminitratorCommand ??= new RelayCommand(CreateAdministrator);


        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Login { get; set; }
        public int Age { get; set; }

        public string Phone { get; set; }

        public string Password { get; set; }

        private void CreateAdministrator()
        {
            if (string.IsNullOrWhiteSpace(FirstName)
                || string.IsNullOrWhiteSpace(MiddleName)
                || string.IsNullOrWhiteSpace(LastName)
                || string.IsNullOrWhiteSpace(Login)
                || Age <= 0
                || string.IsNullOrWhiteSpace(Phone)
                || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage?.Invoke("Заполнены не все поля. Создать администратора невозможно");
                return;
            }
            if (Age < 18)
            {
                ErrorMessage?.Invoke("Возрастное ограничение: Для лица не младше 18 лет. Создать администратора невозможно");
                return;
            }
            if(!Regex.IsMatch(Phone, @"^(8|\+7)[\s\-\(]?\d{3}[\s\-\)]?\d{3}[\s\-]?\d{2}[\s\-]?\d{2}$"))
            {
                ErrorMessage?.Invoke("Неверный формат номера. Создать администратора невозможно");
                return;
            }
            var administrator = _administratorService.GetByLoginAndPassword(Login, Password);
            if(administrator != null)
            {
                ErrorMessage?.Invoke("Администратор с логином и паролем уже существует. Создать администратора невозможно");
                return;
            }
            var newAdministrator = new Administrator
            {
                FirstName = FirstName,
                MiddleName = MiddleName,
                LastName = LastName,
                Login = Login,
                Age = Age,
                Phone = Phone,
                Password = Password
            };
            var administratorId = _administratorService.Create(newAdministrator);
            administrator = _administratorService.GetById(administratorId);
            _applicationData.Administrator = administrator;
            _administratorPage.Refresh();
            _contentManager.SetContent(_administratorPage);
        }
    }
}
