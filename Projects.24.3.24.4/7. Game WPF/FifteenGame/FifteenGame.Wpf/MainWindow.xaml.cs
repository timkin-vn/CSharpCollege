using FifteenGame.Business.Models;
using FifteenGame.Wpf.ViewModels;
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
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var direction = (MoveDirection)((FrameworkElement)sender).Tag;
            ViewModel.MakeMove(direction, OnGameFinished);
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.Initialize();
        }

        private void UndoButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.Undo();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Z && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                ViewModel.Undo();
                e.Handled = true;
                return;
            }

            if (e.Key == Key.R)
            {
                ViewModel.Initialize();
                e.Handled = true;
                return;
            }

            switch (e.Key)
            {
                case Key.Left:
                case Key.A:
                    ViewModel.MakeMove(MoveDirection.Left, OnGameFinished);
                    e.Handled = true;
                    break;
                case Key.Right:
                case Key.D:
                    ViewModel.MakeMove(MoveDirection.Right, OnGameFinished);
                    e.Handled = true;
                    break;
                case Key.Up:
                case Key.W:
                    ViewModel.MakeMove(MoveDirection.Up, OnGameFinished);
                    e.Handled = true;
                    break;
                case Key.Down:
                case Key.S:
                    ViewModel.MakeMove(MoveDirection.Down, OnGameFinished);
                    e.Handled = true;
                    break;
            }
        }

        private void OnGameFinished()
        {
            var message = $"Игра окончена за {ViewModel.MoveCount} ходов ({ViewModel.ElapsedTimeText}). Повторить?";
            if (MessageBox.Show(message, "Поздравляем!", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                ViewModel.Initialize();
            }
        }
    }
}
