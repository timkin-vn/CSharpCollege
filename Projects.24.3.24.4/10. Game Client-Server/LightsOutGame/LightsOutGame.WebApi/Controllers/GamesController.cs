using LightsOutGame.Common.BusinessDtos;
using LightsOutGame.Common.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace LightsOutGame.WebApi.Controllers;

/// <summary>Партии и ходы.</summary>
[Route("api/games")]
public class GamesController(ILightsOutService service) : ApiControllerBase
{
    /// <summary>Партии игрока, начиная с последней изменённой.</summary>
    /// <param name="playerId">Id игрока.</param>
    /// <param name="unfinished">true — только незаконченные.</param>
    [HttpGet]
    public async Task<IReadOnlyList<GameStateDto>> GetByPlayer([FromQuery] int playerId, [FromQuery] bool unfinished = false) =>
        await service.GetGamesAsync(playerId, unfinished);

    /// <summary>Партия по Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<GameStateDto>(200)]
    [ProducesResponseType(404)]
    public Task<ActionResult<GameStateDto>> Get(int id) => Handle(() => service.GetGameAsync(id));

    /// <summary>Начинает новую партию. Поле перемешивается так, что его всегда можно погасить.</summary>
    [HttpPost]
    [ProducesResponseType<GameStateDto>(200)]
    [ProducesResponseType<ProblemDetails>(400)]
    public Task<ActionResult<GameStateDto>> Create(NewGameRequest request) =>
        Handle<GameStateDto>(async () => await service.NewGameAsync(request));

    /// <summary>Ход: нажатие на лампочку. Переключает её и соседей сверху, снизу, слева и справа.</summary>
    [HttpPost("{id:int}/press")]
    [ProducesResponseType<GameStateDto>(200)]
    [ProducesResponseType<ProblemDetails>(400)]
    [ProducesResponseType(404)]
    public Task<ActionResult<GameStateDto>> Press(int id, PressRequest request) =>
        Handle(() => service.PressAsync(id, request));

    /// <summary>Отменяет последний ход.</summary>
    [HttpPost("{id:int}/undo")]
    [ProducesResponseType<GameStateDto>(200)]
    [ProducesResponseType(404)]
    public Task<ActionResult<GameStateDto>> Undo(int id) => Handle(() => service.UndoAsync(id));

    /// <summary>Подсказка: лампочка из кратчайшего решения. 404 — партии нет или она уже выиграна.</summary>
    [HttpGet("{id:int}/hint")]
    [ProducesResponseType<HintReply>(200)]
    [ProducesResponseType(404)]
    public Task<ActionResult<HintReply>> Hint(int id) => Handle(() => service.GetHintAsync(id));

    /// <summary>Удаляет партию.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteGameAsync(id) ? NoContent() : NotFound();
}
