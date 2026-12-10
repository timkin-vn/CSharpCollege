using FifteenGame.Business.Models;
using FifteenGame.Business.Services;
using FifteenGame.Web.Models;
using System;
using System.Web.Mvc;

namespace FifteenGame.Web.Controllers
{
    public class GameController : Controller
    {
        private readonly GameService _service = new GameService();

        // GET: Game
        public ActionResult Index(string difficulty = "classic")
        {
            var model = GetGameModel();
            int steps = difficulty == "easy" ? 12 : difficulty == "medium" ? 45 : 1000;
            _service.Shuffle(model, steps);
            SaveGameModel(model);
            Session["MoveCount"] = 0;
            Session["Difficulty"] = difficulty;

            var vm = ToViewModel(model);
            vm.IsNewGame = true;
            return View(vm);
        }

        public ActionResult MakeMove(string directionText)
        {
            var model = GetGameModel();
            if (Enum.TryParse<MoveDirection>(directionText, out var direction))
            {
                if (_service.MakeMove(model, direction))
                {
                    SaveGameModel(model);
                    int moves = GetMoveCount() + 1;
                    Session["MoveCount"] = moves;

                    if (_service.IsGameOver(model))
                    {
                        ViewBag.IsGameOver = true;
                    }
                }
            }

            return View("Index", ToViewModel(model));
        }

        private GameModel GetGameModel()
        {
            if (Session["GameModel"] == null)
            {
                Session["GameModel"] = new GameModel();
            }

            return (GameModel)Session["GameModel"];
        }

        private void SaveGameModel(GameModel model)
        {
            Session["GameModel"] = model;
        }

        private int GetMoveCount()
        {
            return Session["MoveCount"] is int count ? count : 0;
        }

        private GameViewModel ToViewModel(GameModel model)
        {
            var result = new GameViewModel
            {
                MoveCount = GetMoveCount(),
                Difficulty = Session["Difficulty"] as string ?? "classic",
            };

            int correct = 0;

            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    int val = model[row, column];
                    bool isEmpty = val == GameModel.FreeCellValue;
                    bool isCorrect = !isEmpty && val == row * GameModel.ColumnCount + column + 1;
                    if (isCorrect)
                    {
                        correct++;
                    }

                    result.Cells[row, column] = new CellViewModel
                    {
                        Value = val,
                        Direction = MoveDirection.None,
                        IsEmpty = isEmpty,
                        IsCorrect = isCorrect,
                    };
                }
            }

            result.CorrectCount = correct;

            int bestScore = int.MaxValue;
            CellViewModel bestCell = null;

            void CheckCandidate(int r, int c, MoveDirection dir)
            {
                var cell = result.Cells[r, c];
                cell.Direction = dir;
                int distBefore = Math.Abs(r - cell.TargetRow) + Math.Abs(c - cell.TargetColumn);
                int distAfter = Math.Abs(model.FreeCellRow - cell.TargetRow) + Math.Abs(model.FreeCellColumn - cell.TargetColumn);
                int delta = distAfter - distBefore;
                if (delta < bestScore)
                {
                    bestScore = delta;
                    bestCell = cell;
                }
            }

            if (model.FreeCellColumn > 0)
            {
                CheckCandidate(model.FreeCellRow, model.FreeCellColumn - 1, MoveDirection.Right);
            }

            if (model.FreeCellColumn < GameModel.ColumnCount - 1)
            {
                CheckCandidate(model.FreeCellRow, model.FreeCellColumn + 1, MoveDirection.Left);
            }

            if (model.FreeCellRow > 0)
            {
                CheckCandidate(model.FreeCellRow - 1, model.FreeCellColumn, MoveDirection.Down);
            }

            if (model.FreeCellRow < GameModel.RowCount - 1)
            {
                CheckCandidate(model.FreeCellRow + 1, model.FreeCellColumn, MoveDirection.Up);
            }

            if (bestCell != null)
            {
                bestCell.IsHint = true;
            }

            return result;
        }
    }
}
