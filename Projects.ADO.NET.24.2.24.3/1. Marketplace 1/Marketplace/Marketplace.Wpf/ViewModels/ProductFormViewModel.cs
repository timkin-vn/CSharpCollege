using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;
using Marketplace.Wpf.ViewServices;
using System.Globalization;

namespace Marketplace.Wpf.ViewModels
{
    public class ProductFormViewModel : ViewModelBase
    {
        private readonly IProductService _productService;

        private readonly ICategoryService _categoryService;

        private readonly INotificationService _notifications;

        private int _id;
        private string _name = string.Empty;
        private string _sku = string.Empty;
        private string _description = string.Empty;
        private string _priceText = string.Empty;
        private string _countText = "0";
        private bool _isActive = true;
        private ProductCategory? _selectedCategory;
        private string _errorText = string.Empty;
        private string _windowTitle = "Новый товар";

        private RelayCommand? _saveCommand;
        private RelayCommand? _cancelCommand;

        public ProductFormViewModel(
            IProductService productService,
            ICategoryService categoryService,
            INotificationService notifications,
            ProductImagesEditorViewModel imagesEditor,
            ProductCharacteristicsEditorViewModel characteristicsEditor)
        {
            _productService = productService;
            _categoryService = categoryService;
            _notifications = notifications;
            ImagesEditor = imagesEditor;
            CharacteristicsEditor = characteristicsEditor;
        }

        public ProductImagesEditorViewModel ImagesEditor { get; }

        public ProductCharacteristicsEditorViewModel CharacteristicsEditor { get; }

        public IReadOnlyList<ProductCategory> Categories { get; private set; } = new List<ProductCategory>();

        public Action<bool>? CloseRequested { get; set; }

        public string WindowTitle { get => _windowTitle; private set => SetProperty(ref _windowTitle, value); }

        public string Name { get => _name; set => SetProperty(ref _name, value); }

        public string Sku { get => _sku; set => SetProperty(ref _sku, value); }

        public string Description { get => _description; set => SetProperty(ref _description, value); }

        public string PriceText { get => _priceText; set => SetProperty(ref _priceText, value); }

        public string CountText { get => _countText; set => SetProperty(ref _countText, value); }

        public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }

        public ProductCategory? SelectedCategory { get => _selectedCategory; set => SetProperty(ref _selectedCategory, value); }

        public string ErrorText { get => _errorText; private set => SetProperty(ref _errorText, value); }

        public RelayCommand SaveCommand => _saveCommand ??= new RelayCommand(Save);

        public RelayCommand CancelCommand => _cancelCommand ??= new RelayCommand(() => CloseRequested?.Invoke(false));

        /// <summary>productId = null — создание нового товара.</summary>
        public void Initialize(int? productId)
        {
            Categories = _categoryService.GetAll(null, null).ToList();
            OnPropertyChanged(nameof(Categories));

            if (productId.HasValue)
            {
                var product = _productService.GetProductById(productId.Value)
                    ?? throw new ServiceValidationException("Товар не найден.");

                _id = product.Id;
                WindowTitle = "Редактирование товара";
                Name = product.Name;
                Sku = product.Sku;
                Description = product.Description;
                IsActive = product.IsActive;
                PriceText = product.CurrentPrice.ToString("0.##", CultureInfo.CurrentCulture);
                CountText = product.CurrentCount.ToString();
                SelectedCategory = Categories.FirstOrDefault(c => c.Id == product.Category.Id);
            }

            ImagesEditor.Load(_id);
            CharacteristicsEditor.Load(_id);
        }

        private void Save()
        {
            var errors = new List<string>();

            if (!TryParsePrice(PriceText, out var price))
            {
                errors.Add("Укажите цену числом, например 1999,90.");
            }

            if (!int.TryParse(CountText, out var count))
            {
                errors.Add("Остаток должен быть целым числом.");
            }

            errors.AddRange(ImagesEditor.Validate());
            errors.AddRange(CharacteristicsEditor.Validate());

            if (errors.Count > 0)
            {
                ErrorText = string.Join(Environment.NewLine, errors);
                return;
            }

            var now = DateTime.Now;
            var product = new Product
            {
                Id = _id,
                Name = Name,
                Sku = Sku,
                Description = Description,
                Category = SelectedCategory ?? new ProductCategory(),
                IsActive = IsActive,
                Prices = new List<ProductPrice> { new ProductPrice { Price = price, Date = now } },
                Counts = new List<ProductCount>
                {
                    new ProductCount
                    {
                        Count = count,
                        Date = now,
                        ChangeReason = _id == 0 ? "Начальный остаток" : "Корректировка администратором",
                    },
                },
            };

            try
            {
                if (_id == 0)
                {
                    _id = _productService.CreateProduct(product);
                }
                else
                {
                    _productService.UpdateProduct(product);
                }

                ImagesEditor.Save(_id);
                CharacteristicsEditor.Save(_id);

                _notifications.Success($"Товар «{product.Name}» сохранён.");
                CloseRequested?.Invoke(true);
            }
            catch (ServiceValidationException ex)
            {
                ErrorText = ex.Message;
            }
            catch (Exception ex)
            {
                ErrorText = "Ошибка сохранения: " + ex.Message;
            }
        }

        private static bool TryParsePrice(string text, out decimal price)
        {
            var normalized = (text ?? string.Empty).Trim().Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out price);
        }
    }
}
