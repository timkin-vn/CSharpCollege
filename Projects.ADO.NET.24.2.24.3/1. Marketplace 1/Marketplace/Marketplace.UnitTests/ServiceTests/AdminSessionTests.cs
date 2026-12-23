using Marketplace.Business.Services;
using Marketplace.UnitTests.TestDoubles;

namespace Marketplace.UnitTests.ServiceTests;

public class AdminSessionTests
{
    [Test]
    public void SignIn_AsAdmin_Succeeds()
    {
        var session = new AdminSession(new FakeAdminRepository(true));

        Assert.That(session.SignIn("admin"), Is.True);
        Assert.That(session.IsAdmin, Is.True);
        Assert.DoesNotThrow(() => session.EnsureAdmin());
    }

    [Test]
    public void SignIn_AsRegularClient_Fails()
    {
        var session = new AdminSession(new FakeAdminRepository(false));

        Assert.That(session.SignIn("client"), Is.False);
        Assert.Throws<UnauthorizedAccessException>(() => session.EnsureAdmin());
    }

    [Test]
    public void SignOut_RemovesAccess()
    {
        var session = new AdminSession(new FakeAdminRepository(true));
        session.SignIn("admin");

        session.SignOut();

        Assert.Throws<UnauthorizedAccessException>(() => session.EnsureAdmin());
    }
}
