using LightsOutGame.Business.Models;
using LightsOutGame.Business.Services;
using LightsOutGame.Web.Infrastructure;
using LightsOutGame.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LightsOutGame.Web.Controllers;

public class GameController(GameService gameService, SessionGameStore store) : Controller
{
    [HttpGet]
    public IActionResult Index(bool hint = false)
    {
        var game = store.LoadGame();
        if (game == null)
        {
            game = gameService.NewGame(GameViewModel.BoardSize, Difficulty.Normal);
            store.SaveGame(game);
        }

        return View(ToViewModel(game, hint ? gameService.GetHint(game) : null));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult New(Difficulty difficulty)
    {
        store.SaveGame(gameService.NewGame(GameViewModel.BoardSize, difficulty));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Press(string cell)
    {
        // кнопка лампочки передаёт "строка,столбец"
        var parts = (cell ?? string.Empty).Split(',');
        var game = store.LoadGame();
        if (game == null || parts.Length != 2 ||
            !int.TryParse(parts[0], out var row) || !int.TryParse(parts[1], out var column))
        {
            return RedirectToAction(nameof(Index));
        }

        if (gameService.Press(game, new CellPosition(row, column)))
        {
            var seconds = (int)(game.FinishedAt!.Value - game.StartedAt).TotalSeconds;
            store.AddRecord(new RecordModel(game.Size, game.Difficulty, game.MoveCount, seconds, game.FinishedAt.Value));
        }

        store.SaveGame(game);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Undo()
    {
        var game = store.LoadGame();
        if (game != null && gameService.Undo(game))
        {
            store.SaveGame(game);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Hint() => RedirectToAction(nameof(Index), new { hint = true });

    public IActionResult Error() => Problem("Что-то пошло не так. Начните новую игру.");

    private GameViewModel ToViewModel(GameModel game, CellPosition? hint)
    {
        var lights = new bool[game.Size][];
        for (var row = 0; row < game.Size; row++)
        {
            lights[row] = new bool[game.Size];
            for (var column = 0; column < game.Size; column++)
            {
                lights[row][column] = game[row, column];
            }
        }

        var elapsed = (game.FinishedAt ?? DateTime.Now) - game.StartedAt;

        return new GameViewModel
        {
            Size = game.Size,
            Difficulty = game.Difficulty,
            Lights = lights,
            MoveCount = game.MoveCount,
            LitCount = game.LitCount,
            IsWon = game.IsWon,
            StartedAtUnixMs = new DateTimeOffset(game.StartedAt).ToUnixTimeMilliseconds(),
            ElapsedSeconds = (int)elapsed.TotalSeconds,
            MovesLeft = gameService.GetMovesLeft(game),
            Hint = hint,
            Records = store.LoadRecords(),
        };
    }
}
