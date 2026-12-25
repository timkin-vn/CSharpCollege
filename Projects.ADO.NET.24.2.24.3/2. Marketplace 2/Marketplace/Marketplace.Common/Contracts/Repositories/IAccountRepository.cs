using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Repositories;

public interface IAccountRepository
{
    (int Id, string? PasswordHash)? FindByLogin(string login);

    int Create(ClientProfile profile, string passwordHash);

    ClientProfile? Get(int clientId);

    string? GetPasswordHash(int clientId);

    /// <summary>Логин не изменяется.</summary>
    bool Update(ClientProfile profile);

    void SetPasswordHash(int clientId, string passwordHash);

    bool EmailExists(string email, int excludeClientId);
}
