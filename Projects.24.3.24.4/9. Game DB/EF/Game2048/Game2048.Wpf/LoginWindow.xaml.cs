using System;
using System.Windows;
using Game2048.Common;
using Game2048.Common.Interfaces;

namespace Game2048.Wpf
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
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
                    "Не удалось подключиться к базе данных." + Environment.NewLine +
                    "Проверьте строку подключения в App.config и убедитесь, что сервер БД запущен." + Environment.NewLine + Environment.NewLine +
                    "Детали: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
