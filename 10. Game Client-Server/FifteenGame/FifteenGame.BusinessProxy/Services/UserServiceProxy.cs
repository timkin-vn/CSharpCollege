using FifteenGame.BusinessProxy.Infrastucture;
using FifteenGame.Common.BusinessDtos;
using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FifteenGame.BusinessProxy.Services
{
    public class UserServiceProxy : IUserService
    {
        public IEnumerable<UserModel> GetAllUsers()
        {
            using (var httpClient = HttpConnection.HttpClient)
            {
                var response = httpClient.GetAsync("api/users/get-all").GetAwaiter().GetResult();
                response.EnsureSuccessStatusCode();

                var reply = JsonSerializer.Deserialize<UsersReply>(response.Content.ReadAsStringAsync().GetAwaiter().GetResult());
                return reply.Users.Select(FromDto);
            }
        }

        public UserModel GetOrCreateUser(string userName)
        {
            using (var httpClient = HttpConnection.HttpClient)
            {
                var httpContent = JsonContent.Create(new UserNameRequest { UserName = userName });
                var response = httpClient.PostAsync("api/users/get-or-create", httpContent).GetAwaiter().GetResult();
                response.EnsureSuccessStatusCode();

                var reply = JsonSerializer.Deserialize<UserReply>(response.Content.ReadAsStringAsync().GetAwaiter().GetResult());
                return FromDto(reply);
            }
        }

        public UserModel GetUserByName(string userName)
        {
            using (var httpClient = HttpConnection.HttpClient)
            {
                var name = Uri.EscapeDataString(userName ?? string.Empty);
                var response = httpClient.GetAsync($"api/users/get-by-name?userName={name}").GetAwaiter().GetResult();
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
                response.EnsureSuccessStatusCode();

                var reply = JsonSerializer.Deserialize<UserReply>(response.Content.ReadAsStringAsync().GetAwaiter().GetResult());
                return FromDto(reply);
            }
        }

        private UserModel FromDto(UserReply reply)
        {
            if (reply == null)
            {
                return null;
            }

            return new UserModel { Id = reply.Id, Name = reply.Name, };
        }
    }
}
