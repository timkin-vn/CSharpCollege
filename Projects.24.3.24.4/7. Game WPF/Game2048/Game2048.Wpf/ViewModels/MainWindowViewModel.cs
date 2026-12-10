using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Game2048.Business;

namespace Game2048.Wpf.ViewModels
{

    public class MainWindowViewModel : ViewModelBase
    {
        private const int MaxUndoSteps = 20;

        private readonly GameService _gameService = new GameService();
        private readonly List<GameModel> _history = new List<GameModel>();
        private GameModel _game;
        private string _status;
        private int _bestScore;
        private bool _continueAfterWin;
        private string _selectedTheme = "Классика";
        private double _tileCornerRadius = 5;

        public ObservableCollection<CellViewModel> Cells { get; private set; }
        public List<string> Themes { get; private set; }
        public ICommand NewGameCommand { get; private set; }
        public ICommand UndoCommand { get; private set; }
        public ICommand ContinueCommand { get; private set; }

        public MainWindowViewModel()
        {
            Themes = new List<string> { "Классика", "Тёмная", "Неон", "Пастель", "Океан" };
            Cells = new ObservableCollection<CellViewModel>();
            for (int i = 0; i < GameModel.Size * GameModel.Size; i++)
                Cells.Add(new CellViewModel());

            NewGameCommand = new RelayCommand(p => NewGame());
            UndoCommand = new RelayCommand(p => Undo(), p => CanUndo);
            ContinueCommand = new RelayCommand(p => ContinueGame(), p => CanContinue);
            NewGame();
        }

