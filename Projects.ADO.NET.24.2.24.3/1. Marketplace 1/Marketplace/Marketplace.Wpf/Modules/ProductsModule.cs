using Marketplace.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Wpf.Modules
{
    // Файл заменяет человек 3: здесь регистрируются ProductListViewModel и ProductFormViewModel.
    public static class ProductsModule
    {
        public static IServiceCollection AddProductsModule(this IServiceCollection services)
        {
            services.AddSingleton<ProductListViewModel>();
            return services;
        }
    }
}
