using FifteenGame.Wpf.ViewModels;
using System;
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Activate();
            UserNameBox.Focus();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ViewModel.UserName))
            {
                MessageBox.Show("Введите имя пользователя.", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                if (!ViewModel.FindUser())
                {
                    var dialogResult = MessageBox.Show("Такого пользователя нет на сервере. Создать?", "Внимание!",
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
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось связаться с сервером FifteenGame.WebApi." + Environment.NewLine +
                    "Сначала запустите решение FifteenGame.Server.sln!" + Environment.NewLine + Environment.NewLine +
                    "Детали: " + ex.Message,
                    "Ошибка подключения к серверу",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
