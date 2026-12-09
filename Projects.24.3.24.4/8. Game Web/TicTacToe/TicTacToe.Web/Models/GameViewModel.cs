using TicTacToe.Business.Models;

namespace TicTacToe.Web.Models
{
    public class CellViewModel
    {
        public int Row { get; set; }

        public int Column { get; set; }

        public CellValue Value { get; set; }

        public bool IsWinning { get; set; }

        public bool CanMove { get; set; }

        public string Text => Value == CellValue.Empty ? "" : Value.ToString();

        public string CssClass => (Value == CellValue.X ? "x" : Value == CellValue.O ? "o" : "empty") + (IsWinning ? " win" : "");
    }

    public class GameViewModel
    {
        public CellViewModel[] Cells { get; set; }

        public string Status { get; set; }

        public bool IsOver { get; set; }

        public GameMode Mode { get; set; }

        public string OPlayerName { get; set; }

        public int XWins { get; set; }

        public int OWins { get; set; }

        public int Draws { get; set; }

        public static (GameMode Mode, string Name)[] Modes { get; } =
        {
            (GameMode.TwoPlayers, "Два игрока"),
            (GameMode.ComputerEasy, "Компьютер (лёгкий)"),
            (GameMode.ComputerHard, "Компьютер (сложный)"),
        };
    }
}
