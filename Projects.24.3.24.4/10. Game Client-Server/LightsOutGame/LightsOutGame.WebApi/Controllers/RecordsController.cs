using LightsOutGame.Common.Contracts;
using LightsOutGame.Common.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LightsOutGame.WebApi.Controllers;

/// <summary>Таблица рекордов.</summary>
[Route("api/records")]
public class RecordsController(ILightsOutService service) : ApiControllerBase
{
    /// <summary>Лучшие выигранные партии: меньше ходов, затем меньше времени.</summary>
    /// <param name="size">Размер поля (4–7); не указан — все размеры.</param>
    /// <param name="count">Сколько строк вернуть (1–100).</param>
    [HttpGet]
    public async Task<IReadOnlyList<RecordDto>> Get([FromQuery] int? size = null, [FromQuery] int count = 10) =>
        await service.GetRecordsAsync(size, count);
}
