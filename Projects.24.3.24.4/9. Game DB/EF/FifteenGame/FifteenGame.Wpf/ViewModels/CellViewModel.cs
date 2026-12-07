using FifteenGame.Common.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FifteenGame.Wpf.ViewModels
{
    public class CellViewModel : ViewModelBase
    {
        public int Value { get; set; }

        public string Text => "";

        public Brush CellColor => Value > 100 ? Brushes.Gold : Brushes.DarkSlateGray;

        public int Row { get; set; }

        public int Column { get; set; }

        public MoveDirection Direction { get; set; }
    }
}
