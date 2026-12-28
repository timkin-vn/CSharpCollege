using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Marketplace.Wpf.ViewModels
{
    public class ProductCardItem
    {
        public ProductDto Product { get; set; }
        public string Name => Product.Name;
        public string Description => Product.Description;
        public string CategoryName => Product.Category?.CategoryName ?? "Без категории";
        public decimal CurrentPrice { get; set; }
        public int AvailableCount { get; set; }
        public bool IsInStock => AvailableCount > 0;
    }

    public class StartPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;
        private readonly IProductRepository _productRepository;
        private readonly ApplicationData _applicationData;
        private readonly UserLoginPage _loginPage;
        private readonly ClientRegistrationPage _registrationPage;

        public ObservableCollection<ProductCardItem> Products { get; } = new();

        public bool IsGuest => _applicationData?.Client == null && !(_applicationData?.IsAdmin ?? false);

        public RelayCommand ToLoginPageCommand { get; }
        public RelayCommand ToRegistrationPageCommand { get; }
        public RelayCommand RefreshProductsCommand { get; }
        public ICommand AddToCartCommand { get; }

        public StartPageViewModel() { }

        public StartPageViewModel(
            ContentManager contentManager,
            IProductRepository productRepository,
            ApplicationData applicationData,
            UserLoginPage loginPage,
            ClientRegistrationPage registrationPage)
        {
            _contentManager = contentManager;
            _productRepository = productRepository;
            _applicationData = applicationData;
            _loginPage = loginPage;
            _registrationPage = registrationPage;

            ToLoginPageCommand = new RelayCommand(() => _contentManager.SetContent(_loginPage));
            ToRegistrationPageCommand = new RelayCommand(() => _contentManager.SetContent(_registrationPage));
            RefreshProductsCommand = new RelayCommand(LoadProducts);

            AddToCartCommand = new ParamCommand(param =>
            {
                if (param is ProductCardItem item)
                {
                    if (!item.IsInStock || item.AvailableCount <= 0)
                    {
                        MessageBox.Show("Товара нет в наличии.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var inCart = _applicationData.CartItems.FirstOrDefault(x => x.ProductId == item.Product.Id)?.Count ?? 0;
                    if (inCart + 1 > item.AvailableCount)
                    {
                        MessageBox.Show($"Нельзя добавить больше, чем есть на складе (доступно: {item.AvailableCount} шт.).", "Ограничение склада", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    _applicationData.AddToCart(item.Product, item.CurrentPrice);
                    MessageBox.Show($"«{item.Name}» добавлен в корзину!", "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            });

            LoadProducts();
        }

        public void LoadProducts()
        {
            OnPropertyChanged(nameof(IsGuest));
            Products.Clear();
            try
            {
                var list = _productRepository.GetAllProducts();
                foreach (var p in list)
                {
                    var lastPrice = p.Prices?.LastOrDefault()?.Price ?? 0m;
                    var lastCount = p.Counts?.LastOrDefault()?.Count ?? 0;

                    Products.Add(new ProductCardItem
                    {
                        Product = p,
                        CurrentPrice = lastPrice,
                        AvailableCount = lastCount
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить товары: {ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private class ParamCommand : ICommand
        {
            private readonly Action<object?> _execute;
            public ParamCommand(Action<object?> execute) => _execute = execute;
            public event EventHandler? CanExecuteChanged;
            public bool CanExecute(object? parameter) => true;
            public void Execute(object? parameter) => _execute(parameter);
        }
    }
}
