using FifteenGame.Business.Models;
using FifteenGame.Business.Services;
using FifteenGame.Web.Models;
using System.Web.Mvc;

namespace FifteenGame.Web.Controllers
{
    public class GameController : Controller
    {
        private readonly GameService _service = new GameService();

        public ActionResult Index()
        {
            var model = GetGameModel();
            return View(ToViewModel(model));
        }

        public ActionResult NewGame()
        {
            var model = new GameModel();
            _service.Initialize(model);
            SaveGameModel(model);
            return RedirectToAction("Index");
        }

        public ActionResult MakeMove(int row, int column)
        {
            var model = GetGameModel();
            _service.MakeMove(model, row, column);
            SaveGameModel(model);
            return View("Index", ToViewModel(model));
        }

        private GameModel GetGameModel()
        {
            var model = Session["GameModel"] as GameModel;
            if (model == null)
            {
                model = new GameModel();
                _service.Initialize(model);
                SaveGameModel(model);
            }

            return model;
        }

        private void SaveGameModel(GameModel model)
        {
            Session["GameModel"] = model;
        }

        private static GameViewModel ToViewModel(GameModel model)
        {
            var result = new GameViewModel
            {
                MovesUsed = model.MovesUsed,
                MoveLimit = GameModel.MoveLimit,
                IsWon = model.IsWon,
                IsLost = model.IsLost,
            };

            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    result.Cells[row, column] = new CellViewModel
                    {
                        IsLit = model.IsLit(row, column),
                        IsRelay = GameService.IsRelayCell(row, column),
                    };
                }
            }

            return result;
        }
    }
}
