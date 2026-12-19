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
        private readonly IProductAdministratorService _productAdministratorService;
        private readonly IProductService _productService;
        private readonly IAdministratorService _administratorService;

        public ProductListPageViewModel()
        {
            
        }

        public ProductListPageViewModel(IProductAdministratorService productAdministratorService,
            IProductService productService,
            IAdministratorService administratorService)
        {
            _productAdministratorService = productAdministratorService;
            _productService = productService;
            _administratorService = administratorService;
            OnPropertyChanged(nameof(Products));
        }

        public ObservableCollection<ProductModel> Products => new ObservableCollection<ProductModel>(
            _productAdministratorService.GetAll().Select(pa =>
            {
                var product = _productService.GetProductById(pa.ProductId);
                var administrator = _administratorService.GetById(pa.AdministratorId);
                return new ProductModel
                {
                    Id = pa.Id,
                    Administrator = administrator,
                    Product = product,
                    Date = pa.Date,
                };
            })
            );
       
    }
}
