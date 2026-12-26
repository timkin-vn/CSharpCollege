using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Models;
using Marketplace.Wpf.ViewServices;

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
            Counts = new ObservableCollection<Counts>();
            Prices = new ObservableCollection<decimal>();
        }

        public AddProductViewModel() { }

        public string Description { get; set; }

        public string Name { get; set; }
        public string PriceString { get; set; }
        public string CountString { get; set; }
        public string Reason { get; set; }

        private Dictionary<string, int> CategoryDict { get; set; }
        public ObservableCollection<string> Options { get; set; }
        public ObservableCollection<decimal> Prices { get; set; }
        public ObservableCollection<Counts> Counts { get; set; }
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
        private RelayCommand _addPriceCommand;

        public RelayCommand AddPriceCommand => _addPriceCommand ??= new RelayCommand(CreatePrice);

        private void CreatePrice()
        {
            if (string.IsNullOrWhiteSpace(PriceString))
            {
                MessageBox.Show("Обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!decimal.TryParse(PriceString, out var price))
            {
                MessageBox.Show("Неверный формат цены", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(!Prices.Any(d => d == price)) Prices.Add(price);
        }

        private RelayCommand _addCountCommand;
        public RelayCommand AddCountCommand => _addCountCommand ??= new RelayCommand(CreateCount);
        private void CreateCount()
        {
            if(string.IsNullOrWhiteSpace(Reason) || string.IsNullOrWhiteSpace(CountString))
            {
                MessageBox.Show("Обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(!int.TryParse(CountString, out var count))
            {
                MessageBox.Show("Неверный формат количества", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!Counts.Any(c => c.Count == count || c.Reason == Reason)) Counts.Add(new Counts(count, Reason));
        }

        private TypeCommand<decimal> _deletePriceCommand;
        public TypeCommand<decimal> DeletePriceCommand => _deletePriceCommand ??= new TypeCommand<decimal>(d =>
        {
            Prices.Remove(d);
        });
        private TypeCommand<Counts> _deleteCountCommand;
        public TypeCommand<Counts> DeleteCountCommand => _deleteCountCommand ??= new TypeCommand<Counts>(c=>
        {
            Counts.Remove(c);
        });
    }
}
