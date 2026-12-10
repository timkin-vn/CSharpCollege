using System;
using System.Collections.Generic;
using TicTacToe.Common.Contracts.Repositories;
using TicTacToe.Common.Contracts.Services;
using TicTacToe.Common.Dtos;

namespace TicTacToe.Services
{
    public class UserService : IUserService
    {
        public const int MaxNameLength = 50;

        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public UserDto Login(string name)
        {
            name = name?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Введите имя игрока");
            }

            if (name.Length > MaxNameLength)
            {
                throw new ArgumentException($"Имя не длиннее {MaxNameLength} символов");
            }

            return _repository.GetOrCreate(name);
        }

        public IEnumerable<UserDto> GetAll() => _repository.GetAll();
    }
}
