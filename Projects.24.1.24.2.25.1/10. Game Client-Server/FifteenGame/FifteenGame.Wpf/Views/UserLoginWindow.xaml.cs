using FifteenGame.Wpf.ViewModels;
using System.Windows;

namespace FifteenGame.Wpf.Views
{
    public partial class UserLoginWindow : Window
    {
        public UserLoginWindowViewModel ViewModel => (UserLoginWindowViewModel)DataContext;

        public UserLoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ViewModel.UserName))
            {
                MessageBox.Show("Введите имя пользователя.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ViewModel.FindUser())
            {
                MessageBox.Show("Такого пользователя нет в системе. Нажмите «Создать».", "Ошибка входа",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ViewModel.CommitUser();
            DialogResult = true;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ViewModel.UserName))
            {
                MessageBox.Show("Введите имя нового пользователя.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ViewModel.FindUser())
            {
                MessageBox.Show("Пользователь с таким именем уже существует. Нажмите «Войти».", "Ошибка регистрации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ViewModel.CreateUser();
            ViewModel.CommitUser();
            DialogResult = true;
        }
    }
}
