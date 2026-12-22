using LightsOutGame.Business.Services;
using LightsOutGame.Common.Contracts;
using LightsOutGame.DataAccess.EF.DataContext;
using LightsOutGame.DataAccess.EF.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("LightsOut")
    ?? throw new InvalidOperationException("В appsettings.json нет строки подключения ConnectionStrings:LightsOut.");

// слой данных — EF Core + PostgreSQL; на каждую операцию репозитория создаётся свой контекст
builder.Services.AddSingleton<Func<LightsOutDataContext>>(() => DesignTimeDataContextFactory.Create(connectionString));
builder.Services.AddSingleton<IPlayerRepository, PlayerRepositoryEF>();
builder.Services.AddSingleton<IGameRepository, GameRepositoryEF>();

builder.Services.AddSingleton<GameService>();
builder.Services.AddSingleton<PlayerService>();
builder.Services.AddSingleton<GameStorageService>();
builder.Services.AddSingleton<ILightsOutService, LightsOutService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Lights Out API",
        Version = "v1",
        Description = "Сервер игры Lights Out: игроки, партии и рекорды хранятся в PostgreSQL.",
    });

    foreach (var xml in Directory.GetFiles(AppContext.BaseDirectory, "LightsOutGame.*.xml"))
    {
        options.IncludeXmlComments(xml);
    }
});

var app = builder.Build();

// база и таблицы создаются (и обновляются миграциями) при запуске сервера
using (var context = DesignTimeDataContextFactory.Create(connectionString))
{
    context.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Lights Out API v1");
    options.DocumentTitle = "Lights Out API";
});

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapControllers();

app.Run();

/// <summary>Нужен тестам (WebApplicationFactory).</summary>
public partial class Program;
