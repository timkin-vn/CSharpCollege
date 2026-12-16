using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.ViewModels;
using Marketplace.Wpf.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Marketplace.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly UserControl _startPage;

        public MainWindow(MainWindowViewModel viewModel, StartPage startPage)
        {
            _startPage = startPage;

            InitializeComponent();
            DataContext = viewModel;
        }

        public void SetMainContent(UserControl userControl)
        {
            MainContainer.Child = userControl;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            SetMainContent(_startPage);
        }
    }
}