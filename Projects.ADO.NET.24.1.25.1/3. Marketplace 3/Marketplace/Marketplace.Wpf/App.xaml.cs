using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAccess.Repositories;
using Marketplace.Wpf.ViewModels;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.DataAccess.EF.Repositories;

namespace Marketplace.Wpf
{
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider;

        public App()
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            _serviceProvider = serviceCollection.BuildServiceProvider();
            
            this.DispatcherUnhandledException += (s, args) =>
            {
                MessageBox.Show(args.Exception.ToString(), "Ошибка приложения", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IClientRepository, ClientRepository>();
            services.AddSingleton<IProductRepository, ProductRepository>();
            services.AddSingleton<IOrderRepository, OrderRepository>();

            services.AddSingleton<IClientService, ClientService>();
            services.AddSingleton<IProductService, ProductService>();
            services.AddSingleton<IOrderService, OrderService>();

            services.AddSingleton<MainWindow>();
            services.AddSingleton<StartPage>();
            services.AddSingleton<UserLoginPage>();
            services.AddSingleton<ClientRegistrationPage>();
            services.AddSingleton<CartPage>();
            services.AddSingleton<OrdersPage>();

            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<StartPageViewModel>();
            services.AddSingleton<UserLoginPageViewModel>();
            services.AddSingleton<ClientRegistrationPageViewModel>();
            services.AddSingleton<CartPageViewModel>();
            services.AddSingleton<OrdersPageViewModel>();

            services.AddSingleton<ContentManager>();
            services.AddSingleton<ApplicationData>();
            
            services.AddSingleton<ProfilePage>();
            services.AddSingleton<ProfilePageViewModel>();
            
            services.AddSingleton<AdminPage>();
            services.AddSingleton<AdminPageViewModel>();
            
            services.AddSingleton<IClientRepository, ClientRepositoryEF>();
            services.AddSingleton<IProductRepository, ProductRepositoryEF>();
            services.AddSingleton<IOrderRepository, OrderRepositoryEF>();
            
            services.AddSingleton<AdminLoginPage>();
            services.AddSingleton<AdminLoginPageViewModel>();
            
            services.AddSingleton<IClientRepository, ClientRepositoryDapper>();
            services.AddSingleton<IProductRepository, ProductRepositoryDapper>();
            services.AddSingleton<IOrderRepository, OrderRepositoryDapper>();

        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var mainWindow = _serviceProvider.GetService<MainWindow>();
            var contentManager = _serviceProvider.GetService<ContentManager>();
            contentManager.MainWindow = mainWindow;

            mainWindow.Show();
        }
    }
}
