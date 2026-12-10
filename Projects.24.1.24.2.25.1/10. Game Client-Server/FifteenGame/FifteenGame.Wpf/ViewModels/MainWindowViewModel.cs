using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Infrastructure;
using Ninject;
using System;
using System.Collections.ObjectModel;

namespace FifteenGame.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly IGameService _service = NinjectKernel.Instance.Get<IGameService>();
        private GameModel _model = new GameModel();
        private UserModel _user;

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();
        public string UserName { get { return _user == null ? "<нет>" : _user.Name; } }
        public int MoveCount { get { return _model == null ? 0 : _model.MoveCount; } }
        public int MoveLimit { get { return Constants.MoveLimit; } }
        public bool IsWon { get { return _model != null && _model.IsWon; } }
        public bool IsLost { get { return _model != null && _model.IsLost; } }
        public string StatusText
        {
            get
            {
                if (_user == null) return "Войдите, чтобы начать игру.";
                if (IsWon) return "Сигнал восстановлен — победа!";
                if (IsLost) return "Ходы закончились. Попробуйте ещё раз.";
                return "Погасите все клетки. Золотые клетки меняют квадрат 3×3.";
            }
        }

        public MainWindowViewModel()
        {
        }

        public void CommitUser(UserModel user)
        {
            _user = user;
            _model = _service.GetByUserId(_user.Id);
            LoadViewModel();
            NotifyGameStateChanged();
        }

        public void Initialize()
        {
            if (_user == null) return;
            if (_model != null && _model.Id != 0)
            {
                _service.RemoveGame(_model.Id);
            }

            _model = _service.GetByUserId(_user.Id);
            LoadViewModel();
            NotifyGameStateChanged();
        }

        public void MakeMove(int row, int column, Action gameFinishedAction)
        {
            if (_model == null || _model.IsFinished) return;

            _model = _service.MakeMove(_model.Id, row, column);
            LoadViewModel();
            NotifyGameStateChanged();
            if (_service.IsGameOver(_model.Id))
            {
                _service.RemoveGame(_model.Id);
                gameFinishedAction?.Invoke();
            }
        }

        private void LoadViewModel()
        {
            Cells.Clear();
            if (_model == null) return;

            for (int row = 0; row < Constants.RowCount; row++)
            {
                for (int column = 0; column < Constants.ColumnCount; column++)
                {
                    Cells.Add(new CellViewModel
                    {
                        Row = row,
                        Column = column,
                        IsLit = _model.IsLit(row, column),
                        IsRelay = Constants.IsRelayCell(row, column),
                    });
                }
            }
        }

        private void NotifyGameStateChanged()
        {
            OnPropertyChanged(nameof(UserName));
            OnPropertyChanged(nameof(MoveCount));
            OnPropertyChanged(nameof(MoveLimit));
            OnPropertyChanged(nameof(IsWon));
            OnPropertyChanged(nameof(IsLost));
            OnPropertyChanged(nameof(StatusText));
        }
    }
}
