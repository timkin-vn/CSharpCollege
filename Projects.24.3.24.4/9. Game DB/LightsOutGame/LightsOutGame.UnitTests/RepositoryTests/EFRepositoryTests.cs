using LightsOutGame.DataAccess.EF.DataContext;
using LightsOutGame.DataAccess.EF.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LightsOutGame.UnitTests.RepositoryTests;

[TestClass]
public class EFRepositoryTests : RepositoryTestsBase
{
    private const string ConnectionString = ServerConnectionString + ";Database=lightsout9_ef_test";

    [TestInitialize]
    public void Init()
    {
        RequireServer(() =>
        {
            using var context = DesignTimeDataContextFactory.Create(ConnectionString);
            context.Database.Migrate();
        });

        Players = new PlayerRepositoryEF(() => DesignTimeDataContextFactory.Create(ConnectionString));
        Games = new GameRepositoryEF(() => DesignTimeDataContextFactory.Create(ConnectionString));
    }
}
