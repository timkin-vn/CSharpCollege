using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Infrastucture;
using Ninject;
using System;
using System.Collections.ObjectModel;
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

        private int _elapsedSeconds;

        private int _correctCount;

        private bool _isDarkTheme;

        private bool _showHint;

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public ObservableCollection<string> MoveLog { get; } = new ObservableCollection<string>();

        public string UserName => _user?.Name ?? "<нет>";

        public int MoveCount => _model?.MoveCount ?? 0;

        public int CorrectCount => _correctCount;

        public string ProgressText => $"{_correctCount}/15 ({(int)(_correctCount * 100.0 / 15)}%)";

        public string ElapsedTimeText => TimeSpan.FromSeconds(_elapsedSeconds).ToString(@"mm\:ss");

        public string SpeedText
        {
            get
            {
                if (_elapsedSeconds < 5 || MoveCount == 0) return "—";
                double mpm = MoveCount / (_elapsedSeconds / 60.0);
                return $"{mpm:0} ход/мин";
            }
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

        public Brush WindowBackground => _isDarkTheme ? CreateBrush(0x1E, 0x1E, 0x2E) : CreateBrush(0xF8, 0xF9, 0xFA);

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
                OnPropertyChanged(nameof(SpeedText));
            };

            _model = new GameModel();
            LoadViewModel(_model);
        }

        public void CommitUser(UserModel userModel)
        {
            _user = userModel;
            OnPropertyChanged(nameof(UserName));

            _model = _service.GetByUserId(_user.Id);
            _showHint = false;
            _elapsedSeconds = 0;
            MoveLog.Clear();
            MoveLog.Add($"Вход: {_user.Name} (игра #{_model.Id})");
            OnPropertyChanged(nameof(ElapsedTimeText));
            OnPropertyChanged(nameof(SpeedText));
            _timer.Stop();
            _timer.Start();
            LoadViewModel(_model);
        }

        public void Initialize()
        {
            if (_user == null) return;
            _model = _service.GetByUserId(_user.Id);
            _showHint = false;
            _elapsedSeconds = 0;
            MoveLog.Clear();
            MoveLog.Add("Новая партия начата");
            OnPropertyChanged(nameof(ElapsedTimeText));
            OnPropertyChanged(nameof(SpeedText));
            _timer.Stop();
            _timer.Start();
            LoadViewModel(_model);
        }

        public void ResetGame()
        {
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

        public void MakeMove(MoveDirection direction, Action gameFinishedAction)
        {
            if (_user == null || _model == null || direction == MoveDirection.None)
            {
                return;
            }

            int prevMoves = _model.MoveCount;
            _model = _service.MakeMove(_model.Id, direction);
            _showHint = false;

            if (_model.MoveCount != prevMoves)
            {
                string arrow = direction == MoveDirection.Left ? "←"
                    : direction == MoveDirection.Right ? "→"
                    : direction == MoveDirection.Up ? "↑" : "↓";
                MoveLog.Insert(0, $"#{_model.MoveCount}: {arrow} ({ElapsedTimeText})");
                while (MoveLog.Count > 30) MoveLog.RemoveAt(MoveLog.Count - 1);
            }

            LoadViewModel(_model);
            OnPropertyChanged(nameof(SpeedText));

            if (_service.IsGameOver(_model.Id))
            {
                _timer.Stop();
                MoveLog.Insert(0, $"ПОБЕДА за {_model.MoveCount} ходов!");
                _service.RemoveGame(_model.Id);
                gameFinishedAction?.Invoke();
            }
        }

        public string BuildStatsSummary()
        {
            return $"Игра 15 | Игрок: {UserName} | Ходов: {MoveCount} | Время: {ElapsedTimeText} | Прогресс: {ProgressText}";
        }

        private void LoadViewModel(GameModel model)
        {
            Cells.Clear();
            int correct = 0;
            int bestDelta = int.MaxValue;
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

                    if (direction != MoveDirection.None)
                    {
                        int targetRow = (val - 1) / Constants.ColumnCount;
                        int targetCol = (val - 1) % Constants.ColumnCount;
                        int distBefore = Math.Abs(row - targetRow) + Math.Abs(column - targetCol);
                        int distAfter = Math.Abs(model.FreeCellRow - targetRow) + Math.Abs(model.FreeCellColumn - targetCol);
                        int delta = distAfter - distBefore;
                        if (delta < bestDelta)
                        {
                            bestDelta = delta;
                            bestCell = cell;
                        }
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
            OnPropertyChanged(nameof(CorrectCount));
            OnPropertyChanged(nameof(ProgressText));
        }
    }
}
