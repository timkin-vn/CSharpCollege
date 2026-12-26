using System.Text.RegularExpressions;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;

namespace Marketplace.Business.Services;

public class AccountService : IAccountService
{
    private const int MinPasswordLength = 6;

    private readonly IAccountRepository _repository;
    private readonly IClientSession _session;

    public AccountService(IAccountRepository repository, IClientSession session)
    {
        _repository = repository;
        _session = session;
    }

    public SignInResult SignIn(string login, string password)
    {
        var found = _repository.FindByLogin((login ?? string.Empty).Trim());
        if (found == null)
        {
            return SignInResult.NotFound;
        }

        var (id, hash) = found.Value;
        if (hash == null)
        {
            // Клиент из первого проекта: пароля ещё нет, первый вход задаёт его.
            ValidatePassword(password);
            _repository.SetPasswordHash(id, PasswordHasher.Hash(password));
        }
        else if (!PasswordHasher.Verify(password ?? string.Empty, hash))
        {
            return SignInResult.WrongPassword;
        }

        _session.SignIn(id);
        return SignInResult.Success;
    }

    public void Register(ClientProfile profile, string password)
    {
        profile.Login = (profile.Login ?? string.Empty).Trim();
        if (profile.Login.Length is < 3 or > 100)
        {
            throw new ServiceValidationException("Логин должен содержать от 3 до 100 символов.");
        }

        if (_repository.FindByLogin(profile.Login) != null)
        {
            throw new ServiceValidationException("Клиент с таким логином уже существует.");
        }

        Validate(profile, 0);
        ValidatePassword(password);
        _session.SignIn(_repository.Create(profile, PasswordHasher.Hash(password)));
    }

    public ClientProfile GetProfile() =>
        _repository.Get(_session.RequireClientId())
        ?? throw new ServiceValidationException("Учётная запись не найдена.");

    public void UpdateProfile(ClientProfile profile)
    {
        profile.Id = _session.RequireClientId();
        Validate(profile, profile.Id);
        _repository.Update(profile);
    }

    public void ChangePassword(string oldPassword, string newPassword)
    {
        var id = _session.RequireClientId();
        var hash = _repository.GetPasswordHash(id);
        if (hash == null || !PasswordHasher.Verify(oldPassword ?? string.Empty, hash))
        {
            throw new ServiceValidationException("Текущий пароль указан неверно.");
        }

        ValidatePassword(newPassword);
        _repository.SetPasswordHash(id, PasswordHasher.Hash(newPassword));
    }

    public void SignOut() => _session.SignOut();

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < MinPasswordLength)
        {
            throw new ServiceValidationException($"Пароль должен содержать не менее {MinPasswordLength} символов.");
        }
    }

    private void Validate(ClientProfile p, int clientId)
    {
        p.FirstName = (p.FirstName ?? string.Empty).Trim();
        p.LastName = (p.LastName ?? string.Empty).Trim();
        p.Address = (p.Address ?? string.Empty).Trim();
        p.Email = (p.Email ?? string.Empty).Trim();
        p.Phone = (p.Phone ?? string.Empty).Trim();

        var errors = new List<string>();
        if (p.FirstName.Length is < 1 or > 100) errors.Add("Укажите имя (до 100 символов).");
        if (p.LastName.Length is < 1 or > 100) errors.Add("Укажите фамилию (до 100 символов).");
        if (p.Address.Length > 300) errors.Add("Адрес не должен превышать 300 символов.");
        if (p.Phone.Length > 0 && !Regex.IsMatch(p.Phone, @"^\+?[0-9 ()\-]{10,19}$")) errors.Add("Неверный формат телефона.");
        if (p.Email.Length > 0)
        {
            if (p.Email.Length > 254 || !Regex.IsMatch(p.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) errors.Add("Неверный формат почты.");
            else if (_repository.EmailExists(p.Email, clientId)) errors.Add("Эта почта уже используется.");
        }

        if (errors.Count > 0)
        {
            throw new ServiceValidationException(errors);
        }
    }
}
