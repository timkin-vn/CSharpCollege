using System.Windows;
using System.Windows.Input;
using Game2048.Common;
using Game2048.Common.Interfaces;
using Game2048.Common.Models;
using Game2048.Client.ViewModels;

namespace Game2048.Client
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow(User user)
        {
            InitializeComponent();
            var gameService = NinjectKernel.Get<IGameService>();
            _viewModel = new MainViewModel(gameService, user);
            DataContext = _viewModel;
            Closing += (s, e) => _viewModel.DisposeTimers();
        }

        private void SwitchUserButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.DisposeTimers();
            var login = new LoginWindow();
            login.Show();
            Close();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.H)
            {
                _viewModel.HintCommand.Execute(null);
                e.Handled = true;
                return;
            }

            if (e.Key == Key.F5)
            {
                _viewModel.SyncCommand.Execute(null);
                e.Handled = true;
                return;
            }

            switch (e.Key)
            {
                case Key.Left:
                case Key.A:
                    _viewModel.Move(MoveDirection.Left); e.Handled = true; break;
                case Key.Right:
                case Key.D:
                    _viewModel.Move(MoveDirection.Right); e.Handled = true; break;
                case Key.Up:
                case Key.W:
                    _viewModel.Move(MoveDirection.Up); e.Handled = true; break;
                case Key.Down:
                case Key.S:
                    _viewModel.Move(MoveDirection.Down); e.Handled = true; break;
            }
        }
    }
}
