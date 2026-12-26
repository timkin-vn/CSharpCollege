using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Models;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class ProductListPageViewModel : ViewModelBase
    {
        private readonly IProductService _productService;

        public ProductListPageViewModel()
        {
            
        }

        public ProductListPageViewModel(
            IProductService productService)
        {
            _productService = productService;
            
        }

        
       
    }
}
