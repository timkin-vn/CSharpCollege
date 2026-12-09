using TicTacToe.Business.Models;

namespace TicTacToe.Common.Dtos
{
    /// <summary>
    /// Партия, как она хранится в базе и передаётся между клиентом и сервером.
    /// </summary>
    public class GameDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        /// <summary>
        /// 9 символов по строкам: X, O или '-' для пустой клетки.
        /// </summary>
        public string Board { get; set; } = "---------";

        public CellValue CurrentPlayer { get; set; } = CellValue.X;

        public GameMode Mode { get; set; }

        public GameResult Result { get; set; }

        /// <summary>
        /// Клетки выигрышной линии (row * 3 + column). В базе не хранятся, вычисляются по полю.
        /// </summary>
        public int[] WinningCells { get; set; } = new int[0];
    }
}
