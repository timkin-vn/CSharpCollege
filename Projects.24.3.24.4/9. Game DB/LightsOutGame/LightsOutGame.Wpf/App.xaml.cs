using LightsOutGame.Business.Services;
using LightsOutGame.Common.Definitions;
using LightsOutGame.Wpf.Infrastructure;
using LightsOutGame.Wpf.ViewModels;
using LightsOutGame.Wpf.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace LightsOutGame.Wpf;

public partial class App : Application
{
    private ServiceProvider? _services;

    public static DataAccessKind DataAccessKind { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            _services = AppServices.Build(out var kind, out var connectionString);
            DataAccessKind = kind;
            AppServices.PrepareDatabase(kind, connectionString);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось подключиться к базе данных PostgreSQL.\n\n" +
                "Проверьте, что сервер запущен, и строку подключения в appsettings.json.\n\n" + ex.Message,
                "Lights Out",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        ShowLogin();
    }

    /// <summary>Окно входа; после входа открывается игра, после «Сменить игрока» — снова вход.</summary>
    public void ShowLogin()
    {
        var players = _services!.GetRequiredService<PlayerService>();
        var login = new LoginWindow { DataContext = new LoginWindowViewModel(players) };

        if (login.ShowDialog() != true || login.ViewModel.Player == null)
        {
            Shutdown();
            return;
        }

        var main = new MainWindow
        {
            DataContext = new MainWindowViewModel(login.ViewModel.Player, _services!.GetRequiredService<GameStorageService>()),
        };
        main.Closed += (_, _) =>
        {
            if (main.SwitchPlayerRequested)
            {
                ShowLogin();
            }
            else
            {
                Shutdown();
            }
        };
        MainWindow = main;
        main.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }
}
