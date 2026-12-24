using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;
using Marketplace.Wpf.ViewServices;
using Microsoft.Win32;
using System.Collections.ObjectModel;

namespace Marketplace.Wpf.ViewModels
{
    public class ImageItemViewModel : ViewModelBase
    {
        private bool _isMain;

        public ImageItemViewModel(string path, string fullPath, bool isMain)
        {
            Path = path;
            FullPath = fullPath;
            _isMain = isMain;
        }

        public string Path { get; }

        public string FullPath { get; }

        public bool IsMain { get => _isMain; set => SetProperty(ref _isMain, value); }
    }

    public class ProductImagesEditorViewModel : ViewModelBase, IProductPartEditor
    {
        private readonly IProductMediaService _mediaService;

        private readonly IFileStorageService _fileStorage;

        private readonly INotificationService _notifications;

        private ImageItemViewModel? _selectedItem;

        private RelayCommand? _addCommand;
        private RelayCommand? _removeCommand;
        private RelayCommand? _setMainCommand;

        public ProductImagesEditorViewModel(
            IProductMediaService mediaService,
            IFileStorageService fileStorage,
            INotificationService notifications)
        {
            _mediaService = mediaService;
            _fileStorage = fileStorage;
            _notifications = notifications;
        }

        public ObservableCollection<ImageItemViewModel> Items { get; } = new ObservableCollection<ImageItemViewModel>();

        public ImageItemViewModel? SelectedItem { get => _selectedItem; set => SetProperty(ref _selectedItem, value); }

        public RelayCommand AddCommand => _addCommand ??= new RelayCommand(Add);

        public RelayCommand RemoveCommand => _removeCommand ??= new RelayCommand(Remove);

        public RelayCommand SetMainCommand => _setMainCommand ??= new RelayCommand(SetMain);

        public void Load(int productId)
        {
            Items.Clear();
            if (productId <= 0)
            {
                return;
            }

            foreach (var image in _mediaService.GetImages(productId))
            {
                Items.Add(new ImageItemViewModel(image.Path, _fileStorage.GetFullPath(image.Path), image.IsMain));
            }
        }

        public IEnumerable<string> Validate()
        {
            if (Items.Count > IProductMediaService.MaxImages)
            {
                yield return $"Можно загрузить не более {IProductMediaService.MaxImages} изображений.";
            }
        }

        public void Save(int productId)
        {
            _mediaService.SaveImages(productId, Items.Select((item, index) => new ProductImage
            {
                Path = item.Path,
                IsMain = item.IsMain,
                SortOrder = index,
            }));
        }

        private void Add()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите изображения товара",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.webp;*.gif",
                Multiselect = true,
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            foreach (var file in dialog.FileNames)
            {
                if (Items.Count >= IProductMediaService.MaxImages)
                {
                    _notifications.Error($"Можно загрузить не более {IProductMediaService.MaxImages} изображений.");
                    break;
                }

                try
                {
                    var path = _fileStorage.SaveImage(file, "products");
                    Items.Add(new ImageItemViewModel(path, _fileStorage.GetFullPath(path), Items.Count == 0));
                }
                catch (ServiceValidationException ex)
                {
                    _notifications.Error(ex.Message);
                }
                catch (Exception ex)
                {
                    _notifications.Error("Не удалось загрузить изображение: " + ex.Message);
                }
            }
        }

        private void Remove()
        {
            if (SelectedItem == null)
            {
                _notifications.Error("Выберите изображение.");
                return;
            }

            var wasMain = SelectedItem.IsMain;
            Items.Remove(SelectedItem);

            // Файл на диске не удаляем: он может ещё использоваться сохранённой версией товара.
            if (wasMain && Items.Count > 0)
            {
                Items[0].IsMain = true;
            }
        }

        private void SetMain()
        {
            if (SelectedItem == null)
            {
                _notifications.Error("Выберите изображение.");
                return;
            }

            foreach (var item in Items)
            {
                item.IsMain = ReferenceEquals(item, SelectedItem);
            }
        }
    }
}
