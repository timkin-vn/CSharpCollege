using FifteenGame.Business.Models;
using FifteenGame.Business.Services;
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
        private GameService _service = new GameService();

        private GameModel _model = new GameModel();

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public const int MoveLimit = 250;
        private int _picture = new Random().Next(PuzzlePictures.PictureCount);
        private long _deadline;

        public int MoveCount { get; private set; }
        public bool Won => _service.IsGameOver(_model);
        public bool Finished => Won || MoveCount >= MoveLimit || GameClock.IsExpired(_deadline);
        public string Countdown { get; private set; }
        public string Status => (Won ? "Победа!" : MoveCount >= MoveLimit ? "Поражение: лимит ходов исчерпан."
            : GameClock.IsExpired(_deadline) ? "Поражение: время вышло." : "Соберите картинку.")
            + $"  Ходы: {MoveCount}/{MoveLimit}";

        public MainWindowViewModel()
        {
            Initialize();
        }

        public void Initialize()
        {
            do { _service.Shuffle(_model); } while (Won);
            _picture = (_picture + 1) % PuzzlePictures.PictureCount;
            _deadline = GameClock.Start();
            MoveCount = 0;
            UpdateCountdown();
            OnPropertyChanged(nameof(Status));
            LoadViewModel(_model);
        }

        public void UpdateCountdown()
        {
            if (Won || MoveCount >= MoveLimit) return;
            var countdown = GameClock.Format(GameClock.SecondsRemaining(_deadline));
            if (Countdown == countdown) return;
            Countdown = countdown;
            OnPropertyChanged(nameof(Countdown));
            OnPropertyChanged(nameof(Status));
        }

        public void MakeMove(MoveDirection direction, Action gameFinishedAction)
        {
            if (Finished || !_service.MakeMove(_model, direction)) return;
            MoveCount++;
            OnPropertyChanged(nameof(Status));
            LoadViewModel(_model);
            if (Finished)
            {
                gameFinishedAction?.Invoke();
            }
        }

        private void LoadViewModel(GameModel model)
        {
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

                    Cells.Add(new CellViewModel
                    {
                        Row = row,
                        Column = column,
                        Value = model[row, column],
                        Picture = PuzzlePictures.Tile(_picture, model[row, column]),
                        Direction = direction,
                    });
                }
            }
        }
    }
}
