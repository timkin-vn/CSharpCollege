using LightsOutGame.Common.BusinessDtos;
using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;
using LightsOutGame.Wpf.Infrastructure;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace LightsOutGame.Wpf.ViewModels;

/// <summary>
/// Окно игры. Состояние партии хранит сервер: каждое нажатие — запрос к Web API,
/// в ответ приходит новое поле. Клиент только показывает его.
/// </summary>
public class MainWindowViewModel : ViewModelBase
{
    public const int MinSize = 4;

    public const int MaxSize = 7;

    private readonly ILightsOutService _service;

    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };

    // время партии = ElapsedSeconds из последнего ответа сервера + сколько прошло с тех пор
    private readonly Stopwatch _sinceServerReply = new();

    private GameStateDto _game = new() { Size = 5, Lights = new string('0', 25), IsWon = true };

    

    private int _selectedDifficulty = 1;

    private string _statusText = "Подключение к серверу…";

    private SavedGameViewModel? _selectedSavedGame;

    private bool _isBusy;

    public MainWindowViewModel(PlayerDto player, ILightsOutService service)
    {
        Player = player;
        _service = service;

        NewGameCommand = new RelayCommand(() => Run(StartNewGameAsync), () => !_isBusy);
        UndoCommand = new RelayCommand(() => Run(UndoAsync), () => !_isBusy && _game.CanUndo);
        HintCommand = new RelayCommand(() => Run(ShowHintAsync), () => !_isBusy && !_game.IsWon && _game.Id > 0);
        ContinueCommand = new RelayCommand(() => Run(ContinueSelectedAsync), () => !_isBusy && SelectedSavedGame != null);
        DeleteSavedCommand = new RelayCommand(() => Run(DeleteSelectedAsync), () => !_isBusy && SelectedSavedGame != null);

        _timer.Tick += (_, _) => OnPropertyChanged(nameof(ElapsedText));
    }

    public PlayerDto Player { get; }

    public string Title => $"Lights Out — {Player.Name} (сервер {App.ServerUrl})";


    public IReadOnlyList<DifficultyItem> Difficulties { get; } =
    [
        new(0, "Лёгкая"),
        new(1, "Средняя"),
        new(2, "Сложная"),
    ];

    /// <summary>Поле всегда 5×5.</summary>
    public int SelectedSize => 5;

    public int SelectedDifficulty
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
            var elapsed = TimeSpan.FromSeconds(_game.ElapsedSeconds) + (_game.IsWon ? TimeSpan.Zero : _sinceServerReply.Elapsed);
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

    public static string DifficultyTitle(int difficulty) => difficulty switch
    {
        0 => "лёгкая",
        1 => "средняя",
        _ => "сложная",
    };

    /// <summary>Знакомый игрок продолжает последнюю незаконченную партию, новый — начинает новую.</summary>
    public Task InitializeAsync() => RunAsync(async () =>
    {
        var last = (await _service.GetGamesAsync(Player.Id, onlyUnfinished: true)).FirstOrDefault();
        if (last != null)
        {
            SelectedDifficulty = last.Difficulty;
            ShowGame(last, "Продолжаем последнюю партию");
            await LoadListsAsync();
        }
        else
        {
            await StartNewGameAsync();
        }
    });

    private async Task StartNewGameAsync()
    {
        var game = await _service.NewGameAsync(new NewGameRequest
        {
            PlayerId = Player.Id,
            Size = SelectedSize,
            Difficulty = SelectedDifficulty,
        });
        ShowGame(game, $"Можно победить за {RussianPlural.Moves(game.MovesLeft)}");
        await LoadListsAsync();
    }

    private void ShowGame(GameStateDto game, string status)
    {
        var sizeChanged = game.Size != _game.Size || Cells.Count == 0;
        _game = game;

        if (sizeChanged)
        {
            Cells.Clear();
            for (var row = 0; row < game.Size; row++)
            {
                for (var column = 0; column < game.Size; column++)
                {
                    Cells.Add(new CellViewModel(row, column, (r, c) => RunAsync(() => PressAsync(r, c))));
                }
            }

            OnPropertyChanged(nameof(Size));
        }

        foreach (var cell in Cells)
        {
            cell.IsOn = game.IsOn(cell.Row, cell.Column);
            cell.IsHint = false;
        }

        _sinceServerReply.Restart();
        if (game.IsWon)
        {
            _timer.Stop();
        }
        else
        {
            _timer.Start();
        }

        StatusText = status;
        OnPropertyChanged(nameof(MoveCount));
        OnPropertyChanged(nameof(LitCount));
        OnPropertyChanged(nameof(ElapsedText));
        CommandManager.InvalidateRequerySuggested();
    }

    private async Task PressAsync(int row, int column)
    {
        if (_game.IsWon || _game.Id == 0)
        {
            return;
        }

        var game = await _service.PressAsync(_game.Id, new PressRequest { Row = row, Column = column });
        if (game == null)
        {
            await GameDisappearedAsync();
            return;
        }

        ShowGame(game, game.IsWon ? "Все лампочки погашены! Результат сохранён на сервере." : string.Empty);

        if (game.IsWon)
        {
            await LoadListsAsync();
            MessageBox.Show(
                $"Победа! Ходов: {game.MoveCount}, время: {ElapsedText}.",
                "Lights Out",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    private async Task UndoAsync()
    {
        var game = await _service.UndoAsync(_game.Id);
        if (game == null)
        {
            await GameDisappearedAsync();
            return;
        }

        ShowGame(game, string.Empty);
    }

    private async Task ShowHintAsync()
    {
        var hint = await _service.GetHintAsync(_game.Id);
        if (hint == null)
        {
            return;
        }

        foreach (var cell in Cells)
        {
            cell.IsHint = cell.Row == hint.Row && cell.Column == hint.Column;
        }

        StatusText = $"Осталось минимум {RussianPlural.Moves(hint.MovesLeft)}";
    }

    private async Task ContinueSelectedAsync()
    {
        if (SelectedSavedGame == null)
        {
            return;
        }

        var game = await _service.GetGameAsync(SelectedSavedGame.Id);
        if (game == null)
        {
            await LoadListsAsync();
            return;
        }

        SelectedDifficulty = game.Difficulty;
        ShowGame(game, "Партия загружена с сервера");
    }

    private async Task DeleteSelectedAsync()
    {
        if (SelectedSavedGame == null)
        {
            return;
        }

        var deletingCurrent = SelectedSavedGame.Id == _game.Id;
        await _service.DeleteGameAsync(SelectedSavedGame.Id);

        if (deletingCurrent)
        {
            await StartNewGameAsync();
        }
        else
        {
            await LoadListsAsync();
        }
    }

    private async Task GameDisappearedAsync()
    {
        MessageBox.Show("Эта партия удалена на сервере. Начинаем новую.", "Lights Out");
        await StartNewGameAsync();
    }

    private async Task LoadListsAsync()
    {
        SavedGames.Clear();
        foreach (var dto in await _service.GetGamesAsync(Player.Id, onlyUnfinished: true))
        {
            SavedGames.Add(new SavedGameViewModel(dto));
        }

        await LoadRecordsAsync();
    }

    private async Task LoadRecordsAsync()
    {
        var records = await _service.GetRecordsAsync(SelectedSize, 20);
        Records.Clear();
        var place = 1;
        foreach (var dto in records)
        {
            Records.Add(new RecordViewModel(place++, dto));
        }
    }

    private async void Run(Func<Task> action) => await RunAsync(action);

    /// <summary>
    /// Выполняет запрос к серверу. Пока ждём ответ, кнопки неактивны (нельзя нажать дважды);
    /// ошибка показывается сообщением, приложение не падает.
    /// </summary>
    private async Task RunAsync(Func<Task> action)
    {
        if (_isBusy)
        {
            return;
        }

        _isBusy = true;
        CommandManager.InvalidateRequerySuggested();
        try
        {
            await action();
        }
        catch (ArgumentException ex)
        {
            StatusText = ex.Message;
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException)
        {
            MessageBox.Show($"Нет связи с сервером {App.ServerUrl}:\n\n{ex.Message}", "Lights Out",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _isBusy = false;
            CommandManager.InvalidateRequerySuggested();
        }
    }
}

public record DifficultyItem(int Value, string Title);
