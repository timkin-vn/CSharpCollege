using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class AdminShellViewModel : ViewModelBase
    {
        private readonly DashboardViewModel _dashboard;

        private readonly CategoryListViewModel _categories;

        private readonly ProductListViewModel _products;

        private readonly IAdminSession _session;

        private IAdminSection? _currentSection;

        private RelayCommand? _showDashboard;
        private RelayCommand? _showCategories;
        private RelayCommand? _showProducts;
        private RelayCommand? _logout;

        public AdminShellViewModel(
            DashboardViewModel dashboard,
            CategoryListViewModel categories,
            ProductListViewModel products,
            NotificationService notifications,
            IAdminSession session)
        {
            _dashboard = dashboard;
            _categories = categories;
            _products = products;
            _session = session;
            Notifications = notifications;
        }

        public NotificationService Notifications { get; }

        public string AdminLogin => _session.Login ?? string.Empty;

        public Action? CloseRequested { get; set; }

        public IAdminSection? CurrentSection
        {
            get => _currentSection;
            private set
            {
                if (SetProperty(ref _currentSection, value))
                {
                    OnPropertyChanged(nameof(CurrentTitle));
                    OnPropertyChanged(nameof(IsDashboardActive));
                    OnPropertyChanged(nameof(IsCategoriesActive));
                    OnPropertyChanged(nameof(IsProductsActive));
                }
            }
        }

        public string CurrentTitle => CurrentSection?.Title ?? string.Empty;

        public bool IsDashboardActive => ReferenceEquals(CurrentSection, _dashboard);

        public bool IsCategoriesActive => ReferenceEquals(CurrentSection, _categories);

        public bool IsProductsActive => ReferenceEquals(CurrentSection, _products);

        public RelayCommand ShowDashboard => _showDashboard ??= new RelayCommand(() => Navigate(_dashboard));

        public RelayCommand ShowCategories => _showCategories ??= new RelayCommand(() => Navigate(_categories));

        public RelayCommand ShowProducts => _showProducts ??= new RelayCommand(() => Navigate(_products));

        public RelayCommand Logout => _logout ??= new RelayCommand(() =>
        {
            _session.SignOut();
            CloseRequested?.Invoke();
        });

        public void Start()
        {
            OnPropertyChanged(nameof(AdminLogin));
            Navigate(_dashboard);
        }

        private void Navigate(IAdminSection section)
        {
            CurrentSection = section;
            section.Refresh();
        }
    }
}
