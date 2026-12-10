using FifteenGame.Business.Models;
using System.Windows.Media;

namespace FifteenGame.Wpf.ViewModels
{
    public class CellViewModel : ViewModelBase
    {
        public int Value { get; set; }

        public string Text => Value.ToString();

        public int Row { get; set; }

        public int Column { get; set; }

        public MoveDirection Direction { get; set; }

        public bool IsInCorrectPosition => Value == Row * GameModel.ColumnCount + Column + 1;

        public Brush Background { get; set; }

        public Brush BorderBrush { get; set; }

        public Brush Foreground { get; set; }

        public double CornerRadius { get; set; }
    }
}
