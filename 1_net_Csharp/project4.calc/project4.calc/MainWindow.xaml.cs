using System.Windows;
using System.Windows.Controls;
using project4.calc.ViewModels;

namespace project4.calc
{
    public partial class MainWindow : Window
    {
        private readonly MainWindowViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainWindowViewModel();
            DataContext = _viewModel;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Content != null)
            {
                _viewModel.ExecuteCommand(button.Content.ToString());
            }
        }
    }
}
