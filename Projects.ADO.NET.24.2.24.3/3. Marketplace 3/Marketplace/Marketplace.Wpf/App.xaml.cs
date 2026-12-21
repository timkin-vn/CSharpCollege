using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAccess.Dapper.Repositories;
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
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                Marketplace.DataAccess.Dapper.Database.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подготовить базу. Проверьте appsettingsdapper.json рядом с программой и доступ к PostgreSQL.\n" +
                    ex.GetBaseException().Message, "Интернет-магазин", MessageBoxButton.OK, MessageBoxImage.Warning);
                Shutdown(1);
                return;
            }

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            var contentManager = _serviceProvider.GetRequiredService<ContentManager>();
            contentManager.MainWindow = mainWindow;

            mainWindow.Show();
        }
    }

}
