using LightsOutGame.Wpf.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace LightsOutGame.Wpf.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => ViewModel.LoggedIn += () => DialogResult = true;
    }

    public LoginWindowViewModel ViewModel => (LoginWindowViewModel)DataContext;

    private void LoginButton_Click(object sender, RoutedEventArgs e) => ViewModel.Login();

    private void PlayersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ViewModel.SelectedPlayer != null)
        {
            ViewModel.Login();
        }
    }
}
