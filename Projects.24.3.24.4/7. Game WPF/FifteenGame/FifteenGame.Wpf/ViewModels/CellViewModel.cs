using FifteenGame.Business.Models;
using System;
using System.Windows.Media;

namespace FifteenGame.Wpf.ViewModels
{
    public class CellViewModel : ViewModelBase
    {
        public int Value { get; set; }

        public string Text => "";

        public Brush CellColor => Value == 1 ? Brushes.Gold : Brushes.DarkSlateGray;

        public string DisplayText { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public object Direction { get; set; }
    }
}
