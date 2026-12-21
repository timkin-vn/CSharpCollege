namespace Marketplace.Wpf.ViewModels
{
    // ЗАГЛУШКА. Файл полностью заменяет человек 4 (ветка feature/admin-panel-media).
    public class ProductCharacteristicsEditorViewModel : ViewModelBase, IProductPartEditor
    {
        public void Load(int productId) { }

        public IEnumerable<string> Validate() => Enumerable.Empty<string>();

        public void Save(int productId) { }
    }
}
