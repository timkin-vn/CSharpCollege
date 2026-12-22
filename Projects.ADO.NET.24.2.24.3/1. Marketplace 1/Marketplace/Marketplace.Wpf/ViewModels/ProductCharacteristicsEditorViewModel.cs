using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.ViewServices;
using System.Collections.ObjectModel;

namespace Marketplace.Wpf.ViewModels
{
    /// <summary>Строка таблицы характеристик. Нужен конструктор без параметров для добавления строк в DataGrid.</summary>
    public class CharacteristicItem
    {
        public string Name { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;
    }

    public class ProductCharacteristicsEditorViewModel : ViewModelBase, IProductPartEditor
    {
        private readonly IProductMediaService _mediaService;

        private CharacteristicItem? _selectedItem;

        private RelayCommand? _addCommand;
        private RelayCommand? _removeCommand;

        public ProductCharacteristicsEditorViewModel(IProductMediaService mediaService)
        {
            _mediaService = mediaService;
        }

        public ObservableCollection<CharacteristicItem> Items { get; } = new ObservableCollection<CharacteristicItem>();

        public CharacteristicItem? SelectedItem { get => _selectedItem; set => SetProperty(ref _selectedItem, value); }

        public RelayCommand AddCommand => _addCommand ??= new RelayCommand(() =>
        {
            var item = new CharacteristicItem();
            Items.Add(item);
            SelectedItem = item;
        });

        public RelayCommand RemoveCommand => _removeCommand ??= new RelayCommand(() =>
        {
            if (SelectedItem != null)
            {
                Items.Remove(SelectedItem);
            }
        });

        public void Load(int productId)
        {
            Items.Clear();
            if (productId <= 0)
            {
                return;
            }

            foreach (var c in _mediaService.GetCharacteristics(productId))
            {
                Items.Add(new CharacteristicItem { Name = c.Name, Value = c.Value });
            }
        }

        public IEnumerable<string> Validate()
        {
            var filled = Items.Where(i => !IsEmpty(i)).ToList();

            if (filled.Any(i => string.IsNullOrWhiteSpace(i.Name) || string.IsNullOrWhiteSpace(i.Value)))
            {
                yield return "У каждой характеристики должны быть название и значение.";
            }

            var duplicate = filled
                .Where(i => !string.IsNullOrWhiteSpace(i.Name))
                .GroupBy(i => i.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(g => g.Count() > 1);
            if (duplicate != null)
            {
                yield return $"Характеристика «{duplicate.Key}» указана несколько раз.";
            }
        }

        public void Save(int productId)
        {
            _mediaService.SaveCharacteristics(productId, Items.Where(i => !IsEmpty(i)).Select(i => new ProductCharacteristic
            {
                Name = i.Name,
                Value = i.Value,
            }));
        }

        private static bool IsEmpty(CharacteristicItem item) =>
            string.IsNullOrWhiteSpace(item.Name) && string.IsNullOrWhiteSpace(item.Value);
    }
}
