using FifteenGame.Business.Models;

namespace FifteenGame.Web.Models
{
    public class CellViewModel
    {
        public int Value { get; set; }

        public int Row { get; set; }

        public int Column { get; set; }

        public MoveDirection Direction { get; set; }

        public string DirectionText => Direction.ToString();

        public bool IsEmpty => Value == 0;

        public bool IsVisible => Value < 0 || Value >= 100;

        public string Text => IsVisible
            ? (Value >= 100 ? (Value - 100).ToString() : (-Value).ToString())
            : "?";
    }
}