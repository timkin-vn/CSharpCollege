using TicTacToe.Business.Models;

namespace TicTacToe.Wpf.ViewModels
{
    public class CellViewModel : ViewModelBase
    {
        private CellValue _value;
        private bool _isWinning;

        public int Row { get; set; }

        public int Column { get; set; }

        public CellValue Value
        {
            get => _value;
            set
            {
                if (SetProperty(ref _value, value))
                {
                    OnPropertyChanged(nameof(Text));
                    OnPropertyChanged(nameof(Foreground));
                }
            }
        }

        public bool IsWinning
        {
            get => _isWinning;
            set
            {
                if (SetProperty(ref _isWinning, value))
                {
                    OnPropertyChanged(nameof(Background));
                }
            }
        }

        public string Text => Value == CellValue.Empty ? "" : Value.ToString();

        public string Foreground => Value == CellValue.X ? "#C0392B" : "#2471A3";

        public string Background => IsWinning ? "#F9E79F" : "#FDFEFE";
    }
}
