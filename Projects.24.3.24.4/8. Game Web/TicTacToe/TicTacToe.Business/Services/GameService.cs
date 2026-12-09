using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TicTacToe.Business.Models;

namespace TicTacToe.Business.Services
{
    /// <summary>
    /// Правила игры: ходы, проверка победы, ходы компьютера.
    /// </summary>
    public class GameService
    {
        private const int CellCount = GameModel.Size * GameModel.Size;

        /// <summary>
        /// Все выигрышные линии: 3 строки, 3 столбца и 2 диагонали (номер клетки = row * 3 + column).
        /// </summary>
        private static readonly int[][] Lines =
        {
            new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 },
            new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 },
            new[] { 0, 4, 8 }, new[] { 2, 4, 6 },
        };

        private readonly Random _random = new Random();

        public void Initialize(GameModel model, GameMode mode)
        {
            for (int row = 0; row < GameModel.Size; row++)
            {
                for (int column = 0; column < GameModel.Size; column++)
                {
                    model[row, column] = CellValue.Empty;
                }
            }

            model.Mode = mode;
            model.CurrentPlayer = CellValue.X;
            model.Result = GameResult.InProgress;
            model.WinningCells.Clear();
        }

        /// <summary>
        /// Ход текущего игрока. Против компьютера сразу после хода человека ходит компьютер.
        /// Возвращает false, если ход невозможен: игра окончена или клетка занята.
        /// </summary>
        public bool MakeMove(GameModel model, int row, int column)
        {
            if (model.IsOver || row < 0 || row >= GameModel.Size || column < 0 || column >= GameModel.Size)
            {
                return false;
            }

            if (model[row, column] != CellValue.Empty)
            {
                return false;
            }

            PlaceAndSwitchPlayer(model, row * GameModel.Size + column);

            if (model.IsVsComputer && !model.IsOver && model.CurrentPlayer == CellValue.O)
            {
                MakeComputerMove(model);
            }

            return true;
        }

        public void MakeComputerMove(GameModel model)
        {
            if (model.IsOver)
            {
                return;
            }

            var board = ToArray(model);
            int cell = model.Mode == GameMode.ComputerHard
                ? FindBestMove(board, model.CurrentPlayer)
                : FindEasyMove(board, model.CurrentPlayer);

            PlaceAndSwitchPlayer(model, cell);
        }

        /// <summary>
        /// Пересчитывает результат и выигрышную линию по клеткам поля.
        /// </summary>
        public void UpdateResult(GameModel model)
        {
            model.WinningCells.Clear();
            var board = ToArray(model);

            var winner = GetWinner(board, out var line);
            if (winner != CellValue.Empty)
            {
                model.Result = winner == CellValue.X ? GameResult.XWins : GameResult.OWins;
                model.WinningCells.AddRange(line);
            }
            else if (board.All(c => c != CellValue.Empty))
            {
                model.Result = GameResult.Draw;
            }
            else
            {
                model.Result = GameResult.InProgress;
            }
        }

        /// <summary>
        /// Поле строкой из 9 символов по строкам: X, O или '-' для пустой клетки. Так поле хранится в сессии и в базе.
        /// </summary>
        public static string ToBoardString(GameModel model)
        {
            var builder = new StringBuilder(CellCount);
            foreach (var cell in ToArray(model))
            {
                builder.Append(cell == CellValue.X ? 'X' : cell == CellValue.O ? 'O' : '-');
            }

            return builder.ToString();
        }

        public static void LoadBoardString(GameModel model, string board)
        {
            if (board == null || board.Length != CellCount)
            {
                throw new ArgumentException("Поле должно состоять из 9 символов", nameof(board));
            }

            for (int i = 0; i < CellCount; i++)
            {
                var c = char.ToUpperInvariant(board[i]);
                model[i / GameModel.Size, i % GameModel.Size] = c == 'X' ? CellValue.X : c == 'O' ? CellValue.O : CellValue.Empty;
            }
        }

        public static CellValue Opponent(CellValue player) => player == CellValue.X ? CellValue.O : CellValue.X;

        private void PlaceAndSwitchPlayer(GameModel model, int cell)
        {
            model[cell / GameModel.Size, cell % GameModel.Size] = model.CurrentPlayer;
            UpdateResult(model);
            if (!model.IsOver)
            {
                model.CurrentPlayer = Opponent(model.CurrentPlayer);
            }
        }

        private int FindEasyMove(CellValue[] board, CellValue player)
        {
            // Сначала выиграть, потом помешать сопернику, иначе случайная свободная клетка
            int win = FindWinningCell(board, player);
            if (win >= 0)
            {
                return win;
            }

            int block = FindWinningCell(board, Opponent(player));
            if (block >= 0)
            {
                return block;
            }

            var free = FreeCells(board).ToList();
            return free[_random.Next(free.Count)];
        }

        private int FindBestMove(CellValue[] board, CellValue player)
        {
            // Минимакс: перебираем все продолжения. Среди одинаково хороших ходов выбираем случайный,
            // чтобы компьютер не играл всегда одну и ту же партию
            int bestScore = int.MinValue;
            var bestCells = new List<int>();

            foreach (int cell in FreeCells(board).ToList())
            {
                board[cell] = player;
                int score = -Minimax(board, Opponent(player), 1);
                board[cell] = CellValue.Empty;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestCells.Clear();
                }

                if (score == bestScore)
                {
                    bestCells.Add(cell);
                }
            }

            return bestCells[_random.Next(bestCells.Count)];
        }

        /// <summary>
        /// Оценка позиции для игрока, который сейчас ходит: больше — лучше. Быстрая победа ценится выше долгой.
        /// </summary>
        private static int Minimax(CellValue[] board, CellValue player, int depth)
        {
            var winner = GetWinner(board, out _);
            if (winner != CellValue.Empty)
            {
                // Последним ходил соперник, значит, выиграл он
                return winner == player ? 10 - depth : depth - 10;
            }

            if (board.All(c => c != CellValue.Empty))
            {
                return 0;
            }

            int best = int.MinValue;
            for (int cell = 0; cell < CellCount; cell++)
            {
                if (board[cell] != CellValue.Empty)
                {
                    continue;
                }

                board[cell] = player;
                best = Math.Max(best, -Minimax(board, Opponent(player), depth + 1));
                board[cell] = CellValue.Empty;
            }

            return best;
        }

        private static int FindWinningCell(CellValue[] board, CellValue player)
        {
            foreach (var line in Lines)
            {
                int own = line.Count(c => board[c] == player);
                int empty = line.Count(c => board[c] == CellValue.Empty);
                if (own == 2 && empty == 1)
                {
                    return line.First(c => board[c] == CellValue.Empty);
                }
            }

            return -1;
        }

        private static CellValue GetWinner(CellValue[] board, out int[] winningLine)
        {
            foreach (var line in Lines)
            {
                var first = board[line[0]];
                if (first != CellValue.Empty && board[line[1]] == first && board[line[2]] == first)
                {
                    winningLine = line;
                    return first;
                }
            }

            winningLine = null;
            return CellValue.Empty;
        }

        private static IEnumerable<int> FreeCells(CellValue[] board) =>
            Enumerable.Range(0, CellCount).Where(c => board[c] == CellValue.Empty);

        private static CellValue[] ToArray(GameModel model)
        {
            var board = new CellValue[CellCount];
            for (int i = 0; i < CellCount; i++)
            {
                board[i] = model[i / GameModel.Size, i % GameModel.Size];
            }

            return board;
        }
    }
}
