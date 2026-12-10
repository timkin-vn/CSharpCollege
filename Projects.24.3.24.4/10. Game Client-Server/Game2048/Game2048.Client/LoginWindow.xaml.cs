using System;
using System.Windows;
using Game2048.Common;
using Game2048.Common.Interfaces;

namespace Game2048.Client
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => { Activate(); NameBox.Focus(); };
        }

        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text == null ? string.Empty : NameBox.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Введите имя игрока", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var userService = NinjectKernel.Get<IUserService>();
                var user = userService.Login(name);

                var main = new MainWindow(user);
                main.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к серверу Game2048.WebApi." + Environment.NewLine +
                    "Сначала запустите решение Game2048.Server.sln!" + Environment.NewLine + Environment.NewLine +
                    "Детали: " + ex.Message,
                    "Ошибка подключения к серверу",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
