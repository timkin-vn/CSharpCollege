using Marketplace.Wpf.ViewModels;
using System.Windows.Controls;

namespace Marketplace.Wpf.Views
{
    public partial class StartPage : UserControl
    {
        public StartPage(StartPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}