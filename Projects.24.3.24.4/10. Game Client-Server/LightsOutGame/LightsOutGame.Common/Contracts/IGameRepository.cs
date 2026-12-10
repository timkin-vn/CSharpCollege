using LightsOutGame.Common.Dtos;

namespace LightsOutGame.Common.Contracts;

public interface IGameRepository
{
    GameDto? GetById(int id);

    /// <summary>Партии игрока, начиная с последней изменённой.</summary>
    IReadOnlyList<GameDto> GetByPlayer(int playerId, bool onlyUnfinished);

    /// <summary>Добавляет партию и возвращает её Id.</summary>
    int Create(GameDto game);

    bool Update(GameDto game);

    bool Delete(int id);

    /// <summary>Лучшие выигранные партии: меньше ходов, затем меньше времени. size = null — все размеры.</summary>
    IReadOnlyList<RecordDto> GetRecords(int? size, int count);
}
