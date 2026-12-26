using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Models;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class AdministratorPageViewModel : ViewModelBase
    {
        private readonly ApplicationData _applicationData;
        private readonly IProductAdministratorService _productAdministratorService;
        private readonly IProductService _productService;
        private readonly IAdministratorService _administratorService;
        readonly AddProductDialog _addProductDialog;
        public AdministratorPageViewModel()
                {
                    
                }

        public AdministratorPageViewModel(ApplicationData applicationData,
            IProductAdministratorService productAdministratorService,
            IProductService productService,
            IAdministratorService administratorService,
            AddProductDialog addProductDialog)
        {
            _applicationData = applicationData;
            _productAdministratorService = productAdministratorService;
            _productService = productService;
            _administratorService = administratorService;
            _addProductDialog = addProductDialog;
        }

        private void UpdateViewModel()
        {
            OnPropertyChanged(nameof(Products));
        }
        public void SetAdministrator(Administrator administrator)
        {
            _applicationData.Administrator = administrator;
            UpdateViewModel();
        }
        public ObservableCollection<ProductModel> Products
        {
            get
            {
                if (_applicationData == null || _applicationData.Administrator == null) return new ObservableCollection<ProductModel>();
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
                return new ObservableCollection<ProductModel>(products);
            }
        }
        private RelayCommand _addProductCommand;

        public RelayCommand AddProductCommand => _addProductCommand ??= new RelayCommand(AddProductClick);
        private void AddProductClick()
        {
            var dialogResult = _addProductDialog.ShowDialog();
            if (!dialogResult ?? false) return;

        }
    }
}
