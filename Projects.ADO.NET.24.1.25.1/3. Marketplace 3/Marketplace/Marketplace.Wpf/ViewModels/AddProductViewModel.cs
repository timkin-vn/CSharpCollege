using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Marketplace.Common.Contracts.Services;

namespace Marketplace.Wpf.ViewModels
{
    public class AddProductViewModel : ViewModelBase
    {
        private IProductService _productService;
        private string _category;

        public AddProductViewModel(IProductService productService)
        {
            _productService = productService;
            CategoryDict = _productService.GetAllCategories().ToDictionary(p => p.CategoryName, p => p.Id);
            Options = new ObservableCollection<string>(_productService.GetAllCategories().Select(p => p.CategoryName));
        }

        public AddProductViewModel() { }

        public string Description { get; set; }

        public string Name { get; set; }

        private Dictionary<string, int> CategoryDict { get; set; }
        public ObservableCollection<string> Options { get; set; }
        public int CategoryId => CategoryDict[Category];
        public string Category
        {
            get => _category;
            set
            {
                _category = value;
                OnPropertyChanged(nameof(Category));
                OnPropertyChanged(nameof(CategoryId));
            }
        }
    }
}
