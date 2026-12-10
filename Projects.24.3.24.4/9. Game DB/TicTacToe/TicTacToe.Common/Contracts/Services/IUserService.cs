using System.Collections.Generic;
using TicTacToe.Common.Dtos;

namespace TicTacToe.Common.Contracts.Services
{
    public interface IUserService
    {
        /// <summary>
        /// Находит игрока по имени, а если такого нет — создаёт.
        /// </summary>
        UserDto Login(string name);

        IEnumerable<UserDto> GetAll();
    }
}
