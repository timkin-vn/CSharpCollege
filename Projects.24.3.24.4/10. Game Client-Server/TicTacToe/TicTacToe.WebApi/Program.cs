using Microsoft.OpenApi;
using System.Net;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.DataAccess;
using TicTacToe.DataAccess.Repositories;
using TicTacToe.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("TicTacToe");

// База и таблицы создаются при первом запуске сервера
DatabaseInitializer.EnsureCreated(connectionString);

builder.Services.AddSingleton<IUserService>(_ => new UserService(new UserRepository(connectionString)));
builder.Services.AddSingleton<IGameSessionService>(_ => new GameSessionService(new GameRepository(connectionString)));
builder.Services.AddControllers();

// Swagger: описание API и страница для ручной проверки методов (/swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Крестики-нолики API",
        Version = "v1",
        Description = "Сервер игры: вход игрока, партии и статистика. Данные хранятся в PostgreSQL.",
    });

    var xmlFile = Path.Combine(AppContext.BaseDirectory, "TicTacToe.WebApi.xml");
    if (File.Exists(xmlFile))
    {
        options.IncludeXmlComments(xmlFile);
    }
});

var app = builder.Build();

// Включён всегда, а не только в Development, чтобы работал и у собранного exe из out
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Крестики-нолики API v1");
    options.DocumentTitle = "Крестики-нолики API";
});

// Ошибки ввода (пустое имя, неверная партия) отдаём клиенту как 400 с текстом
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ArgumentException ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync(ex.Message);
    }
});

app.MapControllers();

// Главная страница: таблица игроков из базы
app.MapGet("/", (IGameSessionService games) =>
{
    var rows = string.Concat(games.GetAllStats().Select(s =>
        $"<tr><td>{WebUtility.HtmlEncode(s.UserName)}</td><td>{s.XWins}</td><td>{s.OWins}</td><td>{s.Draws}</td><td>{s.Total}</td></tr>"));
    if (rows.Length == 0)
    {
        rows = "<tr><td colspan=\"5\">Пока никто не играл. Запустите клиент TicTacToe.Wpf.</td></tr>";
    }

    var html = $$"""
        <!DOCTYPE html>
        <html lang="ru">
        <head>
          <meta charset="utf-8" />
          <title>Сервер крестиков-ноликов</title>
          <style>
            body { font-family: "Segoe UI", Arial, sans-serif; background: #eaf2f8; color: #1b2631; margin: 32px; }
            table { border-collapse: collapse; background: #fff; min-width: 480px; }
            th, td { padding: 6px 14px; border-bottom: 1px solid #d5dbdb; text-align: left; }
            th { background: #1f618d; color: #fff; }
            code { background: #fff; padding: 1px 4px; }
          </style>
        </head>
        <body>
          <h1>Сервер крестиков-ноликов работает</h1>
          <p>Статистика игроков из базы данных:</p>
          <table>
            <tr><th>Игрок</th><th>Победы (X)</th><th>Поражения (O)</th><th>Ничьи</th><th>Всего</th></tr>
            {{rows}}
          </table>
          <p><a href="/swagger">Открыть Swagger</a>: описание API и проверка методов прямо в браузере.</p>
          <p>API: <code>POST api/users/login</code>, <code>GET api/games/current/{userId}</code>,
             <code>POST api/games/new</code>, <code>POST api/games/{id}/move</code>, <code>GET api/games/stats/{userId}</code></p>
        </body>
        </html>
        """;
    return Results.Content(html, "text/html; charset=utf-8");
}).ExcludeFromDescription();

app.Run();

// Нужен тестам (WebApplicationFactory<Program>), чтобы запустить сервер внутри теста
public partial class Program
{
}
