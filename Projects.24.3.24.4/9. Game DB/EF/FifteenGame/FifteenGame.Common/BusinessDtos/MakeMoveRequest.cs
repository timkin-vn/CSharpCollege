using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifteenGame.Common.BusinessDtos
{
    public class MakeMoveRequest
    {
        public int GameId { get; set; }

        // Coordinates sent by FifteenGame.BusinessProxy when a player selects a cell.
        public int Row { get; set; }

        public int Column { get; set; }

        // Kept for compatibility with the earlier request contract.
        public string Direction { get; set; }
    }
}
