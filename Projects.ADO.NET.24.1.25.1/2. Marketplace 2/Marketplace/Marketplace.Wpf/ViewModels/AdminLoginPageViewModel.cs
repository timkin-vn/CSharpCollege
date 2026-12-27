using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Windows;

namespace Marketplace.Wpf.ViewModels
{
    public class AdminLoginPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;
        private readonly IClientService _clientService;
        private readonly ApplicationData _applicationData;
        private readonly AdminPage _adminPage;
        private readonly IServiceProvider _serviceProvider;

        public string AdminLogin { get; set; }
        public string Password { get; set; }

        public RelayCommand LoginAdminCommand { get; }
        public RelayCommand BackToClientLoginCommand { get; }

        public AdminLoginPageViewModel() { }

        public AdminLoginPageViewModel(
            ContentManager contentManager,
            IClientService clientService,
            ApplicationData applicationData,
            AdminPage adminPage,
            IServiceProvider serviceProvider)
        {
            _contentManager = contentManager;
            _clientService = clientService;
            _applicationData = applicationData;
            _adminPage = adminPage;
            _serviceProvider = serviceProvider;

            LoginAdminCommand = new RelayCommand(LoginAdmin);
            BackToClientLoginCommand = new RelayCommand(() =>
            {
                var userLogin = (UserLoginPage)_serviceProvider.GetService(typeof(UserLoginPage));
                _contentManager.SetContent(userLogin);
            });
        }

        private void LoginAdmin()
        {
            if (string.IsNullOrWhiteSpace(AdminLogin) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Введите логин и пароль администратора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var account = _clientService.Login(AdminLogin, Password);
            if (account != null && account.IsAdmin)
            {
                _applicationData.Client = account;
                _applicationData.IsAdmin = true;
                _applicationData.AdminName = $"{account.FirstName} {account.LastName}";

                if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVm)
                    mainVm.RefreshAccountName();

                if (_adminPage?.DataContext is AdminPageViewModel adminVm)
                    adminVm.LoadAll();

                _contentManager.SetContent(_adminPage);
            }
            else
            {
                MessageBox.Show("Неверный логин/пароль или у учётной записи нет прав администратора.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
