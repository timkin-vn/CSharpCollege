using Marketplace.Wpf.ViewModels;
using System.Windows.Controls;

namespace Marketplace.Wpf.Views
{
    public partial class CartPage : UserControl
    {
        public CartPage(CartPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}