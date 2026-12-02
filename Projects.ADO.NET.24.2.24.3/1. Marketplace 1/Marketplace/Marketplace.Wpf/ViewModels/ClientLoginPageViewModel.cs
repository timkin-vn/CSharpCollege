using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Wpf.ViewModels
{
    public class ClientLoginPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;

        private readonly IClientService _clientService;

        internal ClientLoginPage ClientLoginPage { get; set; }

        private RelayCommand _checkUserLogin;

        public ClientLoginPageViewModel() { }

        public ClientLoginPageViewModel(ContentManager contentManager, IClientService clientService)
        {
            _contentManager = contentManager;
            _clientService = clientService;
        }

        public string ClientLogin { get; set; }

        public RelayCommand CheckUserLogin => _checkUserLogin ??
            (_checkUserLogin = new RelayCommand(CheckUser));

        private void CheckUser()
        {
            var client = _clientService.GetByLogin(ClientLogin);
            if (client != null)
            {
                _contentManager.Client = client;
                // Отобразить страницу клиента:
                // _contentManager.SetContent(_clientPage);
                return;
            }

            if (ClientLoginPage.CreateNewClientQuestion())
            {
                // Отобразить страницу регистрации клиента:
                // _contentManager.SetContent(_clientRegistrationPage);
            }
        }
    }
}
