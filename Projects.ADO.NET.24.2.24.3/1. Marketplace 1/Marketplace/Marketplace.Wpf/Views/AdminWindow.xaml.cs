using Marketplace.Wpf.ViewModels;
using System.Windows;

namespace Marketplace.Wpf.Views
{
    public partial class AdminWindow : Window
    {
        private readonly AdminShellViewModel _viewModel;

        public AdminWindow(AdminShellViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;

            _viewModel.CloseRequested = Close;
            Loaded += (_, _) => _viewModel.Start();
            Closed += (_, _) => _viewModel.CloseRequested = null;
        }
    }
}
