using Calculator.Wpf.ViewModels;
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

namespace Calculator.Wpf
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

        private void DigitButton_Click(object sender, RoutedEventArgs e)
        {
            var digitString = ((Button)sender).Content as string;
            ViewModel.PressDigit(digitString);
        }

        private void ActionButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressAction((string)((Button)sender).Content);
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            var item = HistoryList.SelectedItem as MainWindowViewModel.HistoryItem;
            if (item != null) ViewModel.UseValue(item.Result);
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var key = e.Key;
            if (key >= Key.NumPad0 && key <= Key.NumPad9)
                ViewModel.PressDigit((key - Key.NumPad0).ToString());
            else if (key >= Key.D0 && key <= Key.D9 && Keyboard.Modifiers == ModifierKeys.None)
                ViewModel.PressDigit((key - Key.D0).ToString());
            else if (key == Key.Decimal || key == Key.OemPeriod || key == Key.OemComma) ViewModel.PressDigit(".");
            else if (key == Key.Add || (key == Key.OemPlus && Keyboard.Modifiers == ModifierKeys.Shift)) ViewModel.PressOperatin("+");
            else if (key == Key.Subtract || key == Key.OemMinus) ViewModel.PressOperatin("-");
            else if (key == Key.Multiply || (key == Key.D8 && Keyboard.Modifiers == ModifierKeys.Shift)) ViewModel.PressOperatin("*");
            else if (key == Key.Divide || key == Key.OemQuestion) ViewModel.PressOperatin("/");
            else if (key == Key.Return || key == Key.OemPlus) ViewModel.PressOperatin("=");
            else if (key == Key.Escape) ViewModel.PressClear();
            else if (key == Key.Delete) ViewModel.PressAction("CE");
            else if (key == Key.Back) ViewModel.PressAction("⌫");
            else return;
            e.Handled = true;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.PressClear();
        }

        private void OperationButton_Click(object sender, RoutedEventArgs e)
        {
            var operationCode = ((Button)sender).Content as string;
            ViewModel.PressOperatin(operationCode);
        }
    }
}
