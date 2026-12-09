using LightsOutGame.Business.Models;
using LightsOutGame.Business.Services;
using LightsOutGame.Wpf.Infrastructure;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace LightsOutGame.Wpf.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly GameService _gameService = new();

    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };

    private GameModel _game = null!;

    private Difficulty _selectedDifficulty = Difficulty.Normal;

    private string _statusText = string.Empty;

    public MainWindowViewModel()
    {
        NewGameCommand = new RelayCommand(StartNewGame);
        UndoCommand = new RelayCommand(Undo, () => !_game.IsWon && _game.MoveCount > 0);
        HintCommand = new RelayCommand(ShowHint, () => !_game.IsWon);

        _timer.Tick += (_, _) => OnPropertyChanged(nameof(ElapsedText));
        StartNewGame();
    }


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
        set
        {
            if (SetField(ref _selectedDifficulty, value))
            {
                StartNewGame();
            }
        }
    }

    public ObservableCollection<CellViewModel> Cells { get; } = [];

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

    private void StartNewGame()
    {
        _game = _gameService.NewGame(SelectedSize, SelectedDifficulty);

        Cells.Clear();
        for (var row = 0; row < _game.Size; row++)
        {
            for (var column = 0; column < _game.Size; column++)
            {
                Cells.Add(new CellViewModel(new CellPosition(row, column), Press));
            }
        }

        StatusText = $"Можно победить за {RussianPlural.Moves(_gameService.GetMovesLeft(_game))}";
        _timer.Start();
        Refresh();
        OnPropertyChanged(nameof(Size));
    }

    private void Press(CellPosition cell)
    {
        if (_game.IsWon)
        {
            return;
        }

        var won = _gameService.Press(_game, cell);
        Refresh();

        if (won)
        {
            _timer.Stop();
            StatusText = "Все лампочки погашены!";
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
        _gameService.Undo(_game);
        StatusText = string.Empty;
        Refresh();
    }

    private void ShowHint()
    {
        var hint = _gameService.GetHint(_game);
        foreach (var cell in Cells)
        {
            cell.IsHint = cell.Position == hint;
        }

        StatusText = $"Осталось минимум {RussianPlural.Moves(_gameService.GetMovesLeft(_game))}";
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
}

public record DifficultyItem(Difficulty Value, string Title);
