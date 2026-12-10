using LightsOutGame.DataAccess;
using LightsOutGame.DataAccess.Repositories;

namespace LightsOutGame.UnitTests.RepositoryTests;

[TestClass]
public class AdoNetRepositoryTests : RepositoryTestsBase
{
    private const string ConnectionString = ServerConnectionString + ";Database=lightsout9_adonet_test";

    [TestInitialize]
    public void Init()
    {
        RequireServer(() => DatabaseInitializer.EnsureCreated(ConnectionString));
        Players = new PlayerRepository(ConnectionString);
        Games = new GameRepository(ConnectionString);
    }
}
