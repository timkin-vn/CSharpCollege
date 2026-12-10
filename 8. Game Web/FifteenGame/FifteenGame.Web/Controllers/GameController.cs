using FifteenGame.Business.Models;
using FifteenGame.Business.Services;
using FifteenGame.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FifteenGame.Web.Controllers
{
    public class GameController : Controller
    {
        private readonly GameService _service = new GameService();

        private const int MoveLimit = 250;
        private static readonly int[] ImageNumbers = { 1, 3, 4, 5, 7 };

        private int MoveCount => (int?)Session["GameMoveCount"] ?? 0;
        private long? Deadline => (long?)Session["GameDeadline"];

        public ActionResult Index()
        {
            var model = Session["GameModel"] as GameModel ?? StartGame();
            var won = _service.IsGameOver(model);
            if (!Deadline.HasValue && !won && MoveCount < MoveLimit) Session["GameDeadline"] = GameClock.Start();
            var expired = GameClock.IsExpired(Deadline);
            ViewBag.Finished = won || MoveCount >= MoveLimit || expired;
            ViewBag.Status = won ? "You won!" : MoveCount >= MoveLimit ? "You lost. Move limit reached."
                : expired ? "You lost. Time is up." : "Put the picture back together.";
            ViewBag.SecondsRemaining = GameClock.SecondsRemaining(Deadline);
            ViewBag.Countdown = GameClock.Format((int)ViewBag.SecondsRemaining);
            ViewBag.PictureNumber = ImageNumbers[(int?)Session["GamePicture"] ?? 0];
            ViewBag.MoveCount = MoveCount;
            ViewBag.MoveLimit = MoveLimit;
            ViewBag.Round = Session["GameRound"];
            return View(ToViewModel(model));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewGame()
        {
            StartGame();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MakeMove(string directionText, int? moveCount, string round)
        {
            var model = Session["GameModel"] as GameModel;
            MoveDirection direction;
            if (model != null && moveCount == MoveCount && round == (string)Session["GameRound"]
                && MoveCount < MoveLimit && Deadline.HasValue && !GameClock.IsExpired(Deadline)
                && !_service.IsGameOver(model)
                && Enum.TryParse(directionText, out direction) && _service.MakeMove(model, direction))
            {
                Session["GameModel"] = model;
                Session["GameMoveCount"] = MoveCount + 1;
            }
            return RedirectToAction("Index");
        }

        private GameModel StartGame()
        {
            var model = new GameModel();
            do { _service.Shuffle(model); } while (_service.IsGameOver(model));
            Session["GameModel"] = model;
            Session["GameMoveCount"] = 0;
            Session["GameDeadline"] = GameClock.Start();
            var previousPicture = (int?)Session["GamePicture"];
            Session["GamePicture"] = previousPicture.HasValue
                ? (previousPicture.Value + 1) % ImageNumbers.Length : new Random().Next(ImageNumbers.Length);
            Session["GameRound"] = Guid.NewGuid().ToString("N");
            return model;
        }

        private GameViewModel ToViewModel(GameModel model)
        {
            var result = new GameViewModel();

            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    result.Cells[row, column] = new CellViewModel
                    {
                        Value = model[row, column],
                        Direction = MoveDirection.None,
                        IsEmpty = model[row, column] == GameModel.FreeCellValue,
                    };
                }
            }

            if (model.FreeCellColumn > 0)
            {
                result.Cells[model.FreeCellRow, model.FreeCellColumn - 1].Direction = MoveDirection.Right;
            }

            if (model.FreeCellColumn < GameModel.ColumnCount - 1)
            {
                result.Cells[model.FreeCellRow, model.FreeCellColumn + 1].Direction = MoveDirection.Left;
            }

            if (model.FreeCellRow > 0)
            {
                result.Cells[model.FreeCellRow - 1, model.FreeCellColumn].Direction = MoveDirection.Down;
            }

            if (model.FreeCellRow < GameModel.RowCount - 1)
            {
                result.Cells[model.FreeCellRow + 1, model.FreeCellColumn].Direction = MoveDirection.Up;
            }

            return result;
        }
    }
}