        public string SelectedTheme
        {
            get { return _selectedTheme; }
            set
            {
                if (_selectedTheme != value)
                {
                    _selectedTheme = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WindowBackground));
                    OnPropertyChanged(nameof(BoardBackground));
                    OnPropertyChanged(nameof(CardBackground));
                    OnPropertyChanged(nameof(TextForeground));
                    OnPropertyChanged(nameof(SubTextForeground));
                    foreach (var cell in Cells)
                        cell.Theme = _selectedTheme;
                }
            }
        }

        public double TileCornerRadius
        {
            get { return _tileCornerRadius; }
            set
            {
                if (Math.Abs(_tileCornerRadius - value) > 0.01)
                {
                    _tileCornerRadius = value;
                    OnPropertyChanged();
                    foreach (var cell in Cells)
                        cell.CornerRadiusValue = _tileCornerRadius;
                }
            }
        }

        public Brush WindowBackground
        {
            get
            {
                switch (_selectedTheme)
                {
                    case "Тёмная": return CreateBrush(0x18, 0x18, 0x25);
                    case "Неон": return CreateBrush(0x0D, 0x0E, 0x1B);
                    case "Пастель": return CreateBrush(0xFD, 0xF6, 0xFA);
                    case "Океан": return CreateBrush(0xE0, 0xF7, 0xFA);
                    default: return CreateBrush(0xFA, 0xF8, 0xEF);
                }
            }
        }

        public Brush BoardBackground
        {
            get
            {
                switch (_selectedTheme)
                {
                    case "Тёмная": return CreateBrush(0x23, 0x23, 0x34);
                    case "Неон": return CreateBrush(0x12, 0x14, 0x2B);
                    case "Пастель": return CreateBrush(0xD8, 0xCE, 0xDD);
                    case "Океан": return CreateBrush(0x80, 0xDE, 0xEA);
                    default: return CreateBrush(0xBB, 0xAD, 0xA0);
                }
            }
        }

        public Brush CardBackground
        {
            get
            {
                switch (_selectedTheme)
                {
                    case "Тёмная": return CreateBrush(0x31, 0x32, 0x44);
                    case "Неон": return CreateBrush(0x28, 0x2C, 0x5A);
                    case "Пастель": return CreateBrush(0xB3, 0x9D, 0xDB);
                    case "Океан": return CreateBrush(0x00, 0x83, 0x8F);
                    default: return CreateBrush(0xBB, 0xAD, 0xA0);
                }
            }
        }

        public Brush TextForeground
        {
            get
            {
                switch (_selectedTheme)
                {
                    case "Тёмная": return Brushes.White;
                    case "Неон": return CreateBrush(0x00, 0xE5, 0xFF);
                    case "Пастель": return CreateBrush(0x5E, 0x54, 0x8E);
                    case "Океан": return CreateBrush(0x00, 0x4D, 0x40);
                    default: return CreateBrush(0x77, 0x6E, 0x65);
                }
            }
        }

        public Brush SubTextForeground
        {
            get
            {
                switch (_selectedTheme)
                {
                    case "Тёмная": return CreateBrush(0xA6, 0xAD, 0xC8);
                    case "Неон": return CreateBrush(0xB3, 0x88, 0xFF);
                    case "Пастель": return CreateBrush(0x8A, 0x7F, 0x9E);
                    case "Океан": return CreateBrush(0x00, 0x69, 0x5C);
                    default: return CreateBrush(0x9E, 0x94, 0x8A);
                }
            }
        }

        private static Brush CreateBrush(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }

        public int Score
        {
            get { return _game == null ? 0 : _game.Score; }
        }

        public int BestScore
        {
            get { return _bestScore; }
            private set
            {
                if (_bestScore != value)
                {
                    _bestScore = value;
                    OnPropertyChanged();
                }
            }
        }

        public int MoveCount
        {
            get { return _game == null ? 0 : _game.MoveCount; }
        }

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

        public bool CanUndo
        {
            get { return _history.Count > 0; }
        }

        public bool CanContinue
        {
            get { return _game != null && !_continueAfterWin && _gameService.IsWon(_game) && !_gameService.IsGameOver(_game); }
        }

        public Visibility ContinueVisibility
        {
            get { return CanContinue ? Visibility.Visible : Visibility.Collapsed; }
        }

        public string Status
        {
            get { return _status; }
            private set { _status = value; OnPropertyChanged(); }
        }

        public void NewGame()
        {
            _game = _gameService.Initialize();
            _history.Clear();
            _continueAfterWin = false;
            Status = "Игра идёт";
            Refresh();
        }

        public void Move(MoveDirection direction)
        {
            if (_game == null) return;
            if ((!_continueAfterWin && _gameService.IsWon(_game)) || _gameService.IsGameOver(_game)) return;

            var snapshot = _game.Clone();
            bool changed = _gameService.MakeMove(_game, direction);
            if (!changed) return;

            _history.Add(snapshot);
            if (_history.Count > MaxUndoSteps)
                _history.RemoveAt(0);

            if (_game.Score > BestScore)
                BestScore = _game.Score;

            if (!_continueAfterWin && _gameService.IsWon(_game))
                Status = "Победа! Собрана плитка 2048 (можно продолжить)";
            else if (_gameService.IsGameOver(_game))
                Status = "Игра окончена — ходов больше нет";
            else
                Status = _continueAfterWin ? "Бесконечный режим" : "Игра идёт";

            Refresh();
        }

        public void Undo()
        {
            if (_history.Count == 0) return;

            int lastIndex = _history.Count - 1;
            _game = _history[lastIndex];
            _history.RemoveAt(lastIndex);
            Status = _continueAfterWin ? "Бесконечный режим (ход отменён)" : "Ход отменён";
            Refresh();
        }

        public void ContinueGame()
        {
            if (!CanContinue) return;
            _continueAfterWin = true;
            Status = "Бесконечный режим";
            Refresh();
        }

        private void Refresh()
        {
            int n = GameModel.Size;
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    Cells[r * n + c].Value = _game.Field[r, c];

            OnPropertyChanged(nameof(Score));
            OnPropertyChanged(nameof(MoveCount));
            OnPropertyChanged(nameof(MaxTile));
            OnPropertyChanged(nameof(CanUndo));
            OnPropertyChanged(nameof(CanContinue));
            OnPropertyChanged(nameof(ContinueVisibility));
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
