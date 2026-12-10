using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using TicTacToe.Business.Models;
using TicTacToe.Business.Services;
using TicTacToe.Wpf.Infrastructure;

namespace TicTacToe.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly GameService _service = new GameService();

        private readonly GameModel _model = new GameModel();

        private ModeOption _selectedMode = ModeOption.All[0];
        private string _status;
        private int _xWins;
        private int _oWins;
        private int _draws;

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public ModeOption[] Modes => ModeOption.All;

        /// <summary>
        /// Смена режима начинает новую партию.
        /// </summary>
        public ModeOption SelectedMode
        {
            get => _selectedMode;
            set
            {
                if (SetProperty(ref _selectedMode, value))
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

        public int XWins
        {
            get => _xWins;
            private set => SetProperty(ref _xWins, value);
        }

        public int OWins
        {
            get => _oWins;
            private set => SetProperty(ref _oWins, value);
        }

        public int Draws
        {
            get => _draws;
            private set => SetProperty(ref _draws, value);
        }

        public string OPlayerName => _model.IsVsComputer ? "Компьютер (O)" : "Нолики (O)";

        public ICommand CellClickCommand { get; }

        public ICommand NewGameCommand { get; }

        public ICommand ResetScoreCommand { get; }

        public MainWindowViewModel()
        {
            for (int row = 0; row < GameModel.Size; row++)
            {
                for (int column = 0; column < GameModel.Size; column++)
                {
                    Cells.Add(new CellViewModel { Row = row, Column = column });
                }
            }

            CellClickCommand = new RelayCommand(p => MakeMove((CellViewModel)p), p => p is CellViewModel cell && cell.Value == CellValue.Empty && !_model.IsOver);
            NewGameCommand = new RelayCommand(_ => NewGame());
            ResetScoreCommand = new RelayCommand(_ => XWins = OWins = Draws = 0);

            NewGame();
        }

        public void NewGame()
        {
            _service.Initialize(_model, SelectedMode.Mode);
            OnPropertyChanged(nameof(OPlayerName));
            LoadViewModel();
        }

        private void MakeMove(CellViewModel cell)
        {
            if (!_service.MakeMove(_model, cell.Row, cell.Column))
            {
                return;
            }

            if (_model.IsOver)
            {
                if (_model.Result == GameResult.XWins) XWins++;
                else if (_model.Result == GameResult.OWins) OWins++;
                else Draws++;
            }

            LoadViewModel();
        }

        private void LoadViewModel()
        {
            foreach (var cell in Cells)
            {
                cell.Value = _model[cell.Row, cell.Column];
                cell.IsWinning = _model.WinningCells.Contains(cell.Row * GameModel.Size + cell.Column);
            }

            Status = GetStatusText();
        }

        private string GetStatusText()
        {
            switch (_model.Result)
            {
                case GameResult.XWins:
                    return _model.IsVsComputer ? "Вы победили!" : "Победили крестики!";
                case GameResult.OWins:
                    return _model.IsVsComputer ? "Победил компьютер" : "Победили нолики!";
                case GameResult.Draw:
                    return "Ничья";
                default:
                    return _model.CurrentPlayer == CellValue.X ? "Ходят крестики (X)" : "Ходят нолики (O)";
            }
        }
    }
}
