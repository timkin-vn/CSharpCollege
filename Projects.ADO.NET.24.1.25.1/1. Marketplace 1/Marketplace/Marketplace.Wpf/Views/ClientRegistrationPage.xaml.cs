using Marketplace.Wpf.ViewModels;
using System.Windows.Controls;

namespace Marketplace.Wpf.Views
{
    public partial class ClientRegistrationPage : UserControl
    {
        public ClientRegistrationPage(ClientRegistrationPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}