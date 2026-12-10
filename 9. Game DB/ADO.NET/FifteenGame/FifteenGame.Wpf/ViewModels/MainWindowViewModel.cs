using FifteenGame.Business.Services;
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
        private readonly GameService _service = (GameService)NinjectKernel.Instance.Get<IGameService>();

        private GameModel _model = new GameModel();

        private UserModel _user;

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public string UserName => _user?.Name ?? "<нет>";

        public int MoveCount => _model?.MoveCount ?? 0;

        public string Status { get; private set; } = "Войдите, чтобы открыть игру.";

        public bool CanPlay => _user != null;

        public string Countdown { get; private set; } = "--:--";

        private bool _finished;

        public sealed class SavedGame
        {
            internal GameModel Model { get; set; }
            public string Summary { get; set; }
        }

        public IEnumerable<SavedGame> GetHistory()
        {
            if (_user == null) return Enumerable.Empty<SavedGame>();
            return _service.GetHistory(_user.Id).Select(game => new SavedGame
            {
                Model = game,
                Summary = $"Игра №{game.Id} · {Describe(game)} · {game.MoveCount}/250",
            }).ToList();
        }

        public void Restore(SavedGame game)
        {
            if (game == null || game.Model.UserId != _user?.Id) return;
            ShowGame(_service.GetByGameId(game.Model.Id));
        }

        private static string Describe(GameModel game)
        {
            bool won = true;
            for (var row = 0; row < Constants.RowCount; row++)
            for (var column = 0; column < Constants.ColumnCount; column++)
            {
                var expected = row * Constants.ColumnCount + column + 1;
                if (expected == Constants.RowCount * Constants.ColumnCount) expected = Constants.FreeCellValue;
                if (game[row, column] != expected) won = false;
            }
            return won ? "Победа!" : game.MoveCount >= 250 ? "Поражение: лимит ходов исчерпан."
                : GameClock.IsExpired(game.DeadlineUnixMilliseconds) ? "Поражение: время вышло." : "Игра продолжается.";
        }

        private void ShowGame(GameModel game)
        {
            if (game == null) return;
            _model = game;
            Status = Describe(game);
            _finished = Status != "Игра продолжается.";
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
            if (_user != null) ShowGame(_service.NewGame(_user.Id));
        }

        public void MakeMove(MoveDirection direction, Action gameFinishedAction)
        {
            UpdateCountdown();
            if (_user == null || _finished || direction == MoveDirection.None) return;
            ShowGame(_service.MakeMove(_model.Id, direction));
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
