using System.Collections.Generic;

namespace TicTacToe.Business.Models
{
    public class GameModel
    {
        public const int Size = 3;

        private readonly CellValue[,] _cells = new CellValue[Size, Size];

        public CellValue this[int row, int column]
        {
            get => _cells[row, column];
            set => _cells[row, column] = value;
        }

        /// <summary>
        /// Чей ход. Крестики всегда ходят первыми; против компьютера человек играет крестиками.
        /// </summary>
        public CellValue CurrentPlayer { get; set; } = CellValue.X;

        public GameMode Mode { get; set; } = GameMode.TwoPlayers;

        public GameResult Result { get; set; } = GameResult.InProgress;

        public bool IsOver => Result != GameResult.InProgress;

        public bool IsVsComputer => Mode != GameMode.TwoPlayers;

        /// <summary>
        /// Клетки выигрышной линии как номера row * Size + column, пусто, если победителя нет.
        /// </summary>
        public List<int> WinningCells { get; } = new List<int>();
    }
}
