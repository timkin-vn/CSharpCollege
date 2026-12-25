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

namespace Marketplace.Wpf.Views
{
    /// <summary>
    /// Логика взаимодействия для SimplePage.xaml
    /// </summary>
    public partial class SimplePage : UserControl
    {
        private readonly ProductListPage _productListPage;
        public SimplePage(SimplePageViewModel viewModel, ProductListPage productListPage)
        {
            _productListPage = productListPage;
            InitializeComponent();
            DataContext = viewModel;
        }
        public void SetContent(Page page)
        {
            MainContainer.Navigate(page);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            SetContent(_productListPage);
        }
    }
}
