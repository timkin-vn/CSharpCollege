using Calculator.Wpf.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Calculator.Wpf
{
    public partial class MainWindow : Window
    {
        public MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ToggleThemeButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.ToggleTheme();
        }

        private void DigitButton_Click(object sender, RoutedEventArgs e)
        {
            var digitString = ((Button)sender).Content as string;
            ViewModel.PressDigit(digitString);
        }

        private void DecimalButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressDecimal();
        }

        private void BackspaceButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressBackspace();
        }

        private void NegateButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressNegate();
        }

        private void PercentButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressPercent();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressClear();
        }

        private void OperationButton_Click(object sender, RoutedEventArgs e)
        {
            var operationCode = ((Button)sender).Content as string;
            ViewModel.PressOperation(operationCode);
        }

        private void SquareRootButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressSquareRoot();
        }

        private void SquareButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressSquare();
        }

        private void ReciprocalButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressReciprocal();
        }

        private void HistoryListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedItem is string entry)
            {
                ViewModel.LoadFromHistory(entry);
            }
        }

        private void ClearHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.ClearHistory();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key >= Key.D0 && e.Key <= Key.D9 && Keyboard.Modifiers == ModifierKeys.None)
            {
                ViewModel.PressDigit((e.Key - Key.D0).ToString());
            }
            else if (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
            {
                ViewModel.PressDigit((e.Key - Key.NumPad0).ToString());
            }
            else
            {
                switch (e.Key)
                {
                    case Key.OemComma:
                    case Key.OemPeriod:
                    case Key.Decimal:
                        ViewModel.PressDecimal();
                        break;
                    case Key.Back:
                        ViewModel.PressBackspace();
                        break;
                    case Key.Escape:
                        ViewModel.PressClear();
                        break;
                    case Key.Add:
                        ViewModel.PressOperation("+");
                        break;
                    case Key.Subtract:
                    case Key.OemMinus:
                        ViewModel.PressOperation("-");
                        break;
                    case Key.Multiply:
                        ViewModel.PressOperation("*");
                        break;
                    case Key.Divide:
                    case Key.OemQuestion:
                        ViewModel.PressOperation("/");
                        break;
                    case Key.Enter:
                        ViewModel.PressOperation("=");
                        break;
                }
            }
        }
    }
}
