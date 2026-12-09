using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LightsOutGame.DataAccess.EF.DataContext;

/// <summary>Нужна командам dotnet ef (миграции) — они создают контекст без запуска приложения.</summary>
public class DesignTimeDataContextFactory : IDesignTimeDbContextFactory<LightsOutDataContext>
{
    public const string DefaultConnectionString =
        "Host=localhost;Port=5432;Database=lightsout9_ef;Username=postgres;Password=Qwerty123";

    public LightsOutDataContext CreateDbContext(string[] args) => Create(DefaultConnectionString);

    public static LightsOutDataContext Create(string connectionString) =>
        new(new DbContextOptionsBuilder<LightsOutDataContext>().UseNpgsql(connectionString).Options);
}
