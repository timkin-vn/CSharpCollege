using System.Collections.Generic;
using TicTacToe.Common.Dtos;

namespace TicTacToe.Common.Contracts.Repositories
{
    public interface IUserRepository
    {
        UserDto GetOrCreate(string name);

        UserDto GetById(int id);

        IEnumerable<UserDto> GetAll();
    }
}
