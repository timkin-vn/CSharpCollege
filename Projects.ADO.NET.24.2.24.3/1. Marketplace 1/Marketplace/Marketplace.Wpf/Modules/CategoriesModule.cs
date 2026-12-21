using Marketplace.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Wpf.Modules
{
    // Файл заменяет человек 2: здесь регистрируются ICategoryRepository, ICategoryService и т.д.
    public static class CategoriesModule
    {
        public static IServiceCollection AddCategoriesModule(this IServiceCollection services)
        {
            services.AddSingleton<CategoryListViewModel>();
            return services;
        }
    }
}
