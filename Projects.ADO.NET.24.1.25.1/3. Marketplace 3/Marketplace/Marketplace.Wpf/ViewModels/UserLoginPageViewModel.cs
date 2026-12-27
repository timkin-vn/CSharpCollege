using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Wpf.ViewModels
{
    public class UserLoginPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;

        private readonly IClientService _clientService;

        private readonly ApplicationData _applicationData;

        private readonly ClientRegistrationPage _clientRegistrationPage;

        private readonly SimplePage _simplePage;

        private RelayCommand _checkUserLogin;

        public string ClientLogin { get; set; }

        public Func<bool> UserNotFound { get; set; }

        public UserLoginPageViewModel() { }

        public UserLoginPageViewModel(ContentManager contentManager, 
            IClientService clientService, 
            ApplicationData applicationData,
            ClientRegistrationPage clientRegistrationPage,
            SimplePage simplePage)
        {
            _contentManager = contentManager;
            _clientService = clientService;
            _applicationData = applicationData;
            _clientRegistrationPage = clientRegistrationPage;
            _simplePage = simplePage;
        }

        public RelayCommand CheckUserLogin => _checkUserLogin ??
            (_checkUserLogin = new RelayCommand(CheckUser));

        private void CheckUser()
        {
            var client = _clientService.GetByLogin(ClientLogin);
            if (client != null)
            {
                _applicationData.Client = client;
                // Отобразить страницу клиента:
                // _contentManager.SetContent(_clientPage);
                _simplePage.Refresh();
                _contentManager.SetContent(_simplePage);
                return;
            }

            if (UserNotFound?.Invoke() ?? false)
            {
                // Отобразить страницу регистрации клиента:
                _contentManager.SetContent(_clientRegistrationPage);
            }
        }
    }
}
