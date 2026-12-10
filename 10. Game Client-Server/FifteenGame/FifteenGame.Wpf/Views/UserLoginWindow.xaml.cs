using FifteenGame.Wpf.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FifteenGame.Wpf.Views
{
    /// <summary>
    /// Interaction logic for UserLoginWindow.xaml
    /// </summary>
    public partial class UserLoginWindow : Window
    {
        public UserLoginWindowViewModel ViewModel => (UserLoginWindowViewModel)DataContext;

        public UserLoginWindow()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ViewModel.UserName))
            {
                MessageBox.Show(this, "Введите имя пользователя.");
                return;
            }
            try { SignIn(); }
            catch (TaskCanceledException)
            {
                var server = ConfigurationManager.AppSettings["ServerConnection"];
                MessageBox.Show(this, $"Сервер {server} не ответил за 30 секунд.", "Ошибка входа",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (HttpRequestException ex)
            {
                var server = ConfigurationManager.AppSettings["ServerConnection"];
                MessageBox.Show(this, $"Запрос к серверу {server} завершился ошибкой.\n{ex.GetBaseException().Message}",
                    "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось открыть игру.\n" + ex.GetBaseException().Message,
                    "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SignIn()
        {
            if (!ViewModel.FindUser())
            {
                var dialogResult = MessageBox.Show("Такого пользователя нет в системе. Создать?", "Внимание!",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (dialogResult == MessageBoxResult.Yes)
                {
                    ViewModel.CreateUser();
                }
                else
                {
                    return;
                }
            }

            ViewModel.CommitUser();
            DialogResult = true;
        }
    }
}
