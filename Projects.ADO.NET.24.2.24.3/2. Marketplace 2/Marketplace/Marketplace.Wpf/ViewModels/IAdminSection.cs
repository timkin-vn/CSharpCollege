namespace Marketplace.Wpf.ViewModels
{
    /// <summary>Раздел админ-панели (дашборд, категории, товары). Refresh вызывается при каждом открытии раздела.</summary>
    public interface IAdminSection
    {
        string Title { get; }

        void Refresh();
    }
}
