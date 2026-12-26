using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.DataAccess.Dapper.Repositories;
using Marketplace.Wpf.ViewModels;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Wpf.Modules
{
    /// <summary>Регистрация общих сервисов админ-панели (человек 1).</summary>
    public static class AdminBaseModule
    {
        public static IServiceCollection AddAdminBase(this IServiceCollection services)
        {
            services.AddSingleton<IAdminRepository, AdminRepositoryDapper>();
            services.AddSingleton<IAdminSession, AdminSession>();
            services.AddSingleton<IDashboardRepository, DashboardRepositoryDapper>();
            services.AddSingleton<IDashboardService, DashboardService>();
            services.AddSingleton<IFileStorageService, FileStorageService>();

            services.AddSingleton<NotificationService>();
            services.AddSingleton<INotificationService>(sp => sp.GetRequiredService<NotificationService>());
            services.AddSingleton<IDialogService, DialogService>();

            services.AddSingleton<DashboardViewModel>();
            services.AddSingleton<AdminShellViewModel>();
            services.AddTransient<AdminWindow>();

            services.AddSingleton<AdminLoginPageViewModel>();
            services.AddSingleton<AdminLoginPage>();

            return services;
        }
    }
}
