using FifteenGame.BusinessProxy.Services;
using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Infrastucture;
using Ninject;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifteenGame.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private IGameService _service = NinjectKernel.Instance.Get<IGameService>();

        private GameModel _model = new GameModel();

        private UserModel _user;

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public string UserName => _user?.Name ?? "<нет>";

        public int MoveCount => _model?.MoveCount ?? 0;
        public bool CanPlay => _user != null;
        public string Status { get; private set; } = "Войдите, чтобы открыть игру.";
        private bool _finished;
        public string Countdown { get; private set; } = "--:--";

        public void RefreshGame()
        {
            if (_model.Id > 0) ShowGame(_service.GetByGameId(_model.Id));
        }

        private void ShowGame(GameModel game)
        {
            if (game == null) throw new InvalidOperationException("Сервер не вернул состояние игры.");
            _model = game;
            bool won = true;
            for (var row = 0; row < Constants.RowCount; row++)
            for (var column = 0; column < Constants.ColumnCount; column++)
            {
                var expected = row * Constants.ColumnCount + column + 1;
                if (expected == Constants.RowCount * Constants.ColumnCount) expected = Constants.FreeCellValue;
                if (game[row, column] != expected) won = false;
            }
            var expired = GameClock.IsExpired(game.DeadlineUnixMilliseconds);
            _finished = won || game.MoveCount >= 250 || expired;
            Status = won ? "Победа!" : game.MoveCount >= 250 ? "Поражение: лимит ходов исчерпан."
                : expired ? "Поражение: время вышло." : "Соберите картинку.";
            Countdown = game.DeadlineUnixMilliseconds.HasValue ? GameClock.Format(GameClock.SecondsRemaining(game.DeadlineUnixMilliseconds)) : "--:--";
            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(Countdown));
            LoadViewModel(game);
        }

        public void UpdateCountdown()
        {
            if (_finished || !_model.DeadlineUnixMilliseconds.HasValue) return;
            var seconds = GameClock.SecondsRemaining(_model.DeadlineUnixMilliseconds);
            var countdown = GameClock.Format(seconds);
            if (Countdown == countdown) return;
            Countdown = countdown;
            OnPropertyChanged(nameof(Countdown));
            if (seconds == 0)
            {
                _finished = true;
                Status = "Поражение: время вышло.";
                OnPropertyChanged(nameof(Status));
            }
        }

        public MainWindowViewModel()
        {
            _model = new GameModel();
            LoadViewModel(_model);
        }

        public void CommitUser(UserModel userModel)
        {
            ShowGame(_service.GetByUserId(userModel.Id));
            _user = userModel;
            OnPropertyChanged(nameof(UserName));
            OnPropertyChanged(nameof(CanPlay));
        }

        public void Initialize()
        {
            if (_user != null) ShowGame(((GameServiceProxy)_service).NewGame(_user.Id));
        }

        public void MakeMove(MoveDirection direction, Action gameFinishedAction)
        {
            UpdateCountdown();
            if (_user == null || _finished || direction == MoveDirection.None) return;
            ShowGame(((GameServiceProxy)_service).MakeMove(_model.Id, direction, _model.MoveCount));
            if (_finished) gameFinishedAction?.Invoke();
        }

        private void LoadViewModel(GameModel model)
        {
            Cells.Clear();
            if (model.Id == 0) return;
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

                    Cells.Add(new CellViewModel
                    {
                        Row = row,
                        Column = column,
                        Value = model[row, column],
                        Picture = PuzzlePictures.Tile(model.Id, model[row, column]),
                        Direction = direction,
                    });
                }
            }

            OnPropertyChanged(nameof(MoveCount));
        }
    }
}
