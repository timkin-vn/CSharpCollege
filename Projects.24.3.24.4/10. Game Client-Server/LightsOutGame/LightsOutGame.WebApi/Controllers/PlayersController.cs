using LightsOutGame.Common.BusinessDtos;
using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LightsOutGame.WebApi.Controllers;

/// <summary>Игроки.</summary>
[Route("api/players")]
public class PlayersController(ILightsOutService service) : ApiControllerBase
{
    /// <summary>Все игроки по алфавиту.</summary>
    [HttpGet]
    public async Task<IReadOnlyList<PlayerDto>> GetAll() => await service.GetPlayersAsync();

    /// <summary>Игрок по Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<PlayerDto>(200)]
    [ProducesResponseType(404)]
    public Task<ActionResult<PlayerDto>> Get(int id) => Handle(() => service.GetPlayerAsync(id));

    /// <summary>Вход по имени: возвращает игрока, а если его нет — создаёт.</summary>
    [HttpPost("login")]
    [ProducesResponseType<PlayerDto>(200)]
    [ProducesResponseType<ProblemDetails>(400)]
    public Task<ActionResult<PlayerDto>> Login(LoginRequest request) =>
        Handle<PlayerDto>(async () => await service.LoginAsync(request.Name));

    /// <summary>Удаляет игрока вместе со всеми его партиями.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeletePlayerAsync(id) ? NoContent() : NotFound();
}
