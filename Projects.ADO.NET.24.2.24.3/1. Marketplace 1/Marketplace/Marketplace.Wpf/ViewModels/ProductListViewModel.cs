using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;
using Marketplace.Wpf.ViewServices;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;

namespace Marketplace.Wpf.ViewModels
{
    public record ProductSortOption(string Label, ProductSortField Field);

    public class ProductListViewModel : ViewModelBase, IAdminSection
    {
        private readonly IProductService _productService;

        private readonly ICategoryService _categoryService;

        private readonly INotificationService _notifications;

        private readonly IDialogService _dialogs;

        private readonly IServiceProvider _serviceProvider;

        private string _searchText = string.Empty;
        private ProductCategory _selectedCategoryFilter;
        private int _statusFilterIndex;
        private bool _onlyLowStock;
        private ProductSortOption _selectedSort;
        private bool _sortDescending = true;
        private Product? _selectedProduct;
        private bool _suspendRefresh;

        private RelayCommand? _addCommand;
        private RelayCommand? _editCommand;
        private RelayCommand? _deleteCommand;
        private RelayCommand? _toggleActiveCommand;
        private RelayCommand? _resetFiltersCommand;

        public ProductListViewModel(
            IProductService productService,
            ICategoryService categoryService,
            INotificationService notifications,
            IDialogService dialogs,
            IServiceProvider serviceProvider)
        {
            _productService = productService;
            _categoryService = categoryService;
            _notifications = notifications;
            _dialogs = dialogs;
            _serviceProvider = serviceProvider;

            SortOptions = new[]
            {
                new ProductSortOption("По дате изменения", ProductSortField.UpdatedAt),
                new ProductSortOption("По дате создания", ProductSortField.CreatedAt),
                new ProductSortOption("По названию", ProductSortField.Name),
                new ProductSortOption("По артикулу", ProductSortField.Sku),
                new ProductSortOption("По цене", ProductSortField.Price),
                new ProductSortOption("По остатку", ProductSortField.Count),
            };
            _selectedSort = SortOptions[0];
            _selectedCategoryFilter = AllCategories;
        }

        public string Title => "Товары";

        private static ProductCategory AllCategories { get; } = new ProductCategory { Id = 0, Name = "Все категории" };

        public string[] StatusFilters { get; } = { "Все", "Только активные", "Только неактивные" };

        public ProductSortOption[] SortOptions { get; }

        public ObservableCollection<ProductCategory> CategoryFilterItems { get; } = new ObservableCollection<ProductCategory>();

        public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();

