using Marketplace.Business.Services;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;

namespace Marketplace.UnitTests.TestDoubles;

public class FakeAdminRepository : IAdminRepository
{
    private readonly bool _isAdmin;

    public FakeAdminRepository(bool isAdmin = true)
    {
        _isAdmin = isAdmin;
    }

    public bool IsAdmin(string login) => _isAdmin;

    /// <summary>Сессия, в которой администратор уже вошёл.</summary>
    public static IAdminSession SignedInSession()
    {
        var session = new AdminSession(new FakeAdminRepository(true));
        session.SignIn("admin");
        return session;
    }

    public static IAdminSession AnonymousSession() => new AdminSession(new FakeAdminRepository(false));
}
