namespace Marketplace.Wpf.ViewModels
{
    // ЗАГЛУШКА. Файл полностью заменяет человек 3 (ветка feature/admin-panel-products).
    public class ProductListViewModel : ViewModelBase, IAdminSection
    {
        public string Title => "Товары";

        public void Refresh() { }
    }
}
