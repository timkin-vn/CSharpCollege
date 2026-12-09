using System;
using System.Collections.Generic;
using System.Linq;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.Common.Dtos;

namespace TicTacToe.Wpf.ViewModels
{
    public class LoginWindowViewModel : ViewModelBase
    {
        private readonly IUserService _users;
        private string _userName = "";
        private string _error;

        public LoginWindowViewModel(IUserService users, string connectionDescription)
        {
            _users = users;
            ConnectionDescription = connectionDescription;

            try
            {
                KnownUsers = _users.GetAll().Select(u => u.Name).ToList();
            }
            catch (Exception ex)
            {
                KnownUsers = new List<string>();
                Error = "Не удалось загрузить список игроков: " + ex.Message;
            }
        }

        public string ConnectionDescription { get; }

        /// <summary>
        /// Игроки, которые уже есть в базе, — для выбора из списка.
        /// </summary>
        public List<string> KnownUsers { get; }

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public string Error
        {
            get => _error;
            private set => SetProperty(ref _error, value);
        }

        public UserDto User { get; private set; }

        public bool Login()
        {
            try
            {
                User = _users.Login(UserName);
                return true;
            }
            catch (ArgumentException ex)
            {
                Error = ex.Message;
            }
            catch (Exception ex)
            {
                Error = "Ошибка при входе: " + ex.Message;
            }

            return false;
        }
    }
}
