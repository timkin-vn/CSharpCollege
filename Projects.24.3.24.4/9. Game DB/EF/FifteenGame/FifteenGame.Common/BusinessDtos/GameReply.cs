using FifteenGame.Common.Definitions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifteenGame.Common.BusinessDtos
{
    public class GameReply
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int Money { get; set; }

        public int MoveCount { get; set; }

        // Keep the existing fields so clients using the earlier reply contract
        // are not broken. The current client/server contract additionally sends
        // the complete game state as two-dimensional arrays.
        public int FreeCellRow { get; set; }

        public int FreeCellColumn { get; set; }

        public int[] Cells { get; set; }

        public int[,] PeopleCount { get; set; } = new int[Constants.RowCount, Constants.ColumnCount];

        public bool[,] HasShop { get; set; } = new bool[Constants.RowCount, Constants.ColumnCount];

        public bool[,] IsVeggie { get; set; } = new bool[Constants.RowCount, Constants.ColumnCount];

        public bool[,] IsRevealed { get; set; } = new bool[Constants.RowCount, Constants.ColumnCount];
    }
}
