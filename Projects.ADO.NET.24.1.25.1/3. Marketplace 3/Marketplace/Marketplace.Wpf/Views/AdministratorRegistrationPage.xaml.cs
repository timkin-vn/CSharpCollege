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
using Marketplace.Wpf.ViewModels;

namespace Marketplace.Wpf.Views
{
    /// <summary>
    /// Логика взаимодействия для AdministratorRegistrationPage.xaml
    /// </summary>
    public partial class AdministratorRegistrationPage : UserControl
    {
        public AdministratorRegistrationPage(AdministratorRegisterPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.ErrorMessage += ErrorMessage;
        }
        public void ErrorMessage(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
