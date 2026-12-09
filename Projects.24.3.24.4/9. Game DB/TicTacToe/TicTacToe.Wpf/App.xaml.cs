using System;
using System.Windows;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.Wpf.Infrastructure;
using TicTacToe.Wpf.ViewModels;
using TicTacToe.Wpf.Views;

namespace TicTacToe.Wpf
{
    public partial class App : Application
    {
        private IUserService _users;
        private IGameSessionService _games;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                (_users, _games) = ServiceFactory.Create();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных.\n\n" + ex.Message +
                    "\n\nПроверьте, что PostgreSQL запущен, и строку подключения в appsettings.json.",
                    "Крестики-нолики", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
                return;
            }

            ShowLogin();
        }

        /// <summary>
        /// Окно входа, затем игра. «Сменить игрока» в окне игры возвращает сюда.
        /// </summary>
        private void ShowLogin()
        {
            var login = new LoginWindow(new LoginWindowViewModel(_users, ServiceFactory.ConnectionDescription));
            if (login.ShowDialog() != true)
            {
                Shutdown();
                return;
            }

            var viewModel = new MainWindowViewModel(_games, login.ViewModel.User);
            var main = new MainWindow { DataContext = viewModel };
            viewModel.ChangeUserRequested += () =>
            {
                main.Close();
                ShowLogin();
            };
            main.Closed += (s, args) =>
            {
                if (!viewModel.IsChangingUser)
                {
                    Shutdown();
                }
            };
            main.Show();
        }
    }
}
