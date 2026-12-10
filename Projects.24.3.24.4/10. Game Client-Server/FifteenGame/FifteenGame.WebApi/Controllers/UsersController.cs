using FifteenGame.Common.BusinessDtos;
using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Infrastucture;
using Ninject;
using System.Linq;
using System.Web.Http;

namespace FifteenGame.WebApi.Controllers
{
    public class UsersController : ApiController
    {
        private IUserService _userService = NinjectKernel.Instance.Get<IUserService>();
        private IGameService _gameService = NinjectKernel.Instance.Get<IGameService>();

        [HttpGet]
        [Route("api/users/get-all")]
        public UsersReply GetAll()
        {
            var reply = _userService.GetAllUsers();
            return new UsersReply
            {
                Users = reply.Select(ToDto).ToList(),
            };
        }

        [HttpGet]
        [Route("api/users/leaderboard")]
        public UsersReply GetLeaderboard()
        {
            var users = _userService.GetAllUsers().ToList();
            var ranked = users
                .Select(u => new
                {
                    User = u,
                    Game = _gameService.GetByUserId(u.Id)
                })
                .Select(x =>
                {
                    int correct = 0;
                    if (x.Game != null)
                    {
                        for (int r = 0; r < 4; r++)
                            for (int c = 0; c < 4; c++)
                                if (x.Game[r, c] == r * 4 + c + 1)
                                    correct++;
                    }
                    return new
                    {
                        x.User.Id,
                        DisplayName = $"{x.User.Name} — {correct}/15 пл., {x.Game?.MoveCount ?? 0} ход.",
                        Correct = correct,
                        Moves = x.Game?.MoveCount ?? int.MaxValue
                    };
                })
                .OrderByDescending(x => x.Correct)
                .ThenBy(x => x.Moves)
                .Take(10)
                .Select(x => new UserReply { Id = x.Id, Name = x.DisplayName })
                .ToList();

            return new UsersReply { Users = ranked };
        }

        [HttpGet]
        [Route("api/users/get-by-name/{userName}")]
        public UserReply GetByName(string userName)
        {
            var reply = _userService.GetUserByName(userName);
            return ToDto(reply);
        }

        [HttpPost]
        [Route("api/users/get-or-create")]
        public UserReply GetOrCreate([FromBody] UserNameRequest request)
        {
            if (request == null)
            {
                return null;
            }

            var reply = _userService.GetOrCreateUser(request.UserName);
            return ToDto(reply);
        }

        private UserReply ToDto(UserModel user)
        {
            if (user == null)
            {
                return null;
            }

            return new UserReply { Id = user.Id, Name = user.Name, };
        }
    }
}
