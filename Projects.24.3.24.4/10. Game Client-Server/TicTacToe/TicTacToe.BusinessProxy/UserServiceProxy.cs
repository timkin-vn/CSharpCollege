using System.Collections.Generic;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.Common.Dtos;

namespace TicTacToe.BusinessProxy
{
    /// <summary>
    /// Тот же IUserService, что в проекте 9, но вызовы идут на сервер.
    /// </summary>
    public class UserServiceProxy : IUserService
    {
        private readonly ApiClient _api;

        public UserServiceProxy(ApiClient api)
        {
            _api = api;
        }

        public UserDto Login(string name) => _api.Post<UserDto>("api/users/login", new { Name = name });

        public IEnumerable<UserDto> GetAll() => _api.Get<List<UserDto>>("api/users");
    }
}
