using System.Windows;
using System.Windows.Input;
using Game2048.Business;
using Game2048.Wpf.ViewModels;

namespace Game2048.Wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            var vm = DataContext as MainWindowViewModel;
            if (vm == null) return;

            if ((e.Key == Key.Z && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control) || e.Key == Key.Back)
            {
                vm.Undo();
                e.Handled = true;
                return;
            }

            if (e.Key == Key.R)
            {
                vm.NewGame();
                e.Handled = true;
                return;
            }

            switch (e.Key)
            {
                case Key.Left:
                case Key.A:
                    vm.Move(MoveDirection.Left);
                    e.Handled = true;
                    break;
                case Key.Right:
                case Key.D:
                    vm.Move(MoveDirection.Right);
                    e.Handled = true;
                    break;
                case Key.Up:
                case Key.W:
                    vm.Move(MoveDirection.Up);
                    e.Handled = true;
                    break;
                case Key.Down:
                case Key.S:
                    vm.Move(MoveDirection.Down);
                    e.Handled = true;
                    break;
            }
        }
    }
}
