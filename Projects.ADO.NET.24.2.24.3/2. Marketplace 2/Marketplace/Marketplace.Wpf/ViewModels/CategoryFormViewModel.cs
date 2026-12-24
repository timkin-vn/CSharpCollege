using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;
using Marketplace.Wpf.ViewServices;
using Microsoft.Win32;

namespace Marketplace.Wpf.ViewModels
{
    public class CategoryFormViewModel : ViewModelBase
    {
        private readonly ICategoryService _categoryService;

        private readonly IFileStorageService _fileStorage;

        private readonly INotificationService _notifications;

        private int _id;
        private string _name = string.Empty;
        private string _description = string.Empty;
        private string _sortOrderText = "0";
        private bool _isActive = true;
        private string? _imagePath;
        private string _errorText = string.Empty;
        private string _windowTitle = "Новая категория";

        private RelayCommand? _saveCommand;
        private RelayCommand? _cancelCommand;
        private RelayCommand? _chooseImageCommand;
        private RelayCommand? _clearImageCommand;

        public CategoryFormViewModel(
            ICategoryService categoryService,
            IFileStorageService fileStorage,
            INotificationService notifications)
        {
            _categoryService = categoryService;
            _fileStorage = fileStorage;
            _notifications = notifications;
        }

        /// <summary>true = сохранено, false = отмена. Окно подписывается и закрывается.</summary>
        public Action<bool>? CloseRequested { get; set; }

        public string WindowTitle { get => _windowTitle; private set => SetProperty(ref _windowTitle, value); }

        public string Name { get => _name; set => SetProperty(ref _name, value); }

        public string Description { get => _description; set => SetProperty(ref _description, value); }

        public string SortOrderText { get => _sortOrderText; set => SetProperty(ref _sortOrderText, value); }

        public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }

        public string ErrorText { get => _errorText; private set => SetProperty(ref _errorText, value); }

        public string? ImagePath
        {
            get => _imagePath;
            private set
            {
                if (SetProperty(ref _imagePath, value))
                {
                    OnPropertyChanged(nameof(ImageFullPath));
                    OnPropertyChanged(nameof(HasImage));
                }
            }
        }

        public bool HasImage => !string.IsNullOrEmpty(ImagePath);

        public string? ImageFullPath => HasImage ? _fileStorage.GetFullPath(ImagePath!) : null;

        public RelayCommand SaveCommand => _saveCommand ??= new RelayCommand(Save);

        public RelayCommand CancelCommand => _cancelCommand ??= new RelayCommand(() => CloseRequested?.Invoke(false));

        public RelayCommand ChooseImageCommand => _chooseImageCommand ??= new RelayCommand(ChooseImage);

        public RelayCommand ClearImageCommand => _clearImageCommand ??= new RelayCommand(() => ImagePath = null);

        public void Initialize(ProductCategory? category)
        {
            if (category == null)
            {
                return;
            }

            _id = category.Id;
            WindowTitle = "Редактирование категории";
            Name = category.Name;
            Description = category.Description;
            SortOrderText = category.SortOrder.ToString();
            IsActive = category.IsActive;
            ImagePath = category.ImagePath;
        }

        private void ChooseImage()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите изображение категории",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.webp;*.gif",
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                ImagePath = _fileStorage.SaveImage(dialog.FileName, "categories");
                ErrorText = string.Empty;
            }
            catch (ServiceValidationException ex)
            {
                ErrorText = ex.Message;
            }
            catch (Exception ex)
            {
                ErrorText = "Не удалось загрузить изображение: " + ex.Message;
            }
        }

        private void Save()
        {
            if (!int.TryParse(SortOrderText, out var sortOrder) || sortOrder < 0)
            {
                ErrorText = "Порядок отображения должен быть целым числом, не меньше 0.";
                return;
            }

            var category = new ProductCategory
            {
                Id = _id,
                Name = Name,
                Description = Description,
                SortOrder = sortOrder,
                IsActive = IsActive,
                ImagePath = ImagePath,
            };

            try
            {
                if (_id == 0)
                {
                    _categoryService.Create(category);
                    _notifications.Success($"Категория «{category.Name}» создана.");
                }
                else
                {
                    _categoryService.Update(category);
                    _notifications.Success($"Категория «{category.Name}» сохранена.");
                }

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
    }
}
