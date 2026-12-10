using FifteenGame.Common.BusinessModels;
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

        public bool IsHint { get; set; }

        public Brush Background { get; set; }

        public Brush BorderBrush { get; set; }

        public Brush Foreground { get; set; }

        public double BorderThickness => IsHint ? 4.5 : 2.5;
    }
}
