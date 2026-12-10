using Microsoft.AspNetCore.Mvc;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.Common.Dtos;

namespace TicTacToe.WebApi.Controllers
{
    /// <summary>
    /// Игроки.
    /// </summary>
    [ApiController]
    [Route("api/users")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _users;

        public UsersController(IUserService users)
        {
            _users = users;
        }

        public class LoginRequest
        {
            /// <summary>
            /// Имя игрока, до 50 символов.
            /// </summary>
            /// <example>Дима</example>
            public string Name { get; set; }
        }

        /// <summary>
        /// Вход: находит игрока по имени, а если такого нет, создаёт нового.
        /// </summary>
        /// <response code="200">Игрок с его Id.</response>
        /// <response code="400">Пустое или слишком длинное имя.</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(UserDto), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public UserDto Login(LoginRequest request) => _users.Login(request?.Name);

        /// <summary>
        /// Все игроки по алфавиту.
        /// </summary>
        [HttpGet]
        public IEnumerable<UserDto> GetAll() => _users.GetAll();
    }
}
