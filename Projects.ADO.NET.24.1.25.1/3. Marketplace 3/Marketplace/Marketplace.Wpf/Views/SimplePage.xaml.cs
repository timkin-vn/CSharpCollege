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
            ProductListPageViewModel viewModel = _productListPage.DataContext as ProductListPageViewModel;
            viewModel.GoToPage += GoToProduct;
        }
        private void GoToProduct(ProductPage productPage)
        {
            SetContent(productPage);
        }

        private void OnBrowseBackExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            MainContainer?.GoBack();
        }
        private void OnBrowseBackCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = MainContainer?.CanGoBack ?? false;
        }
        private void OnBrowseForwardExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            MainContainer?.GoForward();
        }
        private void OnBrowseForwardCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = MainContainer?.CanGoForward ?? false;
        }

        public void Refresh()
        {
            (DataContext as SimplePageViewModel).Refresh();
        }
    }
}
