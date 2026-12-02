namespace FifteenGame.Web.Models
{
    public class CellViewModel
    {
        public int Index { get; set; }
        public string Symbol { get; set; } = "";
        public bool IsWinningCell { get; set; }
        public bool IsEmpty => string.IsNullOrEmpty(Symbol);
    }
}
