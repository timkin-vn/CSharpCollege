using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;
using LightsOutGame.Wpf.Infrastructure;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace LightsOutGame.Wpf.ViewModels;

public class LoginWindowViewModel : ViewModelBase
{
    private readonly ILightsOutService _service;

    private string _name = string.Empty;

    private PlayerDto? _selectedPlayer;

    private string _error = string.Empty;

    public LoginWindowViewModel(ILightsOutService service)
    {
        _service = service;
        DeleteCommand = new RelayCommand(async () => await DeleteSelectedAsync(), () => SelectedPlayer != null);
    }

    /// <summary>Вызывается, когда вход выполнен и окно можно закрыть.</summary>
    public event Action? LoggedIn;

    public ObservableCollection<PlayerDto> Players { get; } = [];

    public string Name
    {
        get => _name;
        set
        {
            if (SetField(ref _name, value))
            {
                Error = string.Empty;
            }
        }
    }

    public PlayerDto? SelectedPlayer
    {
        get => _selectedPlayer;
        set
        {
            if (SetField(ref _selectedPlayer, value) && value != null)
            {
                Name = value.Name;
            }
        }
    }

    public string Error
    {
        get => _error;
        private set => SetField(ref _error, value);
    }

    public PlayerDto? Player { get; private set; }

    public ICommand DeleteCommand { get; }

    public async void Login()
    {
        try
        {
            Player = await _service.LoginAsync(Name);
            LoggedIn?.Invoke();
        }
        catch (ArgumentException ex)
        {
            Error = ex.Message;
        }
        catch (Exception ex)
        {
            Error = "Сервер недоступен: " + ex.Message;
        }
    }

    public async Task ReloadAsync()
    {
        Players.Clear();
        foreach (var player in await _service.GetPlayersAsync())
        {
            Players.Add(player);
        }
    }

    private async Task DeleteSelectedAsync()
    {
        if (SelectedPlayer == null)
        {
            return;
        }

        try
        {
            await _service.DeletePlayerAsync(SelectedPlayer.Id);
            Name = string.Empty;
            await ReloadAsync();
        }
        catch (Exception ex)
        {
            Error = "Сервер недоступен: " + ex.Message;
        }
    }
}
