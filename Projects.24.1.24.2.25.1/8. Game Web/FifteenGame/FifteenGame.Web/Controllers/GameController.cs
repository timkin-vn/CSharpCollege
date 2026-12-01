using FifteenGame.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace FifteenGame.Web.Controllers
{
    public class GameController : Controller
    {
        private static readonly Random _random = new Random();

        private static readonly int[][] WinLines =
        {
            new[] { 0, 1, 2 },
            new[] { 3, 4, 5 },
            new[] { 6, 7, 8 },
            new[] { 0, 3, 6 },
            new[] { 1, 4, 7 },
            new[] { 2, 5, 8 },
            new[] { 0, 4, 8 },
            new[] { 2, 4, 6 }
        };

        public ActionResult Index(int? difficulty, bool botStarts = false, bool resetScore = false)
        {
            var model = GetOrCreateModel();

            if (resetScore)
            {
                model.PlayerWins = 0;
                model.BotWins = 0;
                model.Draws = 0;
            }

            if (difficulty.HasValue)
            {
                model.Difficulty = difficulty.Value;
            }

            StartNewRound(model, botStarts);
            SaveModel(model);

            return View(model);
        }

        public ActionResult SetDifficulty(int difficulty)
        {
            var model = GetOrCreateModel();
            model.Difficulty = difficulty;
            StartNewRound(model, false);
            SaveModel(model);

            return View("Index", model);
        }

        public ActionResult MakeMove(int index)
        {
            var model = GetOrCreateModel();

            if (!model.IsGameOver && index >= 0 && index < 9 && model.Cells[index].IsEmpty)
            {
                model.Cells[index].Symbol = "X";

                if (!CheckGameEnd(model, "X"))
                {
                    int botIndex = ChooseBotMove(model);
                    if (botIndex >= 0)
                    {
                        model.Cells[botIndex].Symbol = "O";
                        if (!CheckGameEnd(model, "O"))
                        {
                            model.StatusMessage = "Ваш ход (X)";
                        }
                    }
                }
            }

            SaveModel(model);
            return View("Index", model);
        }

        private GameViewModel GetOrCreateModel()
        {
            if (Session["TicTacToeModel"] is GameViewModel existing)
            {
                return existing;
            }

            var created = new GameViewModel();
            StartNewRound(created, false);
            Session["TicTacToeModel"] = created;
            return created;
        }

        private void SaveModel(GameViewModel model)
        {
            Session["TicTacToeModel"] = model;
        }

        private void StartNewRound(GameViewModel model, bool botStarts)
        {
            model.Cells = new List<CellViewModel>();
            for (int i = 0; i < 9; i++)
            {
                model.Cells.Add(new CellViewModel { Index = i, Symbol = "", IsWinningCell = false });
            }

            model.IsGameOver = false;

            if (botStarts)
            {
                int botIndex = ChooseBotMove(model);
                if (botIndex >= 0)
                {
                    model.Cells[botIndex].Symbol = "O";
                }
            }

            model.StatusMessage = "Ваш ход (X)";
        }

        private bool CheckGameEnd(GameViewModel model, string lastSymbol)
        {
            string[] board = model.Cells.Select(c => c.Symbol).ToArray();

            foreach (var line in WinLines)
            {
                int a = line[0], b = line[1], c = line[2];
                if (!string.IsNullOrEmpty(board[a]) && board[a] == board[b] && board[a] == board[c])
                {
                    model.IsGameOver = true;
                    model.Cells[a].IsWinningCell = true;
                    model.Cells[b].IsWinningCell = true;
                    model.Cells[c].IsWinningCell = true;

                    if (lastSymbol == "X")
                    {
                        model.PlayerWins++;
                        model.StatusMessage = "Вы победили!";
                    }
                    else
                    {
                        model.BotWins++;
                        model.StatusMessage = "Бот победил!";
                    }
                    return true;
                }
            }

            if (board.All(s => !string.IsNullOrEmpty(s)))
            {
                model.IsGameOver = true;
                model.Draws++;
                model.StatusMessage = "Ничья!";
                return true;
            }

            return false;
        }

        private int ChooseBotMove(GameViewModel model)
        {
            string[] board = model.Cells.Select(c => c.Symbol).ToArray();
            var empty = Enumerable.Range(0, 9).Where(i => string.IsNullOrEmpty(board[i])).ToList();
            if (!empty.Any()) return -1;

            // 0 = Легко
            if (model.Difficulty == 0 && _random.NextDouble() < 0.75)
            {
                return empty[_random.Next(empty.Count)];
            }

            // 1 = Сложно
            if (model.Difficulty == 1)
            {
                foreach (int i in empty)
                {
                    board[i] = "O";
                    bool win = EvaluateWinner(board) == "O";
                    board[i] = "";
                    if (win) return i;
                }

                foreach (int i in empty)
                {
                    board[i] = "X";
                    bool block = EvaluateWinner(board) == "X";
                    board[i] = "";
                    if (block) return i;
                }

                if (empty.Contains(4) && _random.NextDouble() < 0.7)
                    return 4;

                return empty[_random.Next(empty.Count)];
            }

            // 2 = Невозможно (Minimax)
            if (empty.Count == 9)
            {
                int[] starts = { 0, 2, 4, 6, 8 };
                return starts[_random.Next(starts.Length)];
            }

            int bestScore = int.MinValue;
            int bestMove = empty[0];

            foreach (int i in empty)
            {
                board[i] = "O";
                int score = Minimax(board, 0, false);
                board[i] = "";

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = i;
                }
            }

            return bestMove;
        }

        private int Minimax(string[] board, int depth, bool isMaximizing)
        {
            string winner = EvaluateWinner(board);
            if (winner == "O") return 10 - depth;
            if (winner == "X") return depth - 10;
            if (board.All(s => !string.IsNullOrEmpty(s))) return 0;

            if (isMaximizing)
            {
                int best = int.MinValue;
                for (int i = 0; i < 9; i++)
                {
                    if (string.IsNullOrEmpty(board[i]))
                    {
                        board[i] = "O";
                        best = Math.Max(best, Minimax(board, depth + 1, false));
                        board[i] = "";
                    }
                }
                return best;
            }
            else
            {
                int best = int.MaxValue;
                for (int i = 0; i < 9; i++)
                {
                    if (string.IsNullOrEmpty(board[i]))
                    {
                        board[i] = "X";
                        best = Math.Min(best, Minimax(board, depth + 1, true));
                        board[i] = "";
                    }
                }
                return best;
            }
        }

        private string EvaluateWinner(string[] board)
        {
            foreach (var line in WinLines)
            {
                int a = line[0], b = line[1], c = line[2];
                if (!string.IsNullOrEmpty(board[a]) && board[a] == board[b] && board[a] == board[c])
                {
                    return board[a];
                }
            }
            return null;
        }
    }
}
