using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.Wpf.Modules;
using Marketplace.Wpf.ViewModels;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Marketplace.Wpf
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            _serviceProvider = serviceCollection.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IClientRepository, ClientRepositoryDapper>();
            services.AddSingleton<IProductRepository, ProductRepositoryDapper>();
            services.AddSingleton<IOrderRepository, OrderRepositoryDapper>();

            services.AddSingleton<IClientService, ClientService>();
            services.AddSingleton<IProductService, ProductService>();
            services.AddSingleton<IOrderService, OrderService>();

            services.AddSingleton<MainWindow>();
            services.AddSingleton<StartPage>();
            services.AddSingleton<ClientLoginPage>();
            services.AddSingleton<ClientRegistrationPage>();

            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<StartPageViewModel>();
            services.AddSingleton<ClientLoginPageViewModel>();
            services.AddSingleton<ClientRegistrationPageViewModel>();

            services.AddSingleton<ContentManager>();

            services.AddAdminBase();
            services.AddCategoriesModule();
            services.AddProductsModule();
            services.AddMediaModule();
            services.AddClientShop();
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var mainWindow = _serviceProvider.GetService<MainWindow>();
            var contentManager = _serviceProvider.GetService<ContentManager>();
            contentManager.MainWindow = mainWindow;
            try
            {
                Marketplace.DataAccess.Dapper.Infrastructure.DatabaseInitializer.EnsureCreated();
                Marketplace.DataAccess.Dapper.Infrastructure.DemoData.EnsureCreated();
            }
            catch (Exception error)
            {
                MessageBox.Show($"Не удалось подготовить базу данных:\n{error.Message}", "Ошибка");
            }

            mainWindow.Show();
        }
    }

}
