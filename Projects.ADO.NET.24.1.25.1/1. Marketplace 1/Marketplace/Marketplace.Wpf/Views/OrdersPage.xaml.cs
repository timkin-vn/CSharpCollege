using Marketplace.Wpf.ViewModels;
using System.Windows.Controls;

namespace Marketplace.Wpf.Views
{
    public partial class OrdersPage : UserControl
    {
        public OrdersPage(OrdersPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}