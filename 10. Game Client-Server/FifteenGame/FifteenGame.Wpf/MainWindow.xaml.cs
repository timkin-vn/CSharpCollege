using FifteenGame.Common.BusinessModels;
using FifteenGame.Wpf.ViewModels;
using FifteenGame.Wpf.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FifteenGame.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext;

        public MainWindow()
        {
            InitializeComponent();
            var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            timer.Tick += (sender, args) => ViewModel.UpdateCountdown();
            Closed += (sender, args) => timer.Stop();
            timer.Start();
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var direction = (MoveDirection)((FrameworkElement)sender).Tag;
            TryServerAction(() => ViewModel.MakeMove(direction, OnGameFinished));
        }

        private void OnGameFinished()
        {
            if (MessageBox.Show(ViewModel.Status + " Повторить?", "Игра завершена", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                ViewModel.Initialize();
            }
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            TryServerAction(ViewModel.Initialize);
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            TryServerAction(ViewModel.RefreshGame);
        }

        private void TryServerAction(Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось выполнить запрос к серверу. " + ex.GetBaseException().Message,
                    "Ошибка соединения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var dialog = new UserLoginWindow();
            dialog.ViewModel.MainViewModel = ViewModel;
            if (dialog.ShowDialog() != true) Close();
        }
    }
}
