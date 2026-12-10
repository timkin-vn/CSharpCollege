using LightsOutGame.Common.Dtos;

namespace LightsOutGame.Common.Contracts;

public interface IPlayerRepository
{
    IReadOnlyList<PlayerDto> GetAll();

    PlayerDto? GetById(int id);

    PlayerDto? GetByName(string name);

    /// <summary>Добавляет игрока и возвращает его Id.</summary>
    int Create(PlayerDto player);

    /// <summary>Удаляет игрока вместе с его партиями.</summary>
    bool Delete(int id);
}
