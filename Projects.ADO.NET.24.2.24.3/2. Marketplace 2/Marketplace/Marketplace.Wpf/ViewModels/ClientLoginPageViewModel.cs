using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;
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

        private readonly IAccountService _accountService;

        private readonly ClientRegistrationPage _clientRegistrationPage;

        private readonly ClientShellPage _clientShellPage;

        internal Func<bool> CreateNewClientQuestion;

        internal Action<string> ErrorMessage;

        internal Action ClearPassword;

        private RelayCommand _checkUserLogin;

        public ClientLoginPageViewModel() { }

        public ClientLoginPageViewModel(ContentManager contentManager,
            IAccountService accountService,
            ClientRegistrationPage clientRegistrationPage,
            ClientShellPage clientShellPage)
        {
            _contentManager = contentManager;
            _accountService = accountService;
            _clientRegistrationPage = clientRegistrationPage;
            _clientShellPage = clientShellPage;
        }

        public string ClientLogin { get; set; }

        public string Password { get; set; } = string.Empty;

        public RelayCommand CheckUserLogin => _checkUserLogin ??
            (_checkUserLogin = new RelayCommand(CheckUser));

        private void CheckUser()
        {
            try
            {
                var result = _accountService.SignIn(ClientLogin, Password);
                if (result == SignInResult.Success)
                {
                    ClearPassword?.Invoke();
                    _contentManager.SetContent(_clientShellPage);
                    _clientShellPage.Start();
                }
                else if (result == SignInResult.WrongPassword)
                {
                    ErrorMessage?.Invoke("Неверный пароль.");
                }
                else if (CreateNewClientQuestion?.Invoke() ?? false)
                {
                    _contentManager.SetContent(_clientRegistrationPage);
                }
            }
            catch (ServiceValidationException e)
            {
                ErrorMessage?.Invoke(e.Message);
            }
            catch (Exception)
            {
                ErrorMessage?.Invoke("Не удалось войти. Проверьте подключение к базе данных.");
            }
        }
    }
}
