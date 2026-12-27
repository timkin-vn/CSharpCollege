using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Wpf.ViewModels
{
    public class ClientRegistrationPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;

        private readonly ApplicationData _applicationData;

        private readonly IClientService _clientService;
        private readonly SimplePage _simplePage;

        private RelayCommand _createClientCommand;

        public string Login { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Address { get; set; }

        public Action<string> ErrorMessage { get; set; }

        public ClientRegistrationPageViewModel() { }

        public ClientRegistrationPageViewModel(ContentManager contentManager, 
            ApplicationData applicationData, 
            IClientService clientService,
            SimplePage simplePage)
        {
            _contentManager = contentManager;
            _applicationData = applicationData;
            _clientService = clientService;
            _simplePage = simplePage;
        }

        public RelayCommand CreateClientCommand => _createClientCommand ??
            (_createClientCommand = new RelayCommand(CreateClient));

        private void CreateClient()
        {
            if (string.IsNullOrEmpty(Login) ||
                string.IsNullOrEmpty(FirstName) ||
                string.IsNullOrEmpty(LastName) ||
                string.IsNullOrEmpty(Address))
            {
                ErrorMessage?.Invoke("Заполнены не все поля. Создать клиента невозможно");
                return;
            }

            var client = _clientService.GetByLogin(Login);
            if (client != null)
            {
                ErrorMessage?.Invoke("Клиент с таким логином уже существует. Создать клиента невозможно");
                return;
            }

            var newClient = new Client
            {
                Login = Login,
                FirstName = FirstName,
                LastName = LastName,
                Address = Address,
            };

            var clientId = _clientService.Create(newClient);
            client = _clientService.GetById(clientId);

            _applicationData.Client = client;
            // Отобразить страницу клиента:
            //_contentManager.SetContent(_clientPage);
            _simplePage.Refresh();
            _contentManager.SetContent(_simplePage);
        }
    }
}
