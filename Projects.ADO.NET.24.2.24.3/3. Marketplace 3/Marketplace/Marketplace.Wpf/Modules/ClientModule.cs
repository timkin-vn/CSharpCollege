using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.Wpf.ViewModels;
using Marketplace.Wpf.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Wpf.Modules
{
    public static class ClientModule
    {
        public static IServiceCollection AddClientShop(this IServiceCollection services)
        {
            services.AddSingleton<IClientSession, ClientSession>();
            services.AddSingleton<IAccountRepository, AccountRepositoryDapper>();
            services.AddSingleton<IAccountService, AccountService>();
            services.AddSingleton<ICartRepository, CartRepositoryDapper>();
            services.AddSingleton<IShopService, ShopService>();

            services.AddSingleton<ClientShellViewModel>();
            services.AddSingleton<ClientShellPage>();

            services.AddSingleton<IOrderWorkflowRepository, OrderWorkflowRepositoryDapper>();
            services.AddSingleton<IOrderWorkflowService, OrderWorkflowService>();
            services.AddSingleton<AdminOrdersViewModel>();

            return services;
        }
    }
}
