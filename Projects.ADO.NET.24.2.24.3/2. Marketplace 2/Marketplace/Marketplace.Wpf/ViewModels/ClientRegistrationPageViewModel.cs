using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;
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

        private readonly IAccountService _accountService;

        private readonly ClientShellPage _clientShellPage;

        private RelayCommand _createClientCommand;

        public ClientRegistrationPageViewModel() { }

        public ClientRegistrationPageViewModel(ContentManager contentManager, IAccountService accountService, ClientShellPage clientShellPage)
        {
            _contentManager = contentManager;
            _accountService = accountService;
            _clientShellPage = clientShellPage;
        }

        public string Login { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Address { get; set; }

        public string Password { get; set; } = string.Empty;

        internal Action ClearPassword;

        public Action<string> ErrorMessage { get; set; }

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

            try
            {
                _accountService.Register(new ClientProfile
                {
                    Login = Login,
                    FirstName = FirstName,
                    LastName = LastName,
                    Address = Address,
                }, Password);

                ClearPassword?.Invoke();
                _contentManager.SetContent(_clientShellPage);
                _clientShellPage.Start();
            }
            catch (ServiceValidationException e)
            {
                ErrorMessage?.Invoke(e.Message);
            }
            catch (Exception)
            {
                ErrorMessage?.Invoke("Не удалось создать клиента. Проверьте подключение к базе данных.");
            }
        }
    }
}
