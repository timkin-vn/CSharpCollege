using System;
using System.IO;
using System.Text.Json;

namespace TicTacToe.Wpf.Infrastructure
{
    /// <summary>
    /// Настройки из appsettings.json рядом с exe.
    /// </summary>
    public class AppSettings
    {
        public string ServerUrl { get; set; } = "http://localhost:5168/";

        public static AppSettings Load()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Не найден файл настроек " + path);
            }

            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path));
        }
    }
}
