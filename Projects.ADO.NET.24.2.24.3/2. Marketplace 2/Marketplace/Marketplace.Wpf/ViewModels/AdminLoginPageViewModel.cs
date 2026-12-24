using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Marketplace.Wpf.ViewModels
{
    public class AdminLoginPageViewModel : ViewModelBase
    {
        private readonly IAdminSession _session;

        private readonly IServiceProvider _serviceProvider;

        private string _login = string.Empty;

        private string _errorText = string.Empty;

        private RelayCommand? _loginCommand;

        public AdminLoginPageViewModel(IAdminSession session, IServiceProvider serviceProvider)
        {
            _session = session;
            _serviceProvider = serviceProvider;
        }

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        public RelayCommand LoginCommand => _loginCommand ??= new RelayCommand(DoLogin);

        private void DoLogin()
        {
            try
            {
                if (!_session.SignIn(Login))
                {
                    ErrorText = "Пользователь не найден или не имеет прав администратора.";
                    return;
                }

                ErrorText = string.Empty;

                var window = _serviceProvider.GetRequiredService<AdminWindow>();
                window.Owner = Application.Current.MainWindow;
                window.Closed += (_, _) => _session.SignOut();
                window.Show();
            }
            catch (Exception ex)
            {
                ErrorText = "Ошибка входа: " + ex.Message;
            }
        }
    }
}
