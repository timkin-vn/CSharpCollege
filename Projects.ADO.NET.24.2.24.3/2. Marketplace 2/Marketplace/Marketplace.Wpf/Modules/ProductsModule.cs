using Marketplace.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Wpf.Modules
{
    public static class ProductsModule
    {
        public static IServiceCollection AddProductsModule(this IServiceCollection services)
        {
            services.AddSingleton<ProductListViewModel>();
            services.AddTransient<ProductFormViewModel>();
            return services;
        }
    }
}
