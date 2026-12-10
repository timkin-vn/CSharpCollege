using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using TicTacToe.Business.Models;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.Common.Dtos;
using TicTacToe.Wpf.Infrastructure;

namespace TicTacToe.Wpf.ViewModels
{
    /// <summary>
    /// То же окно, что в проекте 7, но партия и счёт берутся из сервиса: каждый ход сохраняется,
    /// а при следующем входе незаконченная партия продолжается.
    /// </summary>
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly IGameSessionService _games;
        private readonly UserDto _user;

        private GameDto _game;
        private ModeOption _selectedMode;
        private bool _isLoading;
        private string _status;
        private string _error;
        private StatsDto _stats = new StatsDto();

        public event Action ChangeUserRequested;

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public ModeOption[] Modes => ModeOption.All;

        public string Title => $"Крестики-нолики | {_user.Name}";

        public string UserName => _user.Name;

        public bool IsChangingUser { get; private set; }

        /// <summary>
        /// Смена режима начинает новую партию.
        /// </summary>
        public ModeOption SelectedMode
        {
            get => _selectedMode;
            set
            {
                if (SetProperty(ref _selectedMode, value) && !_isLoading)
                {
                    NewGame();
                }
            }
        }

        public string Status
        {
            get => _status;
            private set => SetProperty(ref _status, value);
        }

        public string Error
        {
            get => _error;
            private set => SetProperty(ref _error, value);
        }

        public StatsDto Stats
        {
            get => _stats;
            private set => SetProperty(ref _stats, value);
        }

        public string OPlayerName => _game != null && _game.Mode != GameMode.TwoPlayers ? "Компьютер (O)" : "Нолики (O)";

        public ICommand CellClickCommand { get; }

        public ICommand NewGameCommand { get; }

        public ICommand ChangeUserCommand { get; }

        public MainWindowViewModel(IGameSessionService games, UserDto user)
        {
            _games = games;
            _user = user;

            for (int row = 0; row < GameModel.Size; row++)
            {
                for (int column = 0; column < GameModel.Size; column++)
                {
                    Cells.Add(new CellViewModel { Row = row, Column = column });
                }
            }

            CellClickCommand = new RelayCommand(
                p => MakeMove((CellViewModel)p),
                p => p is CellViewModel cell && cell.Value == CellValue.Empty && _game != null && _game.Result == GameResult.InProgress);
            NewGameCommand = new RelayCommand(_ => NewGame());
            ChangeUserCommand = new RelayCommand(_ =>
            {
                IsChangingUser = true;
                ChangeUserRequested?.Invoke();
            });

            Run(() => _games.GetCurrentGame(_user.Id));
        }

        public void NewGame()
        {
            var mode = SelectedMode?.Mode ?? GameMode.ComputerEasy;
            Run(() => _games.NewGame(_user.Id, mode));
        }

        private void MakeMove(CellViewModel cell)
        {
            Run(() => _games.MakeMove(_game.Id, cell.Row, cell.Column));
        }

        /// <summary>
        /// Вызывает сервис и показывает результат; ошибку базы или сервера пишет в окне, а не роняет программу.
        /// </summary>
        private void Run(Func<GameDto> action)
        {
            try
            {
                _game = action();
                Stats = _games.GetStats(_user.Id);
                Error = null;
                LoadViewModel();
            }
            catch (Exception ex)
            {
                Error = "Ошибка: " + ex.Message;
            }
        }

        private void LoadViewModel()
        {
            foreach (var cell in Cells)
            {
                int index = cell.Row * GameModel.Size + cell.Column;
                var c = _game.Board[index];
                cell.Value = c == 'X' ? CellValue.X : c == 'O' ? CellValue.O : CellValue.Empty;
                cell.IsWinning = _game.WinningCells.Contains(index);
            }

            // Режим в списке показывает режим загруженной партии и не начинает новую
            _isLoading = true;
            SelectedMode = ModeOption.All.First(m => m.Mode == _game.Mode);
            _isLoading = false;

            OnPropertyChanged(nameof(OPlayerName));
            Status = GetStatusText();
        }

        private string GetStatusText()
        {
            bool vsComputer = _game.Mode != GameMode.TwoPlayers;
            switch (_game.Result)
            {
                case GameResult.XWins:
                    return vsComputer ? "Вы победили!" : "Победили крестики!";
                case GameResult.OWins:
                    return vsComputer ? "Победил компьютер" : "Победили нолики!";
                case GameResult.Draw:
                    return "Ничья";
                default:
                    return _game.CurrentPlayer == CellValue.X ? "Ходят крестики (X)" : "Ходят нолики (O)";
            }
        }
    }
}
