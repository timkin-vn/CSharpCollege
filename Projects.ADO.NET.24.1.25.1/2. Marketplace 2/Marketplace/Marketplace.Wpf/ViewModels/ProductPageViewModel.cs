using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class ProductPageViewModel : ViewModelBase
    {
        private readonly IProductService _productService;
        private readonly ApplicationData _applicationData;
        public Product Product { get; private set; }
        public ProductPageViewModel()
        {
             
        }

        public ProductPageViewModel(IProductService productService, ApplicationData applicationData, Product product)
        {
            _productService = productService;
            _applicationData = applicationData;
            Product = product;
        }


    }
}
