namespace FifteenGame.Wpf.ViewModels
{
    public class CellViewModel : ViewModelBase
    {
        private string _symbol = "";
        private bool _isWinningCell;

        public int Index { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }

        public string Symbol
        {
            get => _symbol;
            set
            {
                _symbol = value;
                OnPropertyChanged(nameof(Symbol));
                OnPropertyChanged(nameof(SymbolColor));
                OnPropertyChanged(nameof(IsEmpty));
            }
        }

        public bool IsWinningCell
        {
            get => _isWinningCell;
            set
            {
                _isWinningCell = value;
                OnPropertyChanged(nameof(IsWinningCell));
                OnPropertyChanged(nameof(CellBackground));
                OnPropertyChanged(nameof(CellBorder));
            }
        }

        public bool IsEmpty => string.IsNullOrEmpty(Symbol);

        public string SymbolColor => Symbol == "X" ? "#38BDF8" : "#F43F5E";

        public string CellBackground => IsWinningCell ? "#064E3B" : "#1E293B";

        public string CellBorder => IsWinningCell ? "#10B981" : "#334155";
    }
}
