using FifteenGame.Wpf.ViewModels;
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
