using System.Windows;
using TicTacToe.Wpf.ViewModels;

namespace TicTacToe.Wpf.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindowViewModel ViewModel => (LoginWindowViewModel)DataContext;

        public LoginWindow(LoginWindowViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            Loaded += (s, e) => UserNameBox.Focus();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.Login())
            {
                DialogResult = true;
            }
        }
    }
}
