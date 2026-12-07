using System;

namespace FifteenGame.Business.Models
{
    public class GameModel
    {
        public const int RowCount = 4;
        public const int ColumnCount = 4;

        private readonly int[,] _grid = new int[RowCount, ColumnCount];

        public int this[int row, int column]
        {
            get => _grid[row, column];
            set => _grid[row, column] = value;
        }

        public static int FreeCellValue => -1;
        public int FreeCellRow { get; set; }
        public int FreeCellColumn { get; set; }
    }
}
