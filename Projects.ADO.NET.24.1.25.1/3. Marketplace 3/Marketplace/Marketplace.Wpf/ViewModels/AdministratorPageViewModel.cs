using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Models;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class AdministratorPageViewModel : ViewModelBase
    {
        private readonly ApplicationData _applicationData;
        private readonly IProductAdministratorService _productAdministratorService;
        private readonly IProductService _productService;
        private readonly IAdministratorService _administratorService;
        public AdministratorPageViewModel()
                {
                    
                }

        public AdministratorPageViewModel(ApplicationData applicationData,
            IProductAdministratorService productAdministratorService,
            IProductService productService,
            IAdministratorService administratorService)
        {
            _applicationData = applicationData;
            _productAdministratorService = productAdministratorService;
            _productService = productService;
            _administratorService = administratorService;
            if (_applicationData.Administrator == null) return;
            var products = _productAdministratorService.GetByOwner(_applicationData.Administrator.Id).Select(p =>
            {
                return new ProductModel
                {
                    Product = _productService.GetProductById(p.ProductId),
                    Administrator = _administratorService.GetById(p.AdministratorId),
                    Date = p.Date,
                    Id = p.Id,
                };
            }).ToList();
            Products = new ObservableCollection<ProductModel>(products);
        }
        public ObservableCollection<ProductModel> Products { get; set; }
    }
}
