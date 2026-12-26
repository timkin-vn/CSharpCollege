using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class AdministratorLoginPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;
        private readonly IAdministratorService _administratorService;

        private readonly ApplicationData _applicationData;

        private readonly AdministratorRegistrationPage _registrationPage;
        private readonly AdministratorPage _administratorPage;

        private RelayCommand _checkAdministratorLogin;
        public AdministratorLoginPageViewModel()
                {
                    
                }

        public AdministratorLoginPageViewModel(
            ContentManager contentManager,
            IAdministratorService administratorService,
            ApplicationData applicationData,
            AdministratorRegistrationPage registrationPage,
            AdministratorPage administratorPage
            )
        {
            _contentManager = contentManager;
            _administratorService = administratorService;
            _applicationData = applicationData;
            _registrationPage = registrationPage;
            _administratorPage = administratorPage;
        }

        public string AdministratorLogin { get; set; }
        public string AdministratorPassword { get; set; }

        public Func<bool> UserNotFound { get; set; }

        public RelayCommand CheckAdministratorLogin => _checkAdministratorLogin ??= new RelayCommand(CheckUser);

        private void CheckUser()
        {
            var administrator = _administratorService.GetByLoginAndPassword(AdministratorLogin, AdministratorPassword);
            if(administrator != null)
            {
                _applicationData.Administrator = administrator;
                _administratorPage.SetAdministrator(_applicationData.Administrator);
                _contentManager.SetContent(_administratorPage);
                return;
            }
            if(UserNotFound?.Invoke() ?? false)
            {
                _contentManager.SetContent(_registrationPage);
            }
        }
    }
}
