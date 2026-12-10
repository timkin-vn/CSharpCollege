using System;
using System.Web.Mvc;
using Game2048.Business;
using Game2048.Web.Models;

namespace Game2048.Web.Controllers
{
    public class GameController : Controller
    {
        private readonly GameService _service = new GameService();
        private const string SessionKey = "game";
        private const string ContinueKey = "continueAfterWin";

        private GameModel Current
        {
            get { return Session[SessionKey] as GameModel; }
            set { Session[SessionKey] = value; }
        }

        private bool ContinueAfterWin
        {
            get { return Session[ContinueKey] is bool flag && flag; }
            set { Session[ContinueKey] = value; }
        }

        public ActionResult Index()
        {
            var game = Current;
            if (game == null)
            {
                game = _service.Initialize();
                Current = game;
                ContinueAfterWin = false;
            }
            return View(BuildViewModel(game));
        }

        public ActionResult New()
        {
            Current = _service.Initialize();
            ContinueAfterWin = false;
            return RedirectToAction("Index");
        }

        public ActionResult Continue()
        {
            ContinueAfterWin = true;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult MakeMove(string directionText)
        {
            var game = Current;
            if (game != null)
            {
                MoveDirection direction;
                if (Enum.TryParse(directionText, true, out direction))
                {
                    if ((ContinueAfterWin || !_service.IsWon(game)) && !_service.IsGameOver(game))
                    {
                        _service.MakeMove(game, direction);
                        Current = game;
                    }
                }
            }
            return RedirectToAction("Index");
        }

        private string SuggestBestMove(GameModel game)
        {
            MoveDirection[] dirs = { MoveDirection.Down, MoveDirection.Left, MoveDirection.Right, MoveDirection.Up };
            string bestDir = null;
            int bestEval = int.MinValue;

            foreach (var dir in dirs)
            {
                var sim = game.Clone();
                int scoreBefore = sim.Score;
                if (!_service.MakeMove(sim, dir))
                    continue;

                int empty = 0;
                for (int r = 0; r < GameModel.Size; r++)
                    for (int c = 0; c < GameModel.Size; c++)
                        if (sim.Field[r, c] == 0) empty++;

                int gain = sim.Score - scoreBefore;
                int eval = empty * 25 + gain;
                if (eval > bestEval)
                {
                    bestEval = eval;
                    bestDir = dir.ToString();
                }
            }

            return bestDir;
        }

        private GameViewModel BuildViewModel(GameModel game)
        {
            int maxTile = 0;
            foreach (var v in game.Field)
                if (v > maxTile) maxTile = v;

            bool isWon = _service.IsWon(game);
            bool isOver = _service.IsGameOver(game);
            bool canContinue = !ContinueAfterWin && isWon && !isOver;

            string status = ContinueAfterWin ? "Бесконечный режим" : "Игра идёт";
            if (!ContinueAfterWin && isWon) status = "Победа! Собрана плитка 2048";
            else if (isOver) status = "Игра окончена — ходов больше нет";

            return new GameViewModel
            {
                Field = game.Field,
                Score = game.Score,
                MoveCount = game.MoveCount,
                MaxTile = maxTile,
                Status = status,
                SuggestedMove = isOver ? null : SuggestBestMove(game),
                IsWon = isWon,
                IsGameOver = isOver,
                CanContinue = canContinue
            };
        }
    }
}
