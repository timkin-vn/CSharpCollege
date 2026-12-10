using FifteenGame.Business.Models;
using FifteenGame.Business.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Threading;

namespace FifteenGame.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private class ThemePalette
        {
            public Brush WindowBackground { get; set; }
            public Brush BoardBackground { get; set; }
            public Brush TileBackground { get; set; }
            public Brush CorrectTileBackground { get; set; }
            public Brush TileBorder { get; set; }
            public Brush TileForeground { get; set; }
            public Brush TextForeground { get; set; }
            public Brush SubTextForeground { get; set; }
        }

        private static readonly Dictionary<string, ThemePalette> _palettes = new Dictionary<string, ThemePalette>
        {
            ["Классика"] = new ThemePalette
            {
                WindowBackground = Brushes.White,
                BoardBackground = CreateBrush(0xF3, 0xEC, 0xE1),
                TileBackground = Brushes.LightBlue,
                CorrectTileBackground = Brushes.LightGreen,
                TileBorder = Brushes.Brown,
                TileForeground = Brushes.Black,
                TextForeground = Brushes.Black,
                SubTextForeground = Brushes.Gray,
            },
            ["Тёмная"] = new ThemePalette
            {
                WindowBackground = CreateBrush(0x1E, 0x1E, 0x2E),
                BoardBackground = CreateBrush(0x18, 0x18, 0x25),
                TileBackground = CreateBrush(0x31, 0x32, 0x44),
                CorrectTileBackground = CreateBrush(0x2E, 0x7D, 0x32),
                TileBorder = CreateBrush(0x58, 0x5B, 0x70),
                TileForeground = Brushes.White,
                TextForeground = Brushes.White,
                SubTextForeground = CreateBrush(0xA6, 0xAD, 0xC8),
            },
            ["Неон"] = new ThemePalette
            {
                WindowBackground = CreateBrush(0x0F, 0x10, 0x20),
                BoardBackground = CreateBrush(0x16, 0x18, 0x30),
                TileBackground = CreateBrush(0x1E, 0x21, 0x42),
                CorrectTileBackground = CreateBrush(0x00, 0x89, 0x7B),
                TileBorder = CreateBrush(0x00, 0xE5, 0xFF),
                TileForeground = CreateBrush(0xE0, 0xF7, 0xFA),
                TextForeground = CreateBrush(0x00, 0xE5, 0xFF),
                SubTextForeground = CreateBrush(0xB3, 0x88, 0xFF),
            },
            ["Океан"] = new ThemePalette
            {
                WindowBackground = CreateBrush(0xE0, 0xF7, 0xFA),
                BoardBackground = CreateBrush(0xB2, 0xEB, 0xF2),
                TileBackground = CreateBrush(0x4D, 0xD0, 0xE1),
                CorrectTileBackground = CreateBrush(0x00, 0x89, 0x7B),
                TileBorder = CreateBrush(0x00, 0x60, 0x64),
                TileForeground = Brushes.White,
                TextForeground = CreateBrush(0x00, 0x4D, 0x40),
                SubTextForeground = CreateBrush(0x00, 0x69, 0x5C),
            },
            ["Закат"] = new ThemePalette
            {
                WindowBackground = CreateBrush(0xFF, 0xF3, 0xE0),
                BoardBackground = CreateBrush(0xFF, 0xE0, 0xB2),
                TileBackground = CreateBrush(0xFF, 0x8A, 0x65),
                CorrectTileBackground = CreateBrush(0xFF, 0xCA, 0x28),
                TileBorder = CreateBrush(0xBF, 0x36, 0x0C),
                TileForeground = CreateBrush(0x3E, 0x27, 0x23),
                TextForeground = CreateBrush(0x4E, 0x34, 0x2E),
                SubTextForeground = CreateBrush(0x8D, 0x6E, 0x63),
            },
        };

        private static Brush CreateBrush(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }

        private GameService _service = new GameService();

        private GameModel _model = new GameModel();

        private Stack<MoveDirection> _history = new Stack<MoveDirection>();

        private DispatcherTimer _timer;

        private int _moveCount;

        private int _elapsedSeconds;

        private int? _bestMoves;

        private int _correctCount;

        private string _selectedTheme = "Классика";

        private double _cornerRadius = 10;

        private bool _highlightCorrect = true;

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public List<string> Themes { get; } = new List<string> { "Классика", "Тёмная", "Неон", "Океан", "Закат" };

        private ThemePalette CurrentPalette => _palettes[_selectedTheme];

        public string SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                if (_selectedTheme != value && _palettes.ContainsKey(value))
                {
                    _selectedTheme = value;
                    OnPropertyChanged(nameof(SelectedTheme));
                    OnPropertyChanged(nameof(WindowBackground));
                    OnPropertyChanged(nameof(BoardBackground));
                    OnPropertyChanged(nameof(TextForeground));
                    OnPropertyChanged(nameof(SubTextForeground));
                    LoadViewModel(_model);
                }
            }
        }

        public double CornerRadius
        {
            get => _cornerRadius;
            set
            {
                if (Math.Abs(_cornerRadius - value) > 0.01)
                {
                    _cornerRadius = value;
                    OnPropertyChanged(nameof(CornerRadius));
                    LoadViewModel(_model);
                }
            }
        }

        public bool HighlightCorrect
        {
            get => _highlightCorrect;
            set
            {
                if (_highlightCorrect != value)
                {
                    _highlightCorrect = value;
                    OnPropertyChanged(nameof(HighlightCorrect));
                    LoadViewModel(_model);
                }
            }
        }

        public Brush WindowBackground => CurrentPalette.WindowBackground;

        public Brush BoardBackground => CurrentPalette.BoardBackground;

        public Brush TextForeground => CurrentPalette.TextForeground;

        public Brush SubTextForeground => CurrentPalette.SubTextForeground;

        public int MoveCount
        {
            get => _moveCount;
            private set
            {
                _moveCount = value;
                OnPropertyChanged(nameof(MoveCount));
            }
        }

        public string CorrectProgressText => $"{_correctCount}/15";

        public string ElapsedTimeText => TimeSpan.FromSeconds(_elapsedSeconds).ToString(@"mm\:ss");

        public string BestMovesText => _bestMoves.HasValue ? _bestMoves.Value.ToString() : "—";

        public bool CanUndo => _history.Count > 0;

        public MainWindowViewModel()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1),
            };
            _timer.Tick += (s, e) =>
            {
                _elapsedSeconds++;
                OnPropertyChanged(nameof(ElapsedTimeText));
            };

            Initialize();
        }

        public void Initialize()
        {
            _service.Shuffle(_model);
            _history.Clear();
            MoveCount = 0;
            _elapsedSeconds = 0;
            OnPropertyChanged(nameof(ElapsedTimeText));
            OnPropertyChanged(nameof(CanUndo));
            _timer.Stop();
            _timer.Start();
            LoadViewModel(_model);
        }

        public void MakeMove(MoveDirection direction, Action gameFinishedAction)
        {
            if (direction == MoveDirection.None)
            {
                return;
            }

            if (_service.MakeMove(_model, direction))
            {
                _history.Push(direction);
                MoveCount++;
                OnPropertyChanged(nameof(CanUndo));
                LoadViewModel(_model);

                if (_service.IsGameOver(_model))
                {
                    _timer.Stop();
                    if (!_bestMoves.HasValue || MoveCount < _bestMoves.Value)
                    {
                        _bestMoves = MoveCount;
                        OnPropertyChanged(nameof(BestMovesText));
                    }

                    gameFinishedAction?.Invoke();
                }
            }
        }

        public void Undo()
        {
            if (_history.Count == 0)
            {
                return;
            }

            var lastMove = _history.Pop();
            var opposite = GetOppositeDirection(lastMove);
            if (_service.MakeMove(_model, opposite))
            {
                if (MoveCount > 0)
                {
                    MoveCount--;
                }

                LoadViewModel(_model);
            }

            OnPropertyChanged(nameof(CanUndo));
        }

        private static MoveDirection GetOppositeDirection(MoveDirection direction)
        {
            switch (direction)
            {
                case MoveDirection.Left: return MoveDirection.Right;
                case MoveDirection.Right: return MoveDirection.Left;
                case MoveDirection.Up: return MoveDirection.Down;
                case MoveDirection.Down: return MoveDirection.Up;
                default: return MoveDirection.None;
            }
        }

        private void LoadViewModel(GameModel model)
        {
            var palette = CurrentPalette;
            int correct = 0;

            Cells.Clear();
            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    if (model[row, column] == GameModel.FreeCellValue)
                    {
                        continue;
                    }

                    var direction = MoveDirection.None;

                    if (row == model.FreeCellRow)
                    {
                        if (column == model.FreeCellColumn - 1)
                        {
                            direction = MoveDirection.Right;
                        }
                        else if (column == model.FreeCellColumn + 1)
                        {
                            direction = MoveDirection.Left;
                        }
                    }
                    else if (column == model.FreeCellColumn)
                    {
                        if (row == model.FreeCellRow - 1)
                        {
                            direction = MoveDirection.Down;
                        }
                        else if (row == model.FreeCellRow + 1)
                        {
                            direction = MoveDirection.Up;
                        }
                    }

                    int val = model[row, column];
                    bool isCorrect = val == row * GameModel.ColumnCount + column + 1;
                    if (isCorrect)
                    {
                        correct++;
                    }

                    Cells.Add(new CellViewModel
                    {
                        Row = row,
                        Column = column,
                        Value = val,
                        Direction = direction,
                        Background = (HighlightCorrect && isCorrect) ? palette.CorrectTileBackground : palette.TileBackground,
                        BorderBrush = palette.TileBorder,
                        Foreground = palette.TileForeground,
                        CornerRadius = CornerRadius,
                    });
                }
            }

            _correctCount = correct;
            OnPropertyChanged(nameof(CorrectProgressText));
        }
    }
}
