namespace FifteenGame.Business.Models
{
    public class GameModel
    {
        public const int RowCount = 5;
        public const int ColumnCount = 5;
        public const int DarkCellValue = 0;
        public const int LitCellValue = 1;
        public const int MoveLimit = 15;

        private readonly int[,] _cells = new int[RowCount, ColumnCount];

        public int this[int row, int column]
        {
            get { return _cells[row, column]; }
            internal set { _cells[row, column] = value; }
        }

        public int MovesUsed { get; internal set; }

        public bool IsLit(int row, int column)
        {
            return _cells[row, column] == LitCellValue;
        }

        public bool IsWon
        {
            get
            {
                for (int row = 0; row < RowCount; row++)
                {
                    for (int column = 0; column < ColumnCount; column++)
                    {
                        if (_cells[row, column] != DarkCellValue)
                        {
                            return false;
                        }
                    }
                }

                return true;
            }
        }

        public bool IsLost
        {
            get { return MovesUsed >= MoveLimit && !IsWon; }
        }

        public bool IsFinished
        {
            get { return IsWon || IsLost; }
        }

        internal void Toggle(int row, int column)
        {
            _cells[row, column] = IsLit(row, column) ? DarkCellValue : LitCellValue;
        }
    }
}
