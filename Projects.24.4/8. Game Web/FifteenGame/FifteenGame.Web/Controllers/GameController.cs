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

        // GET: Game
        public ActionResult Index()
        {
            var model = new GameModel();
            _service.Initialize(model);
            SaveGameModel(model);

            return View(ToViewModel(model));
        }

        public ActionResult MakeMove(string directionText)
        {
            var model = GetGameModel();
            if (model == null)
            {
                return RedirectToAction("Index");
            }

            if (Enum.TryParse<MoveDirection>(directionText, out var direction))
            {
                _service.MakeMove(model, direction);
                SaveGameModel(model);

                if (_service.IsGameOver(model))
                {
                    ViewBag.IsGameOver = true;
                }
            }

            return View("Index", ToViewModel(model));
        }

        private GameModel GetGameModel()
        {
            return (GameModel)Session["GameModel"];
        }

        private void SaveGameModel(GameModel model)
        {
            Session["GameModel"] = model;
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
                        Direction = (MoveDirection)(row * GameModel.ColumnCount + column + 1),
                    };
                }
            }

            return result;
        }
    }
}
