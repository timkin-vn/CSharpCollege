using LightsOutGame.Business.Services;
using LightsOutGame.Common.Dtos;
using LightsOutGame.Wpf.Infrastructure;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace LightsOutGame.Wpf.ViewModels;

public class LoginWindowViewModel : ViewModelBase
{
    private readonly PlayerService _players;

    private string _name = string.Empty;

    private PlayerDto? _selectedPlayer;

    private string _error = string.Empty;

    public LoginWindowViewModel(PlayerService players)
    {
        _players = players;
        DeleteCommand = new RelayCommand(DeleteSelected, () => SelectedPlayer != null);
        Reload();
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

    public void Login()
    {
        try
        {
            Player = _players.Login(Name);
            LoggedIn?.Invoke();
        }
        catch (ArgumentException ex)
        {
            Error = ex.Message.Split(" (")[0];
        }
    }

    private void DeleteSelected()
    {
        if (SelectedPlayer == null)
        {
            return;
        }

        _players.Delete(SelectedPlayer.Id);
        Name = string.Empty;
        Reload();
    }

    private void Reload()
    {
        Players.Clear();
        foreach (var player in _players.GetAll())
        {
            Players.Add(player);
        }
    }
}
