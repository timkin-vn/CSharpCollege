using Marketplace.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Wpf.Modules
{
    // Файл заменяет человек 4: здесь регистрируются IProductMediaRepository/Service и редакторы.
    public static class MediaModule
    {
        public static IServiceCollection AddMediaModule(this IServiceCollection services)
        {
            services.AddTransient<ProductImagesEditorViewModel>();
            services.AddTransient<ProductCharacteristicsEditorViewModel>();
            return services;
        }
    }
}
