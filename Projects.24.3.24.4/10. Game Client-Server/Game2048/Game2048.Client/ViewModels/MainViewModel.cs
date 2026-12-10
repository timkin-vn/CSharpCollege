using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Game2048.Common;
using Game2048.Common.Interfaces;
using Game2048.Common.Models;

namespace Game2048.Client.ViewModels
{

    public class MainViewModel : ViewModelBase
    {
        private readonly IGameService _gameService;
        private readonly int _userId;
        private GameModel _game;
        private string _status;
        private string _aiHintText;
        private string _comboText;
        private string _serverStatus = "Проверка...";
        private string _pingText = "—";
        private Brush _serverStatusBrush = Brushes.Orange;
        private bool _isDarkTheme;
        private bool _isBotRunning;
        private int _bestScore;
        private int _streakCount;
        private int _botSpeedIndex = 1; // 0: Медленно (450мс), 1: Средне (220мс), 2: Турбо (80мс)

        private readonly DispatcherTimer _botTimer;
        private readonly DispatcherTimer _pingTimer;

        public ObservableCollection<CellViewModel> Cells { get; private set; }
        public ObservableCollection<string> NetworkLog { get; private set; }
        public ICommand NewGameCommand { get; private set; }
        public ICommand SyncCommand { get; private set; }
        public ICommand HintCommand { get; private set; }
        public ICommand ToggleBotCommand { get; private set; }
        public ICommand CycleSpeedCommand { get; private set; }
        public string PlayerName { get; private set; }

        public string ServerUrl
        {
            get { return ConfigurationManager.AppSettings["ServerUrl"] ?? "http://localhost:5000/"; }
        }

        public MainViewModel(IGameService gameService, User user)
        {
            _gameService = gameService;
            _userId = user.Id;
            PlayerName = user.Name;

            Cells = new ObservableCollection<CellViewModel>();
            for (int i = 0; i < Constants.Size * Constants.Size; i++)
                Cells.Add(new CellViewModel());

            NetworkLog = new ObservableCollection<string>();

            NewGameCommand = new RelayCommand(p => NewGame());
            SyncCommand = new RelayCommand(p => SyncFromServer());
            HintCommand = new RelayCommand(p => ShowAiHint());
            ToggleBotCommand = new RelayCommand(p => ToggleBot());
            CycleSpeedCommand = new RelayCommand(p => CycleBotSpeed());

            _botTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(220) };
            _botTimer.Tick += (s, e) => BotStep();

            _pingTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _pingTimer.Tick += async (s, e) => await CheckServerPingAsync();
            _pingTimer.Start();

            var sw = Stopwatch.StartNew();
            _game = _gameService.GetByUserId(_userId);
            sw.Stop();
            _bestScore = _game.Score;
            AddLog($"GET get-by-user-id ({sw.ElapsedMilliseconds} мс)");

            UpdateStatus();
            Refresh();
            _ = CheckServerPingAsync();
        }

        public int Score { get { return _game == null ? 0 : _game.Score; } }
        public int BestScore { get { return _bestScore; } private set { _bestScore = value; OnPropertyChanged(); } }
        public int MoveCount { get { return _game == null ? 0 : _game.MoveCount; } }

        public int MaxTile
        {
            get
            {
                if (_game == null) return 0;
                int max = 0;
                foreach (var v in _game.Field)
                    if (v > max) max = v;
                return max;
            }
        }

        public string Status { get { return _status; } private set { _status = value; OnPropertyChanged(); } }
        public string AiHintText { get { return _aiHintText; } private set { _aiHintText = value; OnPropertyChanged(); } }
        public string ComboText { get { return _comboText; } private set { _comboText = value; OnPropertyChanged(); } }
        public string ServerStatus { get { return _serverStatus; } private set { _serverStatus = value; OnPropertyChanged(); } }
        public string PingText { get { return _pingText; } private set { _pingText = value; OnPropertyChanged(); } }
        public Brush ServerStatusBrush { get { return _serverStatusBrush; } private set { _serverStatusBrush = value; OnPropertyChanged(); } }

