using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Windows;

namespace Marketplace.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;
        private readonly ApplicationData _applicationData;
        private readonly StartPage _startPage;
        private readonly CartPage _cartPage;
        private readonly OrdersPage _ordersPage;
        private readonly UserLoginPage _userLoginPage;
        private readonly ProfilePage _profilePage;
        private readonly AdminPage _adminPage;

        public bool IsAdmin => _applicationData?.IsAdmin ?? false;
        public bool IsNotAdmin => !IsAdmin;

        public string AccountDisplayName => _applicationData?.IsAdmin == true
            ? (!string.IsNullOrWhiteSpace(_applicationData.AdminName) ? $"Админ: {_applicationData.AdminName}" : "Администратор")
            : _applicationData?.Client != null
                ? $"{_applicationData.Client.FirstName} {_applicationData.Client.LastName}"
                : "Войти";

        public RelayCommand ToStartPage { get; }
        public RelayCommand ToCartPage { get; }
        public RelayCommand ToOrdersPage { get; }
        public RelayCommand ToAdminPage { get; }
        public RelayCommand ToAccountCommand { get; }

        public MainWindowViewModel() { }

        public MainWindowViewModel(
            ContentManager contentManager,
            ApplicationData applicationData,
            StartPage startPage,
            CartPage cartPage,
            OrdersPage ordersPage,
            UserLoginPage userLoginPage,
            ProfilePage profilePage,
            AdminPage adminPage)
        {
            _contentManager = contentManager;
            _applicationData = applicationData;
            _startPage = startPage;
            _cartPage = cartPage;
            _ordersPage = ordersPage;
            _userLoginPage = userLoginPage;
            _profilePage = profilePage;
            _adminPage = adminPage;

            ToStartPage = new RelayCommand(() =>
            {
                try
                {
                    if (_startPage?.DataContext is StartPageViewModel vm)
                    {
                        vm.LoadProducts();
                    }
                    _contentManager?.SetContent(_startPage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при переходе на главную", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });

            ToCartPage = new RelayCommand(() =>
            {
                try
                {
                    if (_cartPage?.DataContext is CartPageViewModel vm)
                    {
                        vm.RefreshTotals();
                    }
                    _contentManager?.SetContent(_cartPage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при открытии корзины", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });

            ToOrdersPage = new RelayCommand(() =>
            {
                try
                {
                    if (_ordersPage?.DataContext is OrdersPageViewModel vm)
                    {
                        vm.LoadOrders();
                    }
                    _contentManager?.SetContent(_ordersPage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при загрузке заказов", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });

            ToAdminPage = new RelayCommand(() =>
            {
                try
                {
                    if (_adminPage?.DataContext is AdminPageViewModel vm)
                    {
                        vm.LoadAll();
                    }
                    _contentManager?.SetContent(_adminPage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при открытии админ-панели", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });

            ToAccountCommand = new RelayCommand(() =>
            {
                try
                {
                    if (_applicationData?.IsAdmin == true)
                    {
                        var res = MessageBox.Show(
                            "Вы вошли как Администратор.\n\nВыйти из режима администратора?",
                            "Администратор",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);

                        if (res == MessageBoxResult.Yes)
                        {
                            _applicationData.IsAdmin = false;
                            _applicationData.AdminName = null;
                            _applicationData.Client = null;
                            RefreshAccountName();
                            if (_startPage?.DataContext is StartPageViewModel startVm)
                                startVm.LoadProducts();
                            _contentManager?.SetContent(_startPage);
                        }
                        return;
                    }

                    if (_applicationData?.Client != null)
                    {
                        if (_profilePage?.DataContext is ProfilePageViewModel vm)
                        {
                            vm.RefreshProfile();
                        }
                        _contentManager?.SetContent(_profilePage);
                    }
                    else
                    {
                        _contentManager?.SetContent(_userLoginPage);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка аккаунта", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });
        }

        public void RefreshAccountName()
        {
            OnPropertyChanged(nameof(AccountDisplayName));
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(IsNotAdmin));
        }
    }
}
