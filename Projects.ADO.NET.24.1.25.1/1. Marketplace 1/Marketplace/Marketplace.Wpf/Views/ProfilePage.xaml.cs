using Marketplace.Wpf.ViewModels;
using System.Windows.Controls;

namespace Marketplace.Wpf.Views
{
    public partial class ProfilePage : UserControl
    {
        public ProfilePage(ProfilePageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}