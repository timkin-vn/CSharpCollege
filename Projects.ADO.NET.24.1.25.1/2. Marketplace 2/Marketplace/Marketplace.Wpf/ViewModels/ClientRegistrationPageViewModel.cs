using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Windows;

namespace Marketplace.Wpf.ViewModels
{
    public class ClientRegistrationPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;
        private readonly ApplicationData _applicationData;
        private readonly IClientService _clientService;
        private readonly IServiceProvider _serviceProvider;

        public string Login { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }

        public RelayCommand CreateClientCommand { get; }
        public RelayCommand BackToLoginCommand { get; }

        public ClientRegistrationPageViewModel() { }

        public ClientRegistrationPageViewModel(
            ContentManager contentManager,
            ApplicationData applicationData,
            IClientService clientService,
            IServiceProvider serviceProvider)
        {
            _contentManager = contentManager;
            _applicationData = applicationData;
            _clientService = clientService;
            _serviceProvider = serviceProvider;

            CreateClientCommand = new RelayCommand(CreateClient);
            BackToLoginCommand = new RelayCommand(GoToLogin);
        }

        private void CreateClient()
        {
            if (string.IsNullOrWhiteSpace(Login) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(FirstName) ||
                string.IsNullOrWhiteSpace(LastName) ||
                string.IsNullOrWhiteSpace(Address))
            {
                MessageBox.Show("Заполнены не все поля. Создать клиента невозможно.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var newClient = new Client
                {
                    Login = Login,
                    Password = Password,
                    FirstName = FirstName,
                    LastName = LastName,
                    Address = Address,
                };

                var clientId = _clientService.Create(newClient);
                var client = _clientService.GetById(clientId);

                _applicationData.IsAdmin = false;
                _applicationData.Client = client;

                if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVm)
                    mainVm.RefreshAccountName();

                MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                var startPage = (StartPage)_serviceProvider.GetService(typeof(StartPage));
                if (startPage?.DataContext is StartPageViewModel startVm)
                    startVm.LoadProducts();

                _contentManager.SetContent(startPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка регистрации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GoToLogin()
        {
            var loginPage = (UserLoginPage)_serviceProvider.GetService(typeof(UserLoginPage));
            _contentManager.SetContent(loginPage);
        }
    }
}
