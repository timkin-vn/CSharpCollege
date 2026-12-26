using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Models;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class ProductListPageViewModel : ViewModelBase
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ApplicationData _applicationData;

        public ProductListPageViewModel()
        {
            
        }

        public ProductListPageViewModel(
            IProductService productService,
            IOrderService orderService,
            ApplicationData applicationData)
        {
            _productService = productService;
            _orderService = orderService;
            _applicationData = applicationData;
        }
        public Action<ProductPage> GoToPage { get; set; }
        public ObservableCollection<Product> Products
        {
            get
            {
                if( _productService == null ) return new ObservableCollection<Product>();
                return new ObservableCollection<Product>(
                    _productService.GetAllProducts()
                );
            }
        }
        private ProductCommand _goToProductCommand;
        public ProductCommand GoToProductCommand => _goToProductCommand ??= new ProductCommand(GoToProduct);
        private void GoToProduct(Product p)
        {
            var productPage = new ProductPage(new ProductPageViewModel(
                _productService, _applicationData, p
            ));
            GoToPage?.Invoke( productPage );
        }
        private ProductCommand _checkoutCommand;
        public ProductCommand CheckoutCommand => _checkoutCommand ??= new ProductCommand(Checkout);
        private void Checkout(Product p)
        {

        }
    }
}
