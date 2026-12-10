using FifteenGame.Business.Models;

namespace FifteenGame.Web.Models
{
    public class CellViewModel
    {
        public int Value { get; set; }

        public string Text => Value.ToString();

        public MoveDirection Direction { get; set; }

        public string DirectionText => Direction.ToString();

        public bool IsEmpty { get; set; }

        public bool IsCorrect { get; set; }

        public bool IsHint { get; set; }

        public int TargetRow => (Value - 1) / GameModel.ColumnCount;

        public int TargetColumn => (Value - 1) % GameModel.ColumnCount;
    }
}
