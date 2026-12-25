using System.Windows;
using System.Windows.Controls;
using Marketplace.Wpf.ViewModels;

namespace Marketplace.Wpf.Views
{
    public partial class ClientShellPage : UserControl
    {
        private readonly ClientShellViewModel _viewModel;

        public ClientShellPage(ClientShellViewModel viewModel)
        {
            InitializeComponent();
            DataContext = _viewModel = viewModel;
        }

        public void Start() => _viewModel.Start();

        // PasswordBox не поддерживает привязку, поэтому значения читаются здесь.
        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            var boxes = ((Panel)((Button)sender).Parent).Children.OfType<PasswordBox>().ToArray();
            _viewModel.ChangePassword(boxes[0].Password, boxes[1].Password, () =>
            {
                boxes[0].Clear();
                boxes[1].Clear();
            });
        }
    }
}
