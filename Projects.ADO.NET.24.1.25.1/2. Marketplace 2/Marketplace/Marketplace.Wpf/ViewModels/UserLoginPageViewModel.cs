using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System.Windows;

namespace Marketplace.Wpf.ViewModels
{
    public class UserLoginPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;
        private readonly IClientService _clientService;
        private readonly ApplicationData _applicationData;
        private readonly ClientRegistrationPage _clientRegistrationPage;
        private readonly StartPage _nextPage;
        private readonly AdminPage _adminPage;

        public string ClientLogin { get; set; }
        public string Password { get; set; }

        public RelayCommand CheckUserLogin { get; }
        public RelayCommand GoToRegistrationCommand { get; }

        public UserLoginPageViewModel() { }

        public UserLoginPageViewModel(
            ContentManager contentManager,
            IClientService clientService,
            ApplicationData applicationData,
            ClientRegistrationPage clientRegistrationPage,
            StartPage nextPage,
            AdminPage adminPage)
        {
            _contentManager = contentManager;
            _clientService = clientService;
            _applicationData = applicationData;
            _clientRegistrationPage = clientRegistrationPage;
            _nextPage = nextPage;
            _adminPage = adminPage;

            CheckUserLogin = new RelayCommand(LoginUser);
            GoToRegistrationCommand = new RelayCommand(() => _contentManager.SetContent(_clientRegistrationPage));
        }

        private void LoginUser()
        {
            if (string.IsNullOrWhiteSpace(ClientLogin) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Вход для администратора (логин: admin, пароль: admin)
            if (ClientLogin.Trim().ToLower() == "admin" && Password == "admin")
            {
                _applicationData.Client = null;
                _applicationData.IsAdmin = true;

                if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVm)
                    mainVm.RefreshAccountName();

                if (_adminPage?.DataContext is AdminPageViewModel adminVm)
                    adminVm.LoadAll();

                _contentManager.SetContent(_adminPage);
                return;
            }

            // Вход для обычного покупателя
            var client = _clientService.Login(ClientLogin, Password);
            if (client != null)
            {
                _applicationData.IsAdmin = false;
                _applicationData.Client = client;

                if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVm)
                    mainVm.RefreshAccountName();

                if (_nextPage?.DataContext is StartPageViewModel startVm)
                    startVm.LoadProducts();

                _contentManager.SetContent(_nextPage);
                return;
            }

            MessageBox.Show("Неверный логин или пароль.", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
