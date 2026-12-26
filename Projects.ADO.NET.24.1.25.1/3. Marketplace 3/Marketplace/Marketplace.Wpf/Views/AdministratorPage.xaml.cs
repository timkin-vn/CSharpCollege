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
using Marketplace.Common.BusinessModels;
using Marketplace.Wpf.ViewModels;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.Views
{
    /// <summary>
    /// Логика взаимодействия для AdministratorPage.xaml
    /// </summary>
    public partial class AdministratorPage : UserControl
    {
        private AdministratorPageViewModel ViewModel { get; set; }
        public AdministratorPage(AdministratorPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            ViewModel = viewModel;
        }
        public void SetAdministrator(Administrator administrator)
        {
            ViewModel.SetAdministrator(administrator);
            DataContext = ViewModel;
        }
    }
}
