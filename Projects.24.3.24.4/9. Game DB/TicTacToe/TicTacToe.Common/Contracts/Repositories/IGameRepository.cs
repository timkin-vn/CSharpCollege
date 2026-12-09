using System.Collections.Generic;
using TicTacToe.Common.Dtos;

namespace TicTacToe.Common.Contracts.Repositories
{
    public interface IGameRepository
    {
        GameDto GetById(int id);

        /// <summary>
        /// Последняя незаконченная партия игрока или null.
        /// </summary>
        GameDto GetUnfinished(int userId);

        /// <summary>
        /// Добавляет партию и возвращает её с присвоенным Id.
        /// </summary>
        GameDto Create(GameDto game);

        void Update(GameDto game);

        /// <summary>
        /// Удаляет брошенные (незаконченные) партии игрока, когда он начинает новую.
        /// </summary>
        void DeleteUnfinished(int userId);

        StatsDto GetStats(int userId);

        IEnumerable<StatsDto> GetAllStats();
    }
}
