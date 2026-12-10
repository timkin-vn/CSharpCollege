namespace FifteenGame.Web.Models
{
    public class CellViewModel
    {
        public bool IsLit { get; set; }
        public bool IsRelay { get; set; }
        public string Text { get { return IsLit ? "●" : "\u00A0"; } }
    }
}