        public bool IsBotRunning
        {
            get { return _isBotRunning; }
            private set
            {
                _isBotRunning = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BotButtonText));
            }
        }

        public string BotButtonText { get { return _isBotRunning ? "Стоп Бот" : "Авто-бот"; } }

        public string BotSpeedText
        {
            get
            {
                switch (_botSpeedIndex)
                {
                    case 0: return "Скорость: 1x";
                    case 2: return "Скорость: Турбо";
                    default: return "Скорость: 2x";
                }
            }
        }

        public bool IsDarkTheme
        {
            get { return _isDarkTheme; }
            set
            {
                if (_isDarkTheme != value)
                {
                    _isDarkTheme = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WindowBackground));
                    OnPropertyChanged(nameof(PanelBackground));
                    OnPropertyChanged(nameof(BoardBackground));
                    OnPropertyChanged(nameof(TextForeground));
                    OnPropertyChanged(nameof(SubTextForeground));
                }
            }
        }

        public Brush WindowBackground { get { return _isDarkTheme ? CreateBrush(0x18, 0x18, 0x25) : CreateBrush(0xFA, 0xF8, 0xEF); } }
        public Brush PanelBackground { get { return _isDarkTheme ? CreateBrush(0x25, 0x26, 0x38) : CreateBrush(0xEE, 0xE4, 0xDA); } }
        public Brush BoardBackground { get { return _isDarkTheme ? CreateBrush(0x31, 0x32, 0x44) : CreateBrush(0xBB, 0xAD, 0xA0); } }
        public Brush TextForeground { get { return _isDarkTheme ? Brushes.White : CreateBrush(0x77, 0x6E, 0x65); } }
        public Brush SubTextForeground { get { return _isDarkTheme ? CreateBrush(0xA6, 0xAD, 0xC8) : CreateBrush(0x9E, 0x94, 0x8A); } }

        private static Brush CreateBrush(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }

        private void AddLog(string msg)
        {
            NetworkLog.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {msg}");
            while (NetworkLog.Count > 25) NetworkLog.RemoveAt(NetworkLog.Count - 1);
        }

        private void CycleBotSpeed()
        {
            _botSpeedIndex = (_botSpeedIndex + 1) % 3;
            int ms = _botSpeedIndex == 0 ? 450 : (_botSpeedIndex == 2 ? 80 : 220);
            _botTimer.Interval = TimeSpan.FromMilliseconds(ms);
            OnPropertyChanged(nameof(BotSpeedText));
        }

        public async Task CheckServerPingAsync()
        {
            try
            {
                using (var client = new HttpClient { BaseAddress = new Uri(ServerUrl), Timeout = TimeSpan.FromSeconds(2) })
                {
                    var sw = Stopwatch.StartNew();
                    var resp = await client.GetAsync($"api/users/get-by-id/{_userId}");
                    sw.Stop();
                    if (resp.IsSuccessStatusCode)
                    {
                        ServerStatus = "Онлайн";
                        ServerStatusBrush = Brushes.LimeGreen;
                        PingText = $"{sw.ElapsedMilliseconds} мс";
                    }
                    else
                    {
                        ServerStatus = $"HTTP {(int)resp.StatusCode}";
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

        public void Move(MoveDirection direction)
        {
            if (_game == null) return;
            if (_gameService.IsWon(_userId) || _gameService.IsGameOver(_userId))
            {
                StopBot();
                return;
            }

            try
            {
                int prevScore = _game.Score;
                var sw = Stopwatch.StartNew();
                _game = _gameService.MakeMove(_userId, direction);
                sw.Stop();

                int gained = _game.Score - prevScore;
                if (gained > 0)
                {
                    _streakCount++;
                    ComboText = _streakCount >= 2 ? $"Комбо x{_streakCount}! (+{gained})" : $"+{gained} очков";
                }
                else
                {
                    _streakCount = 0;
                    ComboText = string.Empty;
                }

                if (_game.Score > BestScore) BestScore = _game.Score;

                AiHintText = string.Empty;
                AddLog($"POST make-move ({direction}) — {sw.ElapsedMilliseconds} мс");
                Refresh();
                UpdateStatus();

                if (_gameService.IsWon(_userId) || _gameService.IsGameOver(_userId))
                {
                    StopBot();
                }
            }
            catch (Exception ex)
            {
                StopBot();
                ServerStatus = "Офлайн";
                ServerStatusBrush = Brushes.Red;
                AddLog("Ошибка сети: " + ex.Message);
            }
        }

        public void SyncFromServer()
        {
            try
            {
                var sw = Stopwatch.StartNew();
                _game = _gameService.GetByUserId(_userId);
                sw.Stop();
                if (_game.Score > BestScore) BestScore = _game.Score;
                AddLog($"GET sync ({sw.ElapsedMilliseconds} мс)");
                Refresh();
                UpdateStatus();
                _ = CheckServerPingAsync();
            }
            catch (Exception ex)
            {
                ServerStatus = "Офлайн";
                ServerStatusBrush = Brushes.Red;
                AddLog("Ошибка синхронизации: " + ex.Message);
            }
        }

        public void StopBot()
        {
            _botTimer.Stop();
            IsBotRunning = false;
        }

        public void DisposeTimers()
        {
            _botTimer.Stop();
            _pingTimer.Stop();
            IsBotRunning = false;
        }

        private void ToggleBot()
        {
            if (_isBotRunning)
            {
                _botTimer.Stop();
                IsBotRunning = false;
                UpdateStatus();
            }
            else
            {
                if (_game == null || _gameService.IsWon(_userId) || _gameService.IsGameOver(_userId)) return;
                IsBotRunning = true;
                UpdateStatus();
                _botTimer.Start();
            }
        }

        private void BotStep()
        {
            var best = SuggestBestMove();
            if (best.HasValue)
                Move(best.Value);
            else
                StopBot();
        }

        private void ShowAiHint()
        {
            var best = SuggestBestMove();
            if (!best.HasValue)
            {
                AiHintText = "Ходов больше нет";
                return;
            }
            string dirName = best.Value == MoveDirection.Left ? "← Влево"
                : best.Value == MoveDirection.Right ? "→ Вправо"
                : best.Value == MoveDirection.Up ? "↑ Вверх" : "↓ Вниз";
            AiHintText = "ИИ советует: " + dirName;
        }

        private MoveDirection? SuggestBestMove()
        {
            if (_game == null) return null;
            MoveDirection[] dirs = { MoveDirection.Down, MoveDirection.Left, MoveDirection.Right, MoveDirection.Up };
            MoveDirection? bestDir = null;
            int bestEval = int.MinValue;

            foreach (var dir in dirs)
            {
                var sim = new GameModel { Score = _game.Score, MoveCount = _game.MoveCount };
                for (int r = 0; r < Constants.Size; r++)
                    for (int c = 0; c < Constants.Size; c++)
                        sim.Field[r, c] = _game.Field[r, c];

                int before = sim.Score;
                if (!GameLogic.MakeMove(sim, dir)) continue;

                int empty = 0;
                for (int r = 0; r < Constants.Size; r++)
                    for (int c = 0; c < Constants.Size; c++)
                        if (sim.Field[r, c] == 0) empty++;

                int eval = empty * 25 + (sim.Score - before);
                if (eval > bestEval)
                {
                    bestEval = eval;
                    bestDir = dir;
                }
            }
            return bestDir;
        }

        private void NewGame()
        {
            _botTimer.Stop();
            IsBotRunning = false;
            try
            {
                var sw = Stopwatch.StartNew();
                if (_game != null) _gameService.Remove(_game.Id);
                _game = _gameService.GetByUserId(_userId);
                sw.Stop();
                _streakCount = 0;
                ComboText = string.Empty;
                AiHintText = string.Empty;
                AddLog($"DELETE+GET new-game ({sw.ElapsedMilliseconds} мс)");
                Refresh();
                UpdateStatus();
            }
            catch (Exception ex)
            {
                AddLog("Ошибка новой игры: " + ex.Message);
            }
        }

        private void UpdateStatus()
        {
            if (_gameService.IsWon(_userId)) Status = "Победа! Собрана плитка 2048";
            else if (_gameService.IsGameOver(_userId)) Status = "Игра окончена — ходов больше нет";
            else Status = _isBotRunning ? "Авто-бот играет через Web API..." : "Игра идёт (синхронизация с Web API)";
        }

        private void Refresh()
        {
            int n = Constants.Size;
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    Cells[r * n + c].Value = _game.Field[r, c];
            OnPropertyChanged(nameof(Score));
            OnPropertyChanged(nameof(MoveCount));
            OnPropertyChanged(nameof(MaxTile));
        }
    }
}
