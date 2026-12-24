namespace Marketplace.Common.Contracts.Services;

/// <summary>Текущая сессия администратора. Сервисы вызывают EnsureAdmin() перед любым изменением данных.</summary>
public interface IAdminSession
{
    string? Login { get; }

    bool IsAdmin { get; }

    bool SignIn(string login);

    void SignOut();

    /// <summary>Бросает UnauthorizedAccessException, если администратор не вошёл.</summary>
    void EnsureAdmin();
}
