using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Wpf.Modules
{
    public static class MediaModule
    {
        public static IServiceCollection AddMediaModule(this IServiceCollection services)
        {
            services.AddSingleton<IProductMediaRepository, ProductMediaRepositoryDapper>();
            services.AddSingleton<IProductMediaService, ProductMediaService>();
            services.AddTransient<ProductImagesEditorViewModel>();
            services.AddTransient<ProductCharacteristicsEditorViewModel>();
            return services;
        }
    }
}
