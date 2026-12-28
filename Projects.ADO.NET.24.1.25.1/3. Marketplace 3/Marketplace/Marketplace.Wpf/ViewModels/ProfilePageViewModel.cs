using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Windows;

namespace Marketplace.Wpf.ViewModels
{
    public class ProfilePageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;
        private readonly ApplicationData _applicationData;
        private readonly IClientService _clientService;
        private readonly StartPage _startPage;

        public string FullName => _applicationData?.Client != null
            ? $"{_applicationData.Client.FirstName} {_applicationData.Client.LastName}"
            : "Гость";

        public string Login => _applicationData?.Client?.Login ?? "";
        public string Address => _applicationData?.Client?.Address ?? "";

        public RelayCommand LogoutCommand { get; }
        public RelayCommand DeleteAccountCommand { get; }

        public ProfilePageViewModel() { }

        public ProfilePageViewModel(
            ContentManager contentManager,
            ApplicationData applicationData,
            IClientService clientService,
            StartPage startPage)
        {
            _contentManager = contentManager;
            _applicationData = applicationData;
            _clientService = clientService;
            _startPage = startPage;

            LogoutCommand = new RelayCommand(Logout);
            DeleteAccountCommand = new RelayCommand(DeleteAccount);
        }

        public void RefreshProfile()
        {
            OnPropertyChanged(nameof(FullName));
            OnPropertyChanged(nameof(Login));
            OnPropertyChanged(nameof(Address));
        }

        private void Logout()
        {
            _applicationData.Client = null;
            _applicationData.ClearCart();
            UpdateHeaderAndGoStart();
        }

        private void DeleteAccount()
        {
            if (_applicationData?.Client == null) return;

            var confirm = MessageBox.Show(
                "Вы уверены, что хотите навсегда удалить свой аккаунт и все связанные заказы?",
                "Удаление аккаунта",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                _clientService.Delete(_applicationData.Client.Id);
                _applicationData.Client = null;
                _applicationData.ClearCart();
                MessageBox.Show("Аккаунт успешно удалён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                UpdateHeaderAndGoStart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении аккаунта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateHeaderAndGoStart()
        {
            if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVm)
                mainVm.RefreshAccountName();

            if (_startPage.DataContext is StartPageViewModel startVm)
                startVm.LoadProducts();

            _contentManager.SetContent(_startPage);
        }
    }
}
