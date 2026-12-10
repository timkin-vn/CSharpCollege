using FifteenGame.Wpf.ViewModels;
using FifteenGame.Wpf.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FifteenGame.Wpf
{
    public partial class MainWindow : Window
    {
        public MainWindowViewModel ViewModel { get { return (MainWindowViewModel)DataContext; } }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Cell_Click(object sender, MouseButtonEventArgs e)
        {
            var cell = (CellViewModel)((FrameworkElement)sender).Tag;
            ViewModel.MakeMove(cell.Row, cell.Column, OnGameFinished);
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.Initialize();
        }

        private void OnGameFinished()
        {
            string message = ViewModel.IsWon
                ? "Сигнал восстановлен. Вы победили!"
                : "Ходы закончились. Попробовать ещё раз?";
            if (MessageBox.Show(message, "Сигнал", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                ViewModel.Initialize();
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var dialog = new UserLoginWindow();
            dialog.ViewModel.MainViewModel = ViewModel;
            dialog.ShowDialog();
        }
    }
}
