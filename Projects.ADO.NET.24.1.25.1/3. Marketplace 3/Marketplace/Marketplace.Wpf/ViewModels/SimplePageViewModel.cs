using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;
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
        public string Name
        {
            get
            {
                if (_applicationData == null || _applicationData.Client == null) return string.Empty;
                return string.Join(" ", new string[]
                {
                    _applicationData.Client.LastName, _applicationData.Client.FirstName,
                }.Where(s => !string.IsNullOrWhiteSpace(s)));
            }
        }

        private void UpdateViewModel()
        {
            OnPropertyChanged(nameof(Name));
        }

        public void Refresh()
        {
            UpdateViewModel();
        }
    }
}
