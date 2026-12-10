using FifteenGame.Common.BusinessDtos;
using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Infrastucture;
using System.Text.Json;
using Ninject;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Threading;

namespace FifteenGame.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly IGameService _service = NinjectKernel.Instance.Get<IGameService>();

        private GameModel _model = new GameModel();

        private UserModel _user;

        private readonly DispatcherTimer _timer;

        private readonly DispatcherTimer _autoSolveTimer;

        private readonly Stack<MoveDirection> _undoDirections = new Stack<MoveDirection>();

        private int _elapsedSeconds;

        private int _correctCount;

        private bool _isDarkTheme;

        private bool _showHint;

        private bool _isAutoSolving;

        private string _serverStatus = "Проверка сервера...";

        private string _pingText = "—";

        private Brush _serverStatusBrush = Brushes.Orange;

        private Action _autoSolveFinishedCallback;

        private readonly HashSet<string> _visitedStates = new HashSet<string>();

        private MoveDirection _lastAutoDir = MoveDirection.None;

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public ObservableCollection<string> ServerLeaderboard { get; } = new ObservableCollection<string>();

        public ObservableCollection<string> MoveHistory { get; } = new ObservableCollection<string>();

        public string ServerUrl => ConfigurationManager.AppSettings["ServerConnection"] ?? "https://localhost:44387/";

        public string UserName => _user?.Name ?? "<нет>";

        public int MoveCount => _model?.MoveCount ?? 0;

        public string ProgressText => $"{_correctCount}/15 ({(int)(_correctCount * 100.0 / 15)}%)";

        public string ElapsedTimeText => TimeSpan.FromSeconds(_elapsedSeconds).ToString(@"mm\:ss");

        public bool CanUndo => _undoDirections.Count > 0 && !_isAutoSolving;

        public bool IsAutoSolving
        {
            get => _isAutoSolving;
            private set
            {
                _isAutoSolving = value;
                OnPropertyChanged(nameof(IsAutoSolving));
                OnPropertyChanged(nameof(AutoSolveButtonText));
                OnPropertyChanged(nameof(CanUndo));
            }
        }

        public string AutoSolveButtonText => _isAutoSolving ? "Стоп авто-ход" : "Авто-ход ИИ";

        public string ServerStatus
        {
            get => _serverStatus;
            private set { _serverStatus = value; OnPropertyChanged(nameof(ServerStatus)); }
        }

        public string PingText
        {
            get => _pingText;
            private set { _pingText = value; OnPropertyChanged(nameof(PingText)); }
        }

        public Brush ServerStatusBrush
        {
            get => _serverStatusBrush;
            private set { _serverStatusBrush = value; OnPropertyChanged(nameof(ServerStatusBrush)); }
        }

        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (_isDarkTheme != value)
                {
                    _isDarkTheme = value;
                    OnPropertyChanged(nameof(IsDarkTheme));
                    OnPropertyChanged(nameof(WindowBackground));
                    OnPropertyChanged(nameof(PanelBackground));
                    OnPropertyChanged(nameof(TextForeground));
                    OnPropertyChanged(nameof(SubTextForeground));
                    LoadViewModel(_model);
                }
            }
        }

        public Brush WindowBackground => _isDarkTheme ? CreateBrush(0x1E, 0x1E, 0x2E) : CreateBrush(0xF5, 0xF7, 0xFA);

        public Brush PanelBackground => _isDarkTheme ? CreateBrush(0x2A, 0x2B, 0x3D) : Brushes.White;

        public Brush TextForeground => _isDarkTheme ? Brushes.White : CreateBrush(0x21, 0x25, 0x29);

        public Brush SubTextForeground => _isDarkTheme ? CreateBrush(0xA6, 0xAD, 0xC8) : Brushes.Gray;

        private static Brush CreateBrush(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }

        public MainWindowViewModel()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += (s, e) =>
            {
                _elapsedSeconds++;
                OnPropertyChanged(nameof(ElapsedTimeText));
            };

            _autoSolveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(220) };
            _autoSolveTimer.Tick += (s, e) => AutoStep();

            _model = new GameModel();
            LoadViewModel(_model);
        }

        public async Task RefreshServerInfoAsync()
        {
            try
            {
                using (var client = new HttpClient { BaseAddress = new Uri(ServerUrl), Timeout = TimeSpan.FromSeconds(3) })
                {
                    var sw = Stopwatch.StartNew();
                    var response = await client.GetAsync("api/users/leaderboard");
                    sw.Stop();

                    if (response.IsSuccessStatusCode)
                    {
                        ServerStatus = "Онлайн";
                        ServerStatusBrush = Brushes.LimeGreen;
                        PingText = $"{sw.ElapsedMilliseconds} мс";

                        var json = await response.Content.ReadAsStringAsync();
                        var data = JsonSerializer.Deserialize<UsersReply>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        ServerLeaderboard.Clear();
                        if (data?.Users != null && data.Users.Count > 0)
                        {
                            int pos = 1;
                            foreach (var u in data.Users)
                            {
                                ServerLeaderboard.Add($"{pos++}. {u.Name}");
                            }
                        }
                        else
                        {
                            ServerLeaderboard.Add("Пока нет игроков на сервере");
                        }
                    }
                    else
                    {
                        ServerStatus = $"Ошибка HTTP {(int)response.StatusCode}";
                        ServerStatusBrush = Brushes.OrangeRed;
                        PingText = "—";
                    }
                }
            }
            catch
            {
                ServerStatus = "Офлайн";
                ServerStatusBrush = Brushes.Red;
                PingText = "—";
            }
        }

        private void AddHistory(string text)
        {
            MoveHistory.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {text}");
            while (MoveHistory.Count > 25)
                MoveHistory.RemoveAt(MoveHistory.Count - 1);
        }

        public void CommitUser(UserModel userModel)
        {
            StopAutoSolve();
            _user = userModel;
            OnPropertyChanged(nameof(UserName));

            _model = _service.GetByUserId(_user.Id);
            _undoDirections.Clear();
            MoveHistory.Clear();
            AddHistory($"Вход: {_user.Name} (игра #{_model.Id})");
            OnPropertyChanged(nameof(CanUndo));

            _showHint = false;
            _elapsedSeconds = 0;
            OnPropertyChanged(nameof(ElapsedTimeText));
            _timer.Stop();
            _timer.Start();
            LoadViewModel(_model);
            _ = RefreshServerInfoAsync();
        }

        public void Initialize()
        {
            StopAutoSolve();
            if (_user == null) return;
            _model = _service.GetByUserId(_user.Id);
            _undoDirections.Clear();
            MoveHistory.Clear();
            AddHistory($"Новая партия #{_model.Id}");
            OnPropertyChanged(nameof(CanUndo));

            _showHint = false;
            _elapsedSeconds = 0;
            OnPropertyChanged(nameof(ElapsedTimeText));
            _timer.Stop();
            _timer.Start();
            LoadViewModel(_model);
            _ = RefreshServerInfoAsync();
        }

        public void SyncFromServer()
        {
            if (_user == null) return;
            var sw = Stopwatch.StartNew();
            _model = _service.GetByUserId(_user.Id);
            sw.Stop();
            AddHistory($"Синхронизация ({sw.ElapsedMilliseconds} мс)");
            LoadViewModel(_model);
            _ = RefreshServerInfoAsync();
        }

        public void ResetServerGame()
        {
            StopAutoSolve();
            if (_user == null) return;
            if (_model != null && _model.Id > 0)
            {
                _service.RemoveGame(_model.Id);
            }
            Initialize();
        }

        public void ShowHint()
        {
            _showHint = true;
            LoadViewModel(_model);
        }

        public void ToggleAutoSolve(Action gameFinishedAction)
        {
            if (_isAutoSolving)
            {
                StopAutoSolve();
                return;
            }
            if (_user == null || _model == null) return;
            _autoSolveFinishedCallback = gameFinishedAction;
            _visitedStates.Clear();
            _lastAutoDir = MoveDirection.None;
            IsAutoSolving = true;
            _autoSolveTimer.Start();
        }

        public void StopAutoSolve()
        {
            _autoSolveTimer.Stop();
            IsAutoSolving = false;
        }

        private void AutoStep()
        {
            if (_user == null || _model == null)
            {
                StopAutoSolve();
                return;
            }

            var best = FindBestDirection(_model, _lastAutoDir, _visitedStates);
            if (best == MoveDirection.None)
            {
                StopAutoSolve();
                return;
            }

            _lastAutoDir = best;
            try
            {
                MakeMove(best, () =>
                {
                    StopAutoSolve();
                    _autoSolveFinishedCallback?.Invoke();
                }, isAuto: true);
                _visitedStates.Add(EncodeBoard(_model));
            }
            catch
            {
                StopAutoSolve();
            }
        }

        public void UndoLastMove()
        {
            if (!CanUndo || _user == null || _model == null) return;
            var lastDir = _undoDirections.Pop();
            var opposite = GetOppositeDirection(lastDir);
            OnPropertyChanged(nameof(CanUndo));

            var sw = Stopwatch.StartNew();
            _model = _service.MakeMove(_model.Id, opposite);
            sw.Stop();
            AddHistory($"Отмена ({opposite}) — {sw.ElapsedMilliseconds} мс");
            LoadViewModel(_model);
            _ = RefreshServerInfoAsync();
        }

        private static MoveDirection GetOppositeDirection(MoveDirection dir)
        {
            switch (dir)
            {
                case MoveDirection.Left: return MoveDirection.Right;
                case MoveDirection.Right: return MoveDirection.Left;
                case MoveDirection.Up: return MoveDirection.Down;
                case MoveDirection.Down: return MoveDirection.Up;
                default: return MoveDirection.None;
            }
        }

        public void MakeMove(MoveDirection direction, Action gameFinishedAction, bool isAuto = false)
        {
            if (_user == null || _model == null || direction == MoveDirection.None)
            {
                return;
            }

            var sw = Stopwatch.StartNew();
            _model = _service.MakeMove(_model.Id, direction);
            sw.Stop();

            _undoDirections.Push(direction);
            OnPropertyChanged(nameof(CanUndo));
            AddHistory($"{(isAuto ? "ИИ" : "Ход")} {direction} ({sw.ElapsedMilliseconds} мс)");

            _showHint = false;
            LoadViewModel(_model);
            _ = RefreshServerInfoAsync();

            if (_service.IsGameOver(_model.Id))
            {
                StopAutoSolve();
                _timer.Stop();
                _service.RemoveGame(_model.Id);
                gameFinishedAction?.Invoke();
            }
        }

        private static string EncodeBoard(GameModel m)
        {
            var vals = new int[16];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    vals[r * 4 + c] = m[r, c];
            return string.Join(",", vals);
        }

        private static MoveDirection FindBestDirection(GameModel model, MoveDirection lastDir, HashSet<string> visited)
        {
            var candidates = new List<(MoveDirection Dir, int Score, bool Seen)>();
            MoveDirection opposite = GetOppositeDirection(lastDir);

            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    if (model[row, column] == Constants.FreeCellValue) continue;

                    var direction = MoveDirection.None;
                    if (row == model.FreeCellRow)
                    {
                        if (column == model.FreeCellColumn - 1) direction = MoveDirection.Right;
                        else if (column == model.FreeCellColumn + 1) direction = MoveDirection.Left;
                    }
                    else if (column == model.FreeCellColumn)
                    {
                        if (row == model.FreeCellRow - 1) direction = MoveDirection.Down;
                        else if (row == model.FreeCellRow + 1) direction = MoveDirection.Up;
                    }

                    if (direction == MoveDirection.None) continue;

                    int val = model[row, column];
                    int targetRow = (val - 1) / Constants.ColumnCount;
                    int targetCol = (val - 1) % Constants.ColumnCount;
                    int distBefore = Math.Abs(row - targetRow) + Math.Abs(column - targetCol);
                    int distAfter = Math.Abs(model.FreeCellRow - targetRow) + Math.Abs(model.FreeCellColumn - targetCol);
                    int delta = distAfter - distBefore;

                    // Simulate board string
                    var arr = new int[16];
                    for (int r = 0; r < 4; r++)
                        for (int c = 0; c < 4; c++)
                            arr[r * 4 + c] = model[r, c];
                    arr[model.FreeCellRow * 4 + model.FreeCellColumn] = val;
                    arr[row * 4 + column] = Constants.FreeCellValue;
                    string encoded = string.Join(",", arr);

                    int penalty = (direction == opposite ? 2 : 0) + (visited != null && visited.Contains(encoded) ? 4 : 0);
                    candidates.Add((direction, delta + penalty, visited != null && visited.Contains(encoded)));
                }
            }

            if (candidates.Count == 0) return MoveDirection.None;
            return candidates.OrderBy(c => c.Score).First().Dir;
        }

        private void LoadViewModel(GameModel model)
        {
            Cells.Clear();
            int correct = 0;
            MoveDirection bestDir = FindBestDirection(model, MoveDirection.None, null);
            CellViewModel bestCell = null;

            Brush normalBg = _isDarkTheme ? CreateBrush(0x31, 0x32, 0x44) : Brushes.LightBlue;
            Brush correctBg = _isDarkTheme ? CreateBrush(0x2E, 0x7D, 0x32) : Brushes.LightGreen;
            Brush normalBorder = _isDarkTheme ? CreateBrush(0x58, 0x5B, 0x70) : Brushes.Brown;
            Brush fg = _isDarkTheme ? Brushes.White : Brushes.Black;

            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    if (model[row, column] == Constants.FreeCellValue)
                    {
                        continue;
                    }

                    var direction = MoveDirection.None;

                    if (row == model.FreeCellRow)
                    {
                        if (column == model.FreeCellColumn - 1) direction = MoveDirection.Right;
                        else if (column == model.FreeCellColumn + 1) direction = MoveDirection.Left;
                    }
                    else if (column == model.FreeCellColumn)
                    {
                        if (row == model.FreeCellRow - 1) direction = MoveDirection.Down;
                        else if (row == model.FreeCellRow + 1) direction = MoveDirection.Up;
                    }

                    int val = model[row, column];
                    bool isCorrect = val == row * Constants.ColumnCount + column + 1;
                    if (isCorrect) correct++;

                    var cell = new CellViewModel
                    {
                        Row = row,
                        Column = column,
                        Value = val,
                        Direction = direction,
                        Background = isCorrect ? correctBg : normalBg,
                        BorderBrush = normalBorder,
                        Foreground = fg,
                    };

                    if (direction != MoveDirection.None && direction == bestDir)
                    {
                        bestCell = cell;
                    }

                    Cells.Add(cell);
                }
            }

            if (_showHint && bestCell != null)
            {
                bestCell.IsHint = true;
                bestCell.BorderBrush = Brushes.Gold;
            }

            _correctCount = correct;
            OnPropertyChanged(nameof(MoveCount));
            OnPropertyChanged(nameof(ProgressText));
        }
    }
}
