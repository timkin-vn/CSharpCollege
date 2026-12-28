using Marketplace.Wpf.ViewModels;
using System.Windows.Controls;

namespace Marketplace.Wpf.Views
{
    public partial class UserLoginPage : UserControl
    {
        public UserLoginPage(UserLoginPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}