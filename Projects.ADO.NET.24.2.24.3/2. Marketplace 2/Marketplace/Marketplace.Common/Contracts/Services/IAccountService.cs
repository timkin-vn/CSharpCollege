using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Services;

public enum SignInResult
{
    Success,
    NotFound,
    WrongPassword,
}

public interface IAccountService
{
    SignInResult SignIn(string login, string password);

    void Register(ClientProfile profile, string password);

    ClientProfile GetProfile();

    void UpdateProfile(ClientProfile profile);

    void ChangePassword(string oldPassword, string newPassword);

    void SignOut();
}
