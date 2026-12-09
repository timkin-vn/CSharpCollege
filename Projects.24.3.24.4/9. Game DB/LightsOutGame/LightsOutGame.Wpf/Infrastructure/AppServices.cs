using LightsOutGame.Business.Services;
using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Definitions;
using LightsOutGame.DataAccess;
using LightsOutGame.DataAccess.EF.DataContext;
using LightsOutGame.DataAccess.EF.Repositories;
using LightsOutGame.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LightsOutGame.Wpf.Infrastructure;

/// <summary>Собирает зависимости приложения: настройки, выбранный слой доступа к данным и сервисы.</summary>
public static class AppServices
{
    public static ServiceProvider Build(out DataAccessKind kind, out string connectionString)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        kind = configuration.GetValue("DataAccess", DataAccessKind.EF);
        connectionString = configuration.GetConnectionString(kind.ToString())
            ?? throw new InvalidOperationException($"В appsettings.json нет строки подключения ConnectionStrings:{kind}.");

        var services = new ServiceCollection();
        var cs = connectionString;

        if (kind == DataAccessKind.AdoNet)
        {
            services.AddSingleton<IPlayerRepository>(_ => new PlayerRepository(cs));
            services.AddSingleton<IGameRepository>(_ => new GameRepository(cs));
        }
        else
        {
            Func<LightsOutDataContext> createContext = () => DesignTimeDataContextFactory.Create(cs);
            services.AddSingleton(createContext);
            services.AddSingleton<IPlayerRepository, PlayerRepositoryEF>();
            services.AddSingleton<IGameRepository, GameRepositoryEF>();
        }

        services.AddSingleton<GameService>();
        services.AddSingleton<PlayerService>();
        services.AddSingleton<GameStorageService>();

        return services.BuildServiceProvider();
    }

    /// <summary>Создаёт базу и таблицы (для EF — применяет миграции).</summary>
    public static void PrepareDatabase(DataAccessKind kind, string connectionString)
    {
        if (kind == DataAccessKind.AdoNet)
        {
            DatabaseInitializer.EnsureCreated(connectionString);
        }
        else
        {
            using var context = DesignTimeDataContextFactory.Create(connectionString);
            context.Database.Migrate();
        }
    }
}
