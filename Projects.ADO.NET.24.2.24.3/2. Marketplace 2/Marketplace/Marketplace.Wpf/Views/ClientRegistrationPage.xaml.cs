using Marketplace.Wpf.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Marketplace.Wpf.Views
{
    /// <summary>
    /// Interaction logic for ClientRegistrationPage.xaml
    /// </summary>
    public partial class ClientRegistrationPage : UserControl
    {
        public ClientRegistrationPage(ClientRegistrationPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.ErrorMessage += ErrorMessage;
            viewModel.ClearPassword += () => PasswordInput.Clear();
        }

        private void Password_Changed(object sender, RoutedEventArgs e) =>
            ((ClientRegistrationPageViewModel)DataContext).Password = ((PasswordBox)sender).Password;

        public void ErrorMessage(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
