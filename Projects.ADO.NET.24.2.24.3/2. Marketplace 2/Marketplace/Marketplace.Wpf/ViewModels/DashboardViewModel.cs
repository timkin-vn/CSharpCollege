using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class DashboardViewModel : ViewModelBase, IAdminSection
    {
        private readonly IDashboardService _dashboardService;

        private readonly INotificationService _notifications;

        private int _categoriesCount;
        private int _productsCount;
        private int _activeProductsCount;
        private int _inactiveProductsCount;
        private int _lowStockThreshold = ProductFilter.DefaultLowStockThreshold;
        private IEnumerable<Product> _lowStockProducts = new List<Product>();
        private IEnumerable<Product> _recentlyAddedProducts = new List<Product>();
        private IEnumerable<Product> _recentlyUpdatedProducts = new List<Product>();

        public DashboardViewModel(IDashboardService dashboardService, INotificationService notifications)
        {
            _dashboardService = dashboardService;
            _notifications = notifications;
        }

        public string Title => "Главная";

        public int CategoriesCount { get => _categoriesCount; private set => SetProperty(ref _categoriesCount, value); }

        public int ProductsCount { get => _productsCount; private set => SetProperty(ref _productsCount, value); }

        public int ActiveProductsCount { get => _activeProductsCount; private set => SetProperty(ref _activeProductsCount, value); }

        public int InactiveProductsCount { get => _inactiveProductsCount; private set => SetProperty(ref _inactiveProductsCount, value); }

        public int LowStockThreshold { get => _lowStockThreshold; private set => SetProperty(ref _lowStockThreshold, value); }

        public string LowStockTitle => $"Низкий остаток (≤ {LowStockThreshold})";

        public IEnumerable<Product> LowStockProducts { get => _lowStockProducts; private set => SetProperty(ref _lowStockProducts, value); }

        public IEnumerable<Product> RecentlyAddedProducts { get => _recentlyAddedProducts; private set => SetProperty(ref _recentlyAddedProducts, value); }

        public IEnumerable<Product> RecentlyUpdatedProducts { get => _recentlyUpdatedProducts; private set => SetProperty(ref _recentlyUpdatedProducts, value); }

        public void Refresh()
        {
            try
            {
                var stats = _dashboardService.GetStats();

                CategoriesCount = stats.CategoriesCount;
                ProductsCount = stats.ProductsCount;
                ActiveProductsCount = stats.ActiveProductsCount;
                InactiveProductsCount = stats.InactiveProductsCount;
                LowStockThreshold = stats.LowStockThreshold;
                OnPropertyChanged(nameof(LowStockTitle));
                LowStockProducts = stats.LowStockProducts.ToList();
                RecentlyAddedProducts = stats.RecentlyAddedProducts.ToList();
                RecentlyUpdatedProducts = stats.RecentlyUpdatedProducts.ToList();
            }
            catch (Exception ex)
            {
                _notifications.Error("Не удалось загрузить статистику: " + ex.Message);
            }
        }
    }
}
