using Microsoft.AspNetCore.Mvc;

namespace LightsOutGame.WebApi.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Ошибка в данных запроса (ArgumentException бизнес-логики) — ответ 400 с текстом ошибки.</summary>
    protected async Task<ActionResult<T>> Handle<T>(Func<Task<T?>> action)
    {
        try
        {
            var result = await action();
            return result == null ? NotFound() : Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails { Title = ex.Message.Split(" (Parameter")[0], Status = 400 });
        }
    }
}
