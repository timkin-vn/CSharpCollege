using FifteenGame.Common.BusinessModels;
using FifteenGame.Wpf.ViewModels;
using FifteenGame.Wpf.Views;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FifteenGame.Wpf
{
    public partial class MainWindow : Window
    {
        private bool _loginShown;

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

        private void OnGameFinished()
        {
            var msg = $"Игра окончена за {ViewModel.MoveCount} ходов ({ViewModel.ElapsedTimeText}). Повторить?";
            if (MessageBox.Show(msg, "Поздравляем!", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                ViewModel.Initialize();
            }
        }

        private void Window_ContentRendered(object sender, System.EventArgs e)
        {
            if (_loginShown) return;
            _loginShown = true;
            Activate();
            ShowLoginDialog();
        }

        private void ShowLoginDialog()
        {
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
            ViewModel.ResetGame();
        }

        private void HintButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.ShowHint();
        }

        private void CopyStatsButton_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(ViewModel.BuildStatsSummary());
            MessageBox.Show("Статистика скопирована в буфер обмена!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ScreenshotButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Filter = "PNG изображение|*.png",
                FileName = $"FifteenGame_{ViewModel.UserName}.png"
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
                ViewModel.ShowHint();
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
    }
}
