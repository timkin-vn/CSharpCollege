using Marketplace.Wpf.ViewModels;
using System.Windows.Controls;

namespace Marketplace.Wpf.Views
{
    public partial class AdminPage : UserControl
    {
        public AdminPage(AdminPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}