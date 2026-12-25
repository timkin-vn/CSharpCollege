using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAcces.EF.Repositories;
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
            services.AddSingleton<IAccountRepository, AccountRepositoryEF>();
            services.AddSingleton<IAccountService, AccountService>();
            services.AddSingleton<ICartRepository, CartRepositoryEF>();
            services.AddSingleton<IShopService, ShopService>();

            services.AddSingleton<ClientShellViewModel>();
            services.AddSingleton<ClientShellPage>();

            return services;
        }
    }
}
