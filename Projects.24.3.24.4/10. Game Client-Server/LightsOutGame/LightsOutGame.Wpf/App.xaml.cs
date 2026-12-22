using LightsOutGame.BusinessProxy;
using LightsOutGame.Common.Contracts;
using LightsOutGame.Wpf.ViewModels;
using LightsOutGame.Wpf.Views;
using Microsoft.Extensions.Configuration;
using System.Windows;

namespace LightsOutGame.Wpf;

public partial class App : Application
{
    private ILightsOutService _service = null!;

    public static string ServerUrl { get; private set; } = string.Empty;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .Build();
        ServerUrl = configuration["ServerUrl"] ?? "http://localhost:5110";
        _service = new LightsOutServiceProxy(ServerUrl);

        try
        {
            await _service.GetPlayersAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Сервер {ServerUrl} не отвечает.\n\n" +
                "Сначала запустите LightsOutGame.WebApi (решение LightsOutGame.Server.slnx), затем клиент.\n\n" + ex.Message,
                "Lights Out",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        await ShowLogin();
    }

    /// <summary>Окно входа; после входа открывается игра, после «Сменить игрока» — снова вход.</summary>
    public async Task ShowLogin()
    {
        var loginViewModel = new LoginWindowViewModel(_service);
        await loginViewModel.ReloadAsync();
        var login = new LoginWindow { DataContext = loginViewModel };

        if (login.ShowDialog() != true || loginViewModel.Player == null)
        {
            Shutdown();
            return;
        }

        var viewModel = new MainWindowViewModel(loginViewModel.Player, _service);
        var main = new MainWindow { DataContext = viewModel };
        main.Closed += async (_, _) =>
        {
            if (main.SwitchPlayerRequested)
            {
                await ShowLogin();
            }
            else
            {
                Shutdown();
            }
        };
        MainWindow = main;
        main.Show();
        await viewModel.InitializeAsync();
    }
}
