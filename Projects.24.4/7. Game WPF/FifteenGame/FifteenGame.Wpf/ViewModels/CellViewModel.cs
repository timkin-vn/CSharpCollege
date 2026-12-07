using FifteenGame.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifteenGame.Wpf.ViewModels
{
    public class CellViewModel : ViewModelBase
    {
        public int Value { get; set; }

        public string Text => Value > 100 ? (Value - 100).ToString() : Value < 0 ? (-Value).ToString() : string.Empty;

        public int Row { get; set; }

        public int Column { get; set; }

        public MoveDirection Direction { get; set; }
    }
}
