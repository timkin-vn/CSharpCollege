using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Windows;

namespace Marketplace.Wpf.ViewModels
{
    public class UserLoginPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;
        private readonly IClientService _clientService;
        private readonly ApplicationData _applicationData;
        private readonly ClientRegistrationPage _clientRegistrationPage;
        private readonly AdminLoginPage _adminLoginPage;
        private readonly IServiceProvider _serviceProvider;

        public string ClientLogin { get; set; }
        public string Password { get; set; }

        public RelayCommand CheckUserLogin { get; }
        public RelayCommand GoToRegistrationCommand { get; }
        public RelayCommand GoToAdminLoginCommand { get; }

        public UserLoginPageViewModel() { }

        public UserLoginPageViewModel(
            ContentManager contentManager,
            IClientService clientService,
            ApplicationData applicationData,
            ClientRegistrationPage clientRegistrationPage,
            AdminLoginPage adminLoginPage,
            IServiceProvider serviceProvider)
        {
            _contentManager = contentManager;
            _clientService = clientService;
            _applicationData = applicationData;
            _clientRegistrationPage = clientRegistrationPage;
            _adminLoginPage = adminLoginPage;
            _serviceProvider = serviceProvider;

            CheckUserLogin = new RelayCommand(LoginUser);
            GoToRegistrationCommand = new RelayCommand(() => _contentManager.SetContent(_clientRegistrationPage));
            GoToAdminLoginCommand = new RelayCommand(() => _contentManager.SetContent(_adminLoginPage));
        }

        private void LoginUser()
        {
            if (string.IsNullOrWhiteSpace(ClientLogin) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var client = _clientService.Login(ClientLogin, Password);
            if (client != null)
            {
                _applicationData.IsAdmin = client.IsAdmin;
                _applicationData.Client = client;

                if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVm)
                    mainVm.RefreshAccountName();

                var startPage = (StartPage)_serviceProvider.GetService(typeof(StartPage));
                if (startPage?.DataContext is StartPageViewModel startVm)
                    startVm.LoadProducts();

                _contentManager.SetContent(startPage);
                return;
            }

            MessageBox.Show("Неверный логин или пароль.", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
