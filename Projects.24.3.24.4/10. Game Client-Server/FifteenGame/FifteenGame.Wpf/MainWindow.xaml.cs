using FifteenGame.Common.BusinessModels;
using FifteenGame.Wpf.ViewModels;
using FifteenGame.Wpf.Views;
using System;
using System.Windows;
using System.Windows.Input;

namespace FifteenGame.Wpf
{
    public partial class MainWindow : Window
    {
        private bool _loginShown;

        public MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext;

        public MainWindow()
        {
            InitializeComponent();
            Closing += (s, e) => ViewModel.StopAutoSolve();
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var direction = (MoveDirection)((FrameworkElement)sender).Tag;
            try
            {
                ViewModel.MakeMove(direction, OnGameFinished);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка связи с сервером: " + ex.Message, "Сервер недоступен", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnGameFinished()
        {
            var msg = $"Игра окончена за {ViewModel.MoveCount} ходов ({ViewModel.ElapsedTimeText}). Повторить?";
            if (MessageBox.Show(msg, "Поздравляем!", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                ViewModel.Initialize();
            }
        }

        private void Window_ContentRendered(object sender, EventArgs e)
        {
            if (_loginShown) return;
            _loginShown = true;
            Activate();
            _ = ViewModel.RefreshServerInfoAsync();
            ShowLoginDialog();
        }

        private void ShowLoginDialog()
        {
            ViewModel.StopAutoSolve();
            var dialog = new UserLoginWindow();
            dialog.ViewModel.MainViewModel = ViewModel;
            dialog.ShowDialog();
            Activate();
        }

        private void SwitchUserButton_Click(object sender, RoutedEventArgs e)
        {
            ShowLoginDialog();
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ViewModel.ResetServerGame();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка связи с сервером: " + ex.Message, "Сервер недоступен", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void UndoButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ViewModel.UndoLastMove();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отмены хода: " + ex.Message, "Сервер недоступен", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SyncButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ViewModel.SyncFromServer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка синхронизации: " + ex.Message, "Сервер недоступен", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void HintButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.ShowHint();
        }

        private void AutoSolveButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.ToggleAutoSolve(OnGameFinished);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Z)
            {
                UndoButton_Click(sender, e);
                e.Handled = true;
                return;
            }

            if (e.Key == Key.H)
            {
                ViewModel.ShowHint();
                e.Handled = true;
                return;
            }

            if (e.Key == Key.F5)
            {
                SyncButton_Click(sender, e);
                e.Handled = true;
                return;
            }

            try
            {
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
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка связи с сервером: " + ex.Message, "Сервер недоступен", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
