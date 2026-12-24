using Marketplace.Wpf.ViewModels;
using System.Windows;

namespace Marketplace.Wpf.Views
{
    public partial class CategoryFormWindow : Window
    {
        public CategoryFormWindow(CategoryFormViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseRequested = result => DialogResult = result;
        }
    }
}
