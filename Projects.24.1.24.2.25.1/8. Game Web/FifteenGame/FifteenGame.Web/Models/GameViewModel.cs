using FifteenGame.Business.Models;

namespace FifteenGame.Web.Models
{
    public class GameViewModel
    {
        public int RowCount { get { return GameModel.RowCount; } }
        public int ColumnCount { get { return GameModel.ColumnCount; } }
        public CellViewModel[,] Cells { get; set; } = new CellViewModel[GameModel.RowCount, GameModel.ColumnCount];
        public int MovesUsed { get; set; }
        public int MoveLimit { get; set; }
        public bool IsWon { get; set; }
        public bool IsLost { get; set; }
        public bool IsFinished { get { return IsWon || IsLost; } }
    }
}
