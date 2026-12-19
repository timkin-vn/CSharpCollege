using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class SimplePageViewModel : ViewModelBase
    {
        private readonly PageManager _pageManger;
        private readonly ProductListPage _productListPage;
        private readonly ApplicationData _applicationData;
        public SimplePageViewModel(PageManager pageManger, ProductListPage productListPage,
            ApplicationData applicationData)
        {
            _productListPage = productListPage;
            _pageManger = pageManger;
            _applicationData = applicationData;
        }
        public SimplePageViewModel()
        {
             
        }

        public string FIO
        {
            get
            {
                var client = _applicationData?.Client;
                if (client == null) return string.Empty;
                return string.Join(" ", new string[] {
                    client.LastName, client.FirstName,
                    }.Where(s => !string.IsNullOrWhiteSpace(s)));
            }
        }
    }
}
