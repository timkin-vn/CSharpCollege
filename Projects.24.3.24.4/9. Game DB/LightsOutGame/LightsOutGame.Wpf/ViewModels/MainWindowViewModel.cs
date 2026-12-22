using LightsOutGame.Business.Models;
using LightsOutGame.Business.Services;
using LightsOutGame.Common.Dtos;
using LightsOutGame.Wpf.Infrastructure;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace LightsOutGame.Wpf.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly GameStorageService _storage;

    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };

    private GameModel _game = null!;

    

    private Difficulty _selectedDifficulty = Difficulty.Normal;

    private string _statusText = string.Empty;

    private SavedGameViewModel? _selectedSavedGame;

    public MainWindowViewModel(PlayerDto player, GameStorageService storage)
    {
        Player = player;
        _storage = storage;

        NewGameCommand = new RelayCommand(StartNewGame);
        UndoCommand = new RelayCommand(() => Run(Undo), () => !_game.IsWon && _game.MoveCount > 0);
        HintCommand = new RelayCommand(ShowHint, () => !_game.IsWon);
        ContinueCommand = new RelayCommand(() => Run(ContinueSelected), () => SelectedSavedGame != null);
        DeleteSavedCommand = new RelayCommand(() => Run(DeleteSelected), () => SelectedSavedGame != null);

        _timer.Tick += (_, _) => OnPropertyChanged(nameof(ElapsedText));

        // знакомый игрок продолжает последнюю незаконченную партию
        var last = _storage.GetUnfinished(player.Id).FirstOrDefault();
        var game = last == null ? null : _storage.Load(last.Id);
        if (game != null)
        {
            _selectedDifficulty = game.Difficulty;
            ShowGame(game, "Продолжаем последнюю партию");
        }
        else
        {
            StartNewGame();
        }
    }

    public PlayerDto Player { get; }

    public string Title => $"Lights Out — {Player.Name} (база: {(App.DataAccessKind == Common.Definitions.DataAccessKind.EF ? "Entity Framework" : "ADO.NET")})";


    public IReadOnlyList<DifficultyItem> Difficulties { get; } =
    [
        new(Difficulty.Easy, "Лёгкая"),
        new(Difficulty.Normal, "Средняя"),
        new(Difficulty.Hard, "Сложная"),
    ];

    /// <summary>Поле всегда 5×5.</summary>
    public int SelectedSize => 5;

    public Difficulty SelectedDifficulty
    {
        get => _selectedDifficulty;
        set => SetField(ref _selectedDifficulty, value);
    }

    public ObservableCollection<CellViewModel> Cells { get; } = [];

    public ObservableCollection<SavedGameViewModel> SavedGames { get; } = [];

    public ObservableCollection<RecordViewModel> Records { get; } = [];

    public SavedGameViewModel? SelectedSavedGame
    {
        get => _selectedSavedGame;
        set => SetField(ref _selectedSavedGame, value);
    }

    public int Size => _game.Size;

    public int MoveCount => _game.MoveCount;

    public int LitCount => _game.LitCount;

    public string ElapsedText
    {
        get
        {
            var elapsed = (_game.FinishedAt ?? DateTime.Now) - _game.StartedAt;
            return elapsed.ToString(elapsed.TotalHours >= 1 ? @"h\:mm\:ss" : @"mm\:ss");
        }
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetField(ref _statusText, value);
    }

    public ICommand NewGameCommand { get; }

    public ICommand UndoCommand { get; }

    public ICommand HintCommand { get; }

    public ICommand ContinueCommand { get; }

    public ICommand DeleteSavedCommand { get; }

    public static string DifficultyTitle(int difficulty) => (Difficulty)difficulty switch
    {
        Difficulty.Easy => "лёгкая",
        Difficulty.Normal => "средняя",
        _ => "сложная",
    };

    /// <summary>Сохраняет время партии, когда окно закрывается.</summary>
    public void SaveOnExit() => Run(() =>
    {
        if (!_game.IsWon)
        {
            _storage.Save(_game);
        }
    });

    private void StartNewGame() => Run(() =>
    {
        var game = _storage.Start(Player.Id, SelectedSize, SelectedDifficulty);
        ShowGame(game, $"Можно победить за {RussianPlural.Moves(_storage.GetMovesLeft(game))}");
    });

    private void ShowGame(GameModel game, string status)
    {
        _game = game;

        Cells.Clear();
        for (var row = 0; row < _game.Size; row++)
        {
            for (var column = 0; column < _game.Size; column++)
            {
                Cells.Add(new CellViewModel(new CellPosition(row, column), cell => Run(() => Press(cell))));
            }
        }

        StatusText = status;
        _timer.Start();
        Refresh();
        OnPropertyChanged(nameof(Size));
        LoadSavedGames();
        LoadRecords();
    }

    private void Press(CellPosition cell)
    {
        if (_game.IsWon)
        {
            return;
        }

        var won = _storage.Press(_game, cell);
        Refresh();

        if (won)
        {
            _timer.Stop();
            StatusText = "Все лампочки погашены! Результат сохранён в базе.";
            LoadSavedGames();
            LoadRecords();
            MessageBox.Show(
                $"Победа! Ходов: {_game.MoveCount}, время: {ElapsedText}.",
                "Lights Out",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        else
        {
            StatusText = string.Empty;
        }
    }

    private void Undo()
    {
        _storage.Undo(_game);
        StatusText = string.Empty;
        Refresh();
    }

    private void ShowHint()
    {
        var hint = _storage.GetHint(_game);
        foreach (var cell in Cells)
        {
            cell.IsHint = cell.Position == hint;
        }

        StatusText = $"Осталось минимум {RussianPlural.Moves(_storage.GetMovesLeft(_game))}";
    }

    private void ContinueSelected()
    {
        if (SelectedSavedGame == null)
        {
            return;
        }

        if (!_game.IsWon)
        {
            _storage.Save(_game);
        }

        var game = _storage.Load(SelectedSavedGame.Id);
        if (game != null)
        {
            SelectedDifficulty = game.Difficulty;
            ShowGame(game, "Партия загружена из базы");
        }
    }

    private void DeleteSelected()
    {
        if (SelectedSavedGame == null)
        {
            return;
        }

        var deletingCurrent = SelectedSavedGame.Id == _game.Id;
        _storage.Delete(SelectedSavedGame.Id);

        if (deletingCurrent)
        {
            StartNewGame();
        }
        else
        {
            LoadSavedGames();
        }
    }

    private void LoadSavedGames()
    {
        SavedGames.Clear();
        foreach (var dto in _storage.GetUnfinished(Player.Id))
        {
            SavedGames.Add(new SavedGameViewModel(dto));
        }
    }

    private void LoadRecords()
    {
        Records.Clear();
        var place = 1;
        foreach (var dto in _storage.GetRecords(SelectedSize, 20))
        {
            Records.Add(new RecordViewModel(place++, dto));
        }
    }

    private void Refresh()
    {
        foreach (var cell in Cells)
        {
            cell.IsOn = _game[cell.Position.Row, cell.Position.Column];
            cell.IsHint = false;
        }

        OnPropertyChanged(nameof(MoveCount));
        OnPropertyChanged(nameof(LitCount));
        OnPropertyChanged(nameof(ElapsedText));
        CommandManager.InvalidateRequerySuggested();
    }

    /// <summary>Выполняет действие и показывает ошибку базы данных, не роняя приложение.</summary>
    private static void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            MessageBox.Show("Ошибка при работе с базой данных:\n\n" + ex.Message, "Lights Out",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

public record DifficultyItem(Difficulty Value, string Title);
