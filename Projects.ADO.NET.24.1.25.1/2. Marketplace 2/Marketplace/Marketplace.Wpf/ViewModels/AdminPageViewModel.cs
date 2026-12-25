using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Dtos;
using Marketplace.Wpf.ViewServices;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Marketplace.Wpf.ViewModels
{
    public class AdminProductRow
    {
        public ProductDto Product { get; set; }
        public int Id => Product.Id;
        public string Name => Product.Name;
        public string CategoryName => Product.Category?.CategoryName ?? "";
        public decimal CurrentPrice { get; set; }
        public int CurrentCount { get; set; }
        public string AddCountInput { get; set; } = "10";
        public string NewPriceInput { get; set; } = "";
    }

    public class AdminPageViewModel : ViewModelBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        public ObservableCollection<AdminProductRow> Products { get; } = new();
        public ObservableCollection<ProductCategoryDto> Categories { get; } = new();
        public ObservableCollection<OrderCardItem> AllOrders { get; } = new();

        public string NewProductName { get; set; }
        public string NewProductDescription { get; set; }
        public ProductCategoryDto SelectedCategory { get; set; }
        public string NewProductPrice { get; set; }
        public string NewProductCount { get; set; } = "10";

        public ICommand RefreshAllCommand { get; }
        public ICommand RestockProductCommand { get; }
        public ICommand UpdatePriceCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand CreateProductCommand { get; }
        public ICommand AdvanceOrderStatusCommand { get; }
        public ICommand CancelOrderCommand { get; }

        public AdminPageViewModel() { }

        public AdminPageViewModel(IProductRepository productRepository, IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;

            RefreshAllCommand = new RelayCommand(LoadAll);

            RestockProductCommand = new ParamCommand(param =>
            {
                if (param is AdminProductRow row && int.TryParse(row.AddCountInput, out int addQty) && addQty > 0)
                {
                    try
                    {
                        _productRepository.AddProductCount(new ProductCountDto
                        {
                            ProductId = row.Id,
                            Count = row.CurrentCount + addQty,
                            Date = DateTime.UtcNow,
                            ChangeReason = $"Пополнение админом (+{addQty} шт.)"
                        });
                        MessageBox.Show($"Товар «{row.Name}» пополнен на {addQty} шт.", "Склад", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadProducts();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
                }
            });

            UpdatePriceCommand = new ParamCommand(param =>
            {
                if (param is AdminProductRow row && decimal.TryParse(row.NewPriceInput, out decimal newPrice) && newPrice > 0)
                {
                    try
                    {
                        _productRepository.AddProductPrice(new ProductPriceDto { ProductId = row.Id, Price = newPrice, Date = DateTime.UtcNow });
                        MessageBox.Show($"Новая цена: {newPrice:N0} ₽", "Цена обновлена", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadProducts();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
                }
            });

            DeleteProductCommand = new ParamCommand(param =>
            {
                if (param is AdminProductRow row && MessageBox.Show($"Удалить «{row.Name}»?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        _productRepository.DeleteProduct(row.Id);
                        LoadProducts();
                    }
                    catch (Exception ex) { MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
                }
            });

            CreateProductCommand = new RelayCommand(CreateProduct);

            AdvanceOrderStatusCommand = new ParamCommand(param =>
            {
                if (param is OrderCardItem card && card.CanAdvance)
                {
                    _orderRepository.AddOrderStatus(new OrderStatusDto { OrderId = card.Id, Date = DateTime.UtcNow, Status = new StatusDto { Id = card.CurrentStatusId + 1 } });
                    LoadOrders();
                }
            });

            CancelOrderCommand = new ParamCommand(param =>
            {
                if (param is OrderCardItem card && card.CurrentStatusId != 5 && card.CurrentStatusId != 4)
                {
                    _orderRepository.AddOrderStatus(new OrderStatusDto { OrderId = card.Id, Date = DateTime.UtcNow, Status = new StatusDto { Id = 5 } });
                    LoadOrders();
                }
            });

            LoadAll();
        }

        public void LoadAll()
        {
            LoadCategories();
            LoadProducts();
            LoadOrders();
        }

        private void LoadCategories()
        {
            Categories.Clear();
            foreach (var c in _productRepository.GetAllCategories()) Categories.Add(c);
            SelectedCategory ??= Categories.FirstOrDefault();
        }

        private void LoadProducts()
        {
            Products.Clear();
            foreach (var p in _productRepository.GetAllProducts())
            {
                Products.Add(new AdminProductRow
                {
                    Product = p,
                    CurrentPrice = p.Prices?.LastOrDefault()?.Price ?? 0m,
                    CurrentCount = p.Counts?.LastOrDefault()?.Count ?? 0
                });
            }
        }

        private void LoadOrders()
        {
            AllOrders.Clear();
            foreach (var o in _orderRepository.GetAllOrders())
                AllOrders.Add(new OrderCardItem { Order = o });
        }

        private void CreateProduct()
        {
            if (string.IsNullOrWhiteSpace(NewProductName) || SelectedCategory == null ||
                !decimal.TryParse(NewProductPrice, out decimal price) || price <= 0 ||
                !int.TryParse(NewProductCount, out int count) || count < 0)
            {
                MessageBox.Show("Заполните название, категорию, цену и количество.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int id = _productRepository.CreateProduct(new ProductDto { Name = NewProductName, Description = NewProductDescription ?? "", Category = SelectedCategory });
                _productRepository.AddProductPrice(new ProductPriceDto { ProductId = id, Price = price, Date = DateTime.UtcNow });
                _productRepository.AddProductCount(new ProductCountDto { ProductId = id, Count = count, Date = DateTime.UtcNow, ChangeReason = "Добавлен админом" });

                NewProductName = NewProductDescription = NewProductPrice = "";
                OnPropertyChanged(nameof(NewProductName));
                OnPropertyChanged(nameof(NewProductDescription));
                OnPropertyChanged(nameof(NewProductPrice));
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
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
