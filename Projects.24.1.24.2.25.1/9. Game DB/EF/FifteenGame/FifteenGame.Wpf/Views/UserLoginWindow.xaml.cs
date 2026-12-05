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
            if (ViewModel.Login())
            {
                ViewModel.CommitUser();
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Пользователь не найден!");
            }
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.CreateUser();
            ViewModel.CommitUser();
            DialogResult = true;
        }
    }
}