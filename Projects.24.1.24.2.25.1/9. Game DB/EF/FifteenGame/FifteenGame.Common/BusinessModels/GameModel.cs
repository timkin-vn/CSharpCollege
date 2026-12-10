using FifteenGame.Common.Definitions;

namespace FifteenGame.Common.BusinessModels
{
    public class GameModel
    {
        private readonly int[,] _cells = new int[Constants.RowCount, Constants.ColumnCount];

        public int Id { get; set; }
        public int UserId { get; set; }
        public int MoveCount { get; set; }
        public int FreeCellRow { get; set; }
        public int FreeCellColumn { get; set; }

        public int this[int row, int column]
        {
            get { return _cells[row, column]; }
            set { _cells[row, column] = value; }
        }

        public bool IsLit(int row, int column)
        {
            return _cells[row, column] == Constants.LitCellValue;
        }

        public bool IsWon
        {
            get
            {
                for (int row = 0; row < Constants.RowCount; row++)
                {
                    for (int column = 0; column < Constants.ColumnCount; column++)
                    {
                        if (_cells[row, column] != Constants.DarkCellValue) return false;
                    }
                }

                return true;
            }
        }

        public bool IsLost { get { return MoveCount >= Constants.MoveLimit && !IsWon; } }
        public bool IsFinished { get { return IsWon || IsLost; } }

        public void Toggle(int row, int column)
        {
            _cells[row, column] = IsLit(row, column) ? Constants.DarkCellValue : Constants.LitCellValue;
        }
    }
}