        /// <summary>Устанавливается представлением: открывает модальную форму товара.</summary>
        public Func<ProductFormViewModel, bool?>? ShowFormDialog { get; set; }

        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) Refresh(); } }

        public ProductCategory SelectedCategoryFilter
        {
            get => _selectedCategoryFilter;
            set { if (SetProperty(ref _selectedCategoryFilter, value ?? AllCategories)) Refresh(); }
        }

        public int StatusFilterIndex { get => _statusFilterIndex; set { if (SetProperty(ref _statusFilterIndex, value)) Refresh(); } }

        public bool OnlyLowStock { get => _onlyLowStock; set { if (SetProperty(ref _onlyLowStock, value)) Refresh(); } }

        public ProductSortOption SelectedSort
        {
            get => _selectedSort;
            set { if (SetProperty(ref _selectedSort, value ?? SortOptions[0])) Refresh(); }
        }

        public bool SortDescending { get => _sortDescending; set { if (SetProperty(ref _sortDescending, value)) Refresh(); } }

        public Product? SelectedProduct { get => _selectedProduct; set => SetProperty(ref _selectedProduct, value); }

        public RelayCommand AddCommand => _addCommand ??= new RelayCommand(Add);

        public RelayCommand EditCommand => _editCommand ??= new RelayCommand(Edit);

        public RelayCommand DeleteCommand => _deleteCommand ??= new RelayCommand(Delete);

        public RelayCommand ToggleActiveCommand => _toggleActiveCommand ??= new RelayCommand(ToggleActive);

        public RelayCommand ResetFiltersCommand => _resetFiltersCommand ??= new RelayCommand(ResetFilters);

        public void Refresh()
        {
            if (_suspendRefresh)
            {
                return;
            }

            _suspendRefresh = true;
            try
            {
                ReloadCategoryFilter();

                var filter = new ProductFilter
                {
                    Search = SearchText,
                    CategoryId = SelectedCategoryFilter.Id > 0 ? SelectedCategoryFilter.Id : null,
                    IsActive = StatusFilterIndex switch { 1 => true, 2 => false, _ => null },
                    OnlyLowStock = OnlyLowStock,
                    SortBy = SelectedSort.Field,
                    Descending = SortDescending,
                };

                var selectedId = SelectedProduct?.Id;
                Products.Clear();
                foreach (var product in _productService.GetProducts(filter))
                {
                    Products.Add(product);
                }

                SelectedProduct = Products.FirstOrDefault(p => p.Id == selectedId);
            }
            catch (Exception ex)
            {
                _notifications.Error("Не удалось загрузить товары: " + ex.Message);
            }
            finally
            {
                _suspendRefresh = false;
            }
        }

        private void ReloadCategoryFilter()
        {
            var currentId = SelectedCategoryFilter.Id;

            CategoryFilterItems.Clear();
            CategoryFilterItems.Add(AllCategories);
            foreach (var category in _categoryService.GetAll(null, null))
            {
                CategoryFilterItems.Add(category);
            }

            _selectedCategoryFilter = CategoryFilterItems.FirstOrDefault(c => c.Id == currentId) ?? AllCategories;
            OnPropertyChanged(nameof(SelectedCategoryFilter));
        }

        private void ResetFilters()
        {
            _suspendRefresh = true;
            SearchText = string.Empty;
            SelectedCategoryFilter = AllCategories;
            StatusFilterIndex = 0;
            OnlyLowStock = false;
            SelectedSort = SortOptions[0];
            SortDescending = true;
            _suspendRefresh = false;

            Refresh();
        }

        private void OpenForm(int? productId)
        {
            try
            {
                var form = _serviceProvider.GetRequiredService<ProductFormViewModel>();
                form.Initialize(productId);

                if (ShowFormDialog?.Invoke(form) == true)
                {
                    Refresh();
                }
            }
            catch (Exception ex)
            {
                _notifications.Error(ex.Message);
            }
        }

        private void Add() => OpenForm(null);

        private void Edit()
        {
            if (SelectedProduct == null)
            {
                _notifications.Error("Выберите товар в таблице.");
                return;
            }

            OpenForm(SelectedProduct.Id);
        }

        private void Delete()
        {
            var product = SelectedProduct;
            if (product == null)
            {
                _notifications.Error("Выберите товар в таблице.");
                return;
            }

            var question = $"Удалить товар «{product.Name}»?\n\n" +
                           "Если товар уже есть в заказах, он не будет удалён из базы: " +
                           "его только скроют и деактивируют, чтобы сохранить историю заказов.";
            if (!_dialogs.Confirm(question))
            {
                return;
            }

            try
            {
                var result = _productService.DeleteProduct(product.Id);
                switch (result)
                {
                    case ProductDeleteResult.Deleted:
                        _notifications.Success($"Товар «{product.Name}» удалён.");
                        break;
                    case ProductDeleteResult.Deactivated:
                        _notifications.Success($"Товар «{product.Name}» есть в заказах: он скрыт и деактивирован.");
                        break;
                    default:
                        _notifications.Error("Товар не найден.");
                        break;
                }

                Refresh();
            }
            catch (ServiceValidationException ex)
            {
                _notifications.Error(ex.Message);
            }
            catch (Exception ex)
            {
                _notifications.Error("Ошибка удаления: " + ex.Message);
            }
        }

        private void ToggleActive()
        {
            var product = SelectedProduct;
            if (product == null)
            {
                _notifications.Error("Выберите товар в таблице.");
                return;
            }

            try
            {
                _productService.SetProductActive(product.Id, !product.IsActive);
                _notifications.Success(product.IsActive
                    ? $"Товар «{product.Name}» деактивирован."
                    : $"Товар «{product.Name}» активирован.");
                Refresh();
            }
            catch (Exception ex)
            {
                _notifications.Error("Ошибка изменения статуса: " + ex.Message);
            }
        }
    }
}
