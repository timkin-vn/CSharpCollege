using FifteenGame.Wpf.ViewModels;
using FifteenGame.Wpf.Views;
using System.Windows;
using System.Windows.Input;

namespace FifteenGame.Wpf
{
    public partial class MainWindow : Window
    {
        public MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ShowLoginDialog())
            {
                Close();
            }
        }

        private void SwitchUser_Click(object sender, RoutedEventArgs e)
        {
            if (ShowLoginDialog())
            {
                ViewModel.PlayerWins = 0;
                ViewModel.BotWins = 0;
                ViewModel.Draws = 0;
            }
        }

        private bool ShowLoginDialog()
        {
            var dialog = new UserLoginWindow();
            dialog.ViewModel.MainViewModel = ViewModel;
            return dialog.ShowDialog() == true;
        }

        private void Cell_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is CellViewModel cell)
            {
                ViewModel.MakePlayerMove(cell);
            }
        }

        private void NewGamePlayerFirst_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.NewGame(botStarts: false);
        }

        private void NewGameBotFirst_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.NewGame(botStarts: true);
        }

        private void ResetScore_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.ResetScore();
        }
    }
}
