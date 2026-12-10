using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Game2048.Common;
using Game2048.Common.Interfaces;
using Game2048.Common.Models;

namespace Game2048.Wpf.ViewModels
{

    public class MainViewModel : ViewModelBase
    {
        private readonly IGameService _gameService;
        private int _userId;
        private GameModel _game;
        private string _status;
        private string _playerName;
        private string _aiHintText;
        private bool _isDarkTheme;
        private bool _isBotRunning;
        private int _elapsedSeconds;

        private readonly DispatcherTimer _sessionTimer;
        private readonly DispatcherTimer _botTimer;

        public ObservableCollection<CellViewModel> Cells { get; private set; }
        public ObservableCollection<string> MergeLog { get; private set; }
        public ICommand NewGameCommand { get; private set; }
        public ICommand HintCommand { get; private set; }
        public ICommand ToggleBotCommand { get; private set; }

        public MainViewModel(IGameService gameService, User user)
        {
            _gameService = gameService;

            Cells = new ObservableCollection<CellViewModel>();
            for (int i = 0; i < Constants.Size * Constants.Size; i++)
                Cells.Add(new CellViewModel());

            MergeLog = new ObservableCollection<string>();

            NewGameCommand = new RelayCommand(p => NewGame());
            HintCommand = new RelayCommand(p => ShowAiHint());
            ToggleBotCommand = new RelayCommand(p => ToggleBot());

            _sessionTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _sessionTimer.Tick += (s, e) =>
            {
                _elapsedSeconds++;
                OnPropertyChanged(nameof(ElapsedTimeText));
            };

            _botTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(220) };
            _botTimer.Tick += (s, e) => BotStep();

            SwitchUser(user);
        }

        public string PlayerName
        {
            get { return _playerName; }
            private set { _playerName = value; OnPropertyChanged(); }
        }

        public int Score { get { return _game == null ? 0 : _game.Score; } }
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

        public int EmptyCells
        {
            get
            {
                if (_game == null) return 0;
                int empty = 0;
                foreach (var v in _game.Field)
                    if (v == 0) empty++;
                return empty;
            }
        }

        public string EfficiencyText
        {
            get
            {
                if (_game == null || _game.MoveCount == 0) return "0.0";
                return ((double)_game.Score / _game.MoveCount).ToString("0.0");
            }
        }

        public string ElapsedTimeText
        {
            get { return TimeSpan.FromSeconds(_elapsedSeconds).ToString(@"mm\:ss"); }
        }

        public string Status
        {
            get { return _status; }
            private set { _status = value; OnPropertyChanged(); }
        }

        public string AiHintText
        {
            get { return _aiHintText; }
            private set { _aiHintText = value; OnPropertyChanged(); }
        }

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

        public string BotButtonText
        {
            get { return _isBotRunning ? "Стоп Бот" : "Авто-бот"; }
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

        public void SwitchUser(User user)
        {
            StopBot();
            _userId = user.Id;
            PlayerName = user.Name;
            _game = _gameService.GetByUserId(_userId);
            _elapsedSeconds = 0;
            AiHintText = string.Empty;
            MergeLog.Clear();
            MergeLog.Add($"Профиль: {user.Name} (БД #{_game.Id})");
            OnPropertyChanged(nameof(ElapsedTimeText));
            _sessionTimer.Stop();
            _sessionTimer.Start();
            UpdateStatus();
            Refresh();
        }

        public void Move(MoveDirection direction)
        {
            if (_game == null) return;
            if (_gameService.IsWon(_userId) || _gameService.IsGameOver(_userId))
            {
                StopBot();
                return;
            }

            int prevScore = _game.Score;
            int prevMoves = _game.MoveCount;
            _game = _gameService.MakeMove(_userId, direction);
            AiHintText = string.Empty;

            if (_game.MoveCount != prevMoves)
            {
                int gained = _game.Score - prevScore;
                string arrow = direction == MoveDirection.Left ? "←"
                    : direction == MoveDirection.Right ? "→"
                    : direction == MoveDirection.Up ? "↑" : "↓";
                string entry = gained > 0
                    ? $"#{_game.MoveCount} {arrow}  +{gained} очков"
                    : $"#{_game.MoveCount} {arrow}";
                MergeLog.Insert(0, entry);
                while (MergeLog.Count > 30) MergeLog.RemoveAt(MergeLog.Count - 1);
            }

            Refresh();
            UpdateStatus();

            if (_gameService.IsWon(_userId) || _gameService.IsGameOver(_userId))
            {
                StopBot();
                _sessionTimer.Stop();
            }
        }

        public void StopBot()
        {
            _botTimer.Stop();
            IsBotRunning = false;
        }

        private void ToggleBot()
        {
            if (_isBotRunning)
            {
                StopBot();
            }
            else
            {
                if (_game == null || _gameService.IsWon(_userId) || _gameService.IsGameOver(_userId)) return;
                IsBotRunning = true;
                _botTimer.Start();
            }
        }

        private void BotStep()
        {
            var best = SuggestBestMove();
            if (best.HasValue)
            {
                Move(best.Value);
            }
            else
            {
                StopBot();
            }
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
                var sim = CloneGame(_game);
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

        private static GameModel CloneGame(GameModel src)
        {
            var copy = new GameModel
            {
                Id = src.Id,
                UserId = src.UserId,
                Score = src.Score,
                MoveCount = src.MoveCount
            };
            for (int r = 0; r < Constants.Size; r++)
                for (int c = 0; c < Constants.Size; c++)
                    copy.Field[r, c] = src.Field[r, c];
            return copy;
        }

        private void NewGame()
        {
            StopBot();
            if (_game != null) _gameService.Remove(_game.Id);
            _game = _gameService.GetByUserId(_userId);
            _elapsedSeconds = 0;
            AiHintText = string.Empty;
            MergeLog.Clear();
            MergeLog.Add("Новая игра в БД");
            OnPropertyChanged(nameof(ElapsedTimeText));
            _sessionTimer.Stop();
            _sessionTimer.Start();
            Refresh();
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (_gameService.IsWon(_userId)) Status = "Победа! Собрана плитка 2048";
            else if (_gameService.IsGameOver(_userId)) Status = "Игра окончена — ходов больше нет";
            else Status = _isBotRunning ? "Авто-бот играет..." : "Игра идёт (автосохранение в БД)";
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
            OnPropertyChanged(nameof(EmptyCells));
            OnPropertyChanged(nameof(EfficiencyText));
        }
    }
}
