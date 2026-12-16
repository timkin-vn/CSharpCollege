using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class SimplePageViewModel : ViewModelBase
    {
        private readonly PageManger _pageManger;
        private readonly ProductListPage _productListPage;
        public SimplePageViewModel(PageManger pageManger, ProductListPage productListPage)
        {
            _productListPage = productListPage;
            _pageManger = pageManger;
        }
        public SimplePageViewModel()
        {
                    
        }
    }
}
