using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Game2048.Common;
using Game2048.Common.Interfaces;
using Game2048.Common.Models;
using Game2048.Wpf.ViewModels;
using Microsoft.Win32;

namespace Game2048.Wpf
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
        }

        private void SwitchUserButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.StopBot();
            var login = new LoginWindow();
            login.Show();
            Close();
        }

        private void ScreenshotButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Filter = "PNG изображение|*.png",
                FileName = $"Game2048_{_viewModel.PlayerName}.png"
            };
            if (dlg.ShowDialog() != true) return;

            int width = (int)BoardBorder.ActualWidth;
            int height = (int)BoardBorder.ActualHeight;
            if (width <= 0 || height <= 0) return;

            var rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(BoardBorder);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            using (var fs = new FileStream(dlg.FileName, FileMode.Create))
            {
                encoder.Save(fs);
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.H)
            {
                _viewModel.HintCommand.Execute(null);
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
