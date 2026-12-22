using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;
using Marketplace.Wpf.ViewServices;
using System.Collections.ObjectModel;

namespace Marketplace.Wpf.ViewModels
{
    public class CategoryListViewModel : ViewModelBase, IAdminSection
    {
        private readonly ICategoryService _categoryService;

        private readonly IFileStorageService _fileStorage;

        private readonly INotificationService _notifications;

        private readonly IDialogService _dialogs;

        private string _searchText = string.Empty;
        private int _statusFilterIndex;
        private ProductCategory? _selectedCategory;
        private bool _isLoading;

        private RelayCommand? _addCommand;
        private RelayCommand? _editCommand;
        private RelayCommand? _deleteCommand;
        private RelayCommand? _toggleActiveCommand;

        public CategoryListViewModel(
            ICategoryService categoryService,
            IFileStorageService fileStorage,
            INotificationService notifications,
            IDialogService dialogs)
        {
            _categoryService = categoryService;
            _fileStorage = fileStorage;
            _notifications = notifications;
            _dialogs = dialogs;
        }

        public string Title => "Категории";

        public string[] StatusFilters { get; } = { "Все", "Только активные", "Только неактивные" };

        public ObservableCollection<ProductCategory> Categories { get; } = new ObservableCollection<ProductCategory>();

        /// <summary>Устанавливается представлением: открывает модальное окно формы, возвращает true при сохранении.</summary>
        public Func<CategoryFormViewModel, bool?>? ShowFormDialog { get; set; }

        public string SearchText
        {
            get => _searchText;
            set { if (SetProperty(ref _searchText, value)) Refresh(); }
        }

        public int StatusFilterIndex
        {
            get => _statusFilterIndex;
            set { if (SetProperty(ref _statusFilterIndex, value)) Refresh(); }
        }

        public ProductCategory? SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        public RelayCommand AddCommand => _addCommand ??= new RelayCommand(Add);

        public RelayCommand EditCommand => _editCommand ??= new RelayCommand(Edit);

        public RelayCommand DeleteCommand => _deleteCommand ??= new RelayCommand(Delete);

        public RelayCommand ToggleActiveCommand => _toggleActiveCommand ??= new RelayCommand(ToggleActive);

        public void Refresh()
        {
            if (_isLoading)
            {
                return;
            }

            _isLoading = true;
            try
            {
                bool? isActive = StatusFilterIndex switch { 1 => true, 2 => false, _ => null };
                var selectedId = SelectedCategory?.Id;

                Categories.Clear();
                foreach (var category in _categoryService.GetAll(SearchText, isActive))
                {
                    Categories.Add(category);
                }

                SelectedCategory = Categories.FirstOrDefault(c => c.Id == selectedId);
            }
            catch (Exception ex)
            {
                _notifications.Error("Не удалось загрузить категории: " + ex.Message);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private CategoryFormViewModel CreateForm() =>
            new CategoryFormViewModel(_categoryService, _fileStorage, _notifications);

        private void Add()
        {
            var form = CreateForm();
            if (ShowFormDialog?.Invoke(form) == true)
            {
                Refresh();
            }
        }

        private void Edit()
        {
            if (SelectedCategory == null)
            {
                _notifications.Error("Выберите категорию в таблице.");
                return;
            }

            var form = CreateForm();
            form.Initialize(SelectedCategory);
            if (ShowFormDialog?.Invoke(form) == true)
            {
                Refresh();
            }
        }

        private void Delete()
        {
            var category = SelectedCategory;
            if (category == null)
            {
                _notifications.Error("Выберите категорию в таблице.");
                return;
            }

            if (!_dialogs.Confirm($"Удалить категорию «{category.Name}»? Действие необратимо."))
            {
                return;
            }

            try
            {
                _categoryService.Delete(category.Id);
                _notifications.Success($"Категория «{category.Name}» удалена.");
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
            var category = SelectedCategory;
            if (category == null)
            {
                _notifications.Error("Выберите категорию в таблице.");
                return;
            }

            try
            {
                _categoryService.SetActive(category.Id, !category.IsActive);
                _notifications.Success(category.IsActive
                    ? $"Категория «{category.Name}» деактивирована."
                    : $"Категория «{category.Name}» активирована.");
                Refresh();
            }
            catch (Exception ex)
            {
                _notifications.Error("Ошибка изменения статуса: " + ex.Message);
            }
        }
    }
}
