using Microsoft.AspNetCore.Mvc;
using TicTacToe.Business.Models;
using TicTacToe.Business.Services;
using TicTacToe.Web.Infrastructure;
using TicTacToe.Web.Models;

namespace TicTacToe.Web.Controllers
{
    public class GameController : Controller
    {
        private readonly GameService _service = new GameService();
        private readonly GameSessionStore _store;

        public GameController()
        {
            _store = new GameSessionStore(_service);
        }

        public IActionResult Index()
        {
            var model = _store.Load(HttpContext.Session);
            _store.Save(HttpContext.Session, model);
            return View(ToViewModel(model));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Move(int row, int column)
        {
            var model = _store.Load(HttpContext.Session);
            if (_service.MakeMove(model, row, column))
            {
                _store.Save(HttpContext.Session, model);
                if (model.IsOver)
                {
                    _store.AddResult(HttpContext.Session, model.Result);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult New(GameMode mode)
        {
            var model = new GameModel();
            _service.Initialize(model, mode);
            _store.Save(HttpContext.Session, model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetScore()
        {
            _store.ResetScore(HttpContext.Session);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Error() => Content("Что-то пошло не так. Вернитесь на главную страницу.");

        private GameViewModel ToViewModel(GameModel model)
        {
            var cells = new CellViewModel[GameModel.Size * GameModel.Size];
            for (int i = 0; i < cells.Length; i++)
            {
                int row = i / GameModel.Size;
                int column = i % GameModel.Size;
                cells[i] = new CellViewModel
                {
                    Row = row,
                    Column = column,
                    Value = model[row, column],
                    IsWinning = model.WinningCells.Contains(i),
                    CanMove = !model.IsOver && model[row, column] == CellValue.Empty,
                };
            }

            var score = _store.LoadScore(HttpContext.Session);
            return new GameViewModel
            {
                Cells = cells,
                Status = GetStatusText(model),
                IsOver = model.IsOver,
                Mode = model.Mode,
                OPlayerName = model.IsVsComputer ? "Компьютер (O)" : "Нолики (O)",
                XWins = score.XWins,
                OWins = score.OWins,
                Draws = score.Draws,
            };
        }

        private static string GetStatusText(GameModel model)
        {
            switch (model.Result)
            {
                case GameResult.XWins:
                    return model.IsVsComputer ? "Вы победили!" : "Победили крестики!";
                case GameResult.OWins:
                    return model.IsVsComputer ? "Победил компьютер" : "Победили нолики!";
                case GameResult.Draw:
                    return "Ничья";
                default:
                    return model.CurrentPlayer == CellValue.X ? "Ходят крестики (X)" : "Ходят нолики (O)";
            }
        }
    }
}
