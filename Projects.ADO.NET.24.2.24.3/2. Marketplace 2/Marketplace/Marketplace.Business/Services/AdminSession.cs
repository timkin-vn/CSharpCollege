using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;

namespace Marketplace.Business.Services;

public class AdminSession : IAdminSession
{
    private readonly IAdminRepository _adminRepository;

    public AdminSession(IAdminRepository adminRepository)
    {
        _adminRepository = adminRepository;
    }

    public string? Login { get; private set; }

    public bool IsAdmin => Login != null;

    public bool SignIn(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            return false;
        }

        var trimmed = login.Trim();
        if (!_adminRepository.IsAdmin(trimmed))
        {
            return false;
        }

        Login = trimmed;
        return true;
    }

    public void SignOut()
    {
        Login = null;
    }

    public void EnsureAdmin()
    {
        if (!IsAdmin)
        {
            throw new UnauthorizedAccessException("Недостаточно прав: требуется вход администратора.");
        }
    }
}
