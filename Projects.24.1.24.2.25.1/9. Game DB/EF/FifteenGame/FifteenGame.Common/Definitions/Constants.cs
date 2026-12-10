using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifteenGame.Common.Definitions
{
    public static class Constants
    {
        public const int RowCount = 5;

        public const int ColumnCount = 5;

        public const int DarkCellValue = 0;

        public const int LitCellValue = 1;

        public const int MoveLimit = 15;

        public const int FreeCellValue = -1;

        public static bool IsRelayCell(int row, int column)
        {
            return (row == 1 || row == 3) && (column == 1 || column == 3);
        }
    }
}
