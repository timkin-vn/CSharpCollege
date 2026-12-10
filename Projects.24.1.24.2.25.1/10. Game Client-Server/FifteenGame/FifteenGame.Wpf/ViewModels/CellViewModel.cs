namespace FifteenGame.Wpf.ViewModels
{
    public class CellViewModel
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public bool IsLit { get; set; }
        public bool IsRelay { get; set; }
        public string Text { get { return IsLit ? "●" : string.Empty; } }
    }
}
