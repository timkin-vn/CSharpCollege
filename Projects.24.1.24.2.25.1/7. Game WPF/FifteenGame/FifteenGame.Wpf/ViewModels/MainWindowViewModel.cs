using FifteenGame.Business.Models;
using FifteenGame.Business.Services;
using System;
using System.Collections.ObjectModel;

namespace FifteenGame.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly GameService _service = new GameService();
        private readonly GameModel _model = new GameModel();

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public int MovesUsed { get { return _model.MovesUsed; } }

        public int MovesRemaining { get { return GameModel.MoveLimit - _model.MovesUsed; } }

        public bool IsWon { get { return _model.IsWon; } }

        public bool IsLost { get { return _model.IsLost; } }

        public string StatusText
        {
            get
            {
                if (_model.IsWon) return "Сигнал восстановлен — победа!";
                if (_model.IsLost) return "Ходы закончились. Попробуйте ещё раз.";
                return "Погасите все клетки. Золотые клетки меняют квадрат 3×3.";
            }
        }

        public MainWindowViewModel()
        {
            Initialize();
        }

        public void Initialize()
        {
            _service.Initialize(_model);
            LoadViewModel();
            NotifyGameStateChanged();
        }

        public void MakeMove(int row, int column, Action gameFinishedAction)
        {
            if (!_service.MakeMove(_model, row, column))
            {
                return;
            }

            LoadViewModel();
            NotifyGameStateChanged();
            if (_service.IsGameOver(_model))
            {
                gameFinishedAction?.Invoke();
            }
        }

        private void LoadViewModel()
        {
            Cells.Clear();
            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    Cells.Add(new CellViewModel
                    {
                        Row = row,
                        Column = column,
                        IsLit = _model.IsLit(row, column),
                        IsRelay = GameService.IsRelayCell(row, column),
                    });
                }
            }
        }

        private void NotifyGameStateChanged()
        {
            OnPropertyChanged(nameof(MovesUsed));
            OnPropertyChanged(nameof(MovesRemaining));
            OnPropertyChanged(nameof(IsWon));
            OnPropertyChanged(nameof(IsLost));
            OnPropertyChanged(nameof(StatusText));
        }
    }
}
