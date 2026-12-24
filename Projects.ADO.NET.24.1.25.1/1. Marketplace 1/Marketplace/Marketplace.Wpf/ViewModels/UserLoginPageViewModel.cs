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
        private readonly CartPage _nextPage; // После входа открываем корзину (или замени на CatalogPage)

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
            CartPage nextPage)
        {
            _contentManager = contentManager;
            _clientService = clientService;
            _applicationData = applicationData;
            _clientRegistrationPage = clientRegistrationPage;
            _nextPage = nextPage;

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

            var client = _clientService.Login(ClientLogin, Password);
            if (client != null)
            {
                _applicationData.Client = client;
                _contentManager.SetContent(_nextPage);
                return;
            }

            MessageBox.Show("Неверный логин или пароль.", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
