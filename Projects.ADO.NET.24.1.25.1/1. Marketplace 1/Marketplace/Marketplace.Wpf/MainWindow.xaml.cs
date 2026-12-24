using Marketplace.Wpf.ViewModels;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System.Windows;
using System.Windows.Controls;

namespace Marketplace.Wpf
{
    public partial class MainWindow : Window
    {
        private readonly ContentManager _contentManager;
        private readonly StartPage _startPage;

        public MainWindow(MainWindowViewModel viewModel, ContentManager contentManager, StartPage startPage)
        {
            InitializeComponent();
            DataContext = viewModel;
            _contentManager = contentManager;
            _startPage = startPage;
        }

        public void SetMainContent(UserControl content)
        {
            MainContainer.Child = content;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _contentManager.SetContent(_startPage);
        }
    }
}