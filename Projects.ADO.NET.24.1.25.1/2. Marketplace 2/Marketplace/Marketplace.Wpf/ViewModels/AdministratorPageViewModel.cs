using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAccess.EF.DataContext;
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
        public void Refresh() => UpdateViewModel();
        public void SetAdministrator(Administrator administrator)
        {
            _applicationData.Administrator = administrator;
            UpdateViewModel();
        }
        public ObservableCollection<ProductModel> Products
        {
            get
            {
                if (_applicationData?.Administrator == null)
                    return new ObservableCollection<ProductModel>();

                var ownerId = _applicationData.Administrator.Id;
                using var context = new MarketplaceContext();
                var rows = context.ProductAdministrators.Where(p => p.AdministratorId == ownerId).ToList();
                var products = rows
                    .Select(p => new ProductModel
                    {
                        Product = _productService.GetProductById(p.ProductId),
                        Administrator = _administratorService.GetById(p.AdministratorId),
                        Date = p.Date,
                        Id = p.Id,
                    })
                    .ToList();

                return new ObservableCollection<ProductModel>(products);
            }
        }
        private RelayCommand _addProductCommand;

        public RelayCommand AddProductCommand => _addProductCommand ??= new RelayCommand(AddProductClick);
        private void AddProductClick()
        {
            Debug.WriteLine(_applicationData.Administrator.Id);
            var dialog = new AddProductDialog(new AddProductViewModel(_productService));
            var dialogResult = dialog.ShowDialog();
            if (!dialogResult ?? false) return;
            var model = dialog.DataContext as AddProductViewModel;
            if (model is null) return;
            var category = _productService.GetAllCategories().FirstOrDefault(c => c.Id == model.CategoryId);
            if(category is null) return;
            var productId = _productService.CreateProduct(new Product
            {
                Name = model.Name,
                Description = model.Description,
                Category = category,
                Counts = model.Counts.Select(c => new ProductCount
                {
                    Count = c.Count,
                    ChangeReason = c.Reason,
                    Date = DateTime.Today
                }),
                Prices = model.Prices.Select(p => new ProductPrice
                {
                    Date = DateTime.Today,
                    Price = p
                })
            });

            _productAdministratorService.Create(new ProductAdministrator
            {
                AdministratorId = _applicationData.Administrator.Id,
                ProductId = productId,
                Date = DateTime.Now,
            });
            UpdateViewModel();
        }

        private TypeCommand<ProductModel> _deleteProductCommand;

        public TypeCommand<ProductModel> DeleteProductCommand => _deleteProductCommand ??= new TypeCommand<ProductModel>(DeleteProduct);

        private void DeleteProduct(ProductModel model)
        {
            
        }
    }
}
