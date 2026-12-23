using Marketplace.Wpf.ViewModels;
using System.Windows;

namespace Marketplace.Wpf.Views
{
    public partial class ProductFormWindow : Window
    {
        public ProductFormWindow(ProductFormViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseRequested = result => DialogResult = result;
        }
    }
}
