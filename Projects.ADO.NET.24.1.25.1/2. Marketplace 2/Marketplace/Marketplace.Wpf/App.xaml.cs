using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAccess.EF.DataContext;
using Marketplace.DataAccess.EF.Repositories;
using Marketplace.DataAccess.Repositories;
using Marketplace.Wpf.ViewModels;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Marketplace.Wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider;

        public App()
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            _serviceProvider = serviceCollection.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<MarketplaceContext>();
            services.AddSingleton<IClientRepository, ClientRepositoryEF>();
            services.AddSingleton<IProductRepository, ProductRepositoryEF>();
            services.AddSingleton<IOrderRepository, OrderRepositoryEF>();
            services.AddSingleton<IAdministratorRepository, AdministratorRepositoryEF>();
            services.AddSingleton<IProductAdministratorRepository, ProductAdministratorRepositoryEF>();

            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IAdministratorService, AdministratorService>();
            services.AddScoped<IProductAdministratorService, ProductAdministratorService>();

            services.AddSingleton<MainWindow>();
            services.AddSingleton<OrderWindow>();
            services.AddSingleton<AddProductDialog>();
            services.AddSingleton<StartPage>();
            services.AddSingleton<UserLoginPage>();
            services.AddSingleton<ClientRegistrationPage>();
            services.AddSingleton<AdministratorRegistrationPage>();
            services.AddSingleton<AdministratorLoginPage>();
            services.AddSingleton<AdministratorPage>();
            services.AddSingleton<SimplePage>();
            services.AddSingleton<ProductPage>();
            services.AddSingleton<ProductListPage>();

            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<StartPageViewModel>();
            services.AddSingleton<UserLoginPageViewModel>();
            services.AddSingleton<ClientRegistrationPageViewModel>();
            services.AddSingleton<SimplePageViewModel>();
            services.AddSingleton<AdministratorRegisterPageViewModel>();
            services.AddSingleton<AdministratorLoginPageViewModel>();
            services.AddSingleton<AdministratorPageViewModel>();
            services.AddSingleton<ProductListPageViewModel>();
            services.AddSingleton<ProductPageViewModel>();
            services.AddSingleton<AddProductViewModel>();
            services.AddSingleton<OrderViewModel>();

            services.AddSingleton<ContentManager>();
            services.AddSingleton<ApplicationData>();
            services.AddSingleton<PageManager>();
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var mainWindow = _serviceProvider.GetService<MainWindow>();
            var contentManager = _serviceProvider.GetService<ContentManager>();
            contentManager.MainWindow = mainWindow;
            Current.MainWindow = mainWindow;
            mainWindow.Show();
        }
    }
}
