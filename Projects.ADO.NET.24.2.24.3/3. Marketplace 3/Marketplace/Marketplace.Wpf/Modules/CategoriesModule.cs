using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Wpf.Modules
{
    public static class CategoriesModule
    {
        public static IServiceCollection AddCategoriesModule(this IServiceCollection services)
        {
            services.AddSingleton<ICategoryRepository, CategoryRepositoryDapper>();
            services.AddSingleton<ICategoryService, CategoryService>();
            services.AddSingleton<CategoryListViewModel>();
            return services;
        }
    }
}
