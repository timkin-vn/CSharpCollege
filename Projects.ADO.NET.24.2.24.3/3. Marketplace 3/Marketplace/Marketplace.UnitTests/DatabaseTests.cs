using Npgsql;

namespace Marketplace.UnitTests;

[NonParallelizable]
public abstract class DatabaseTests
{
    private object? original;

    [OneTimeSetUp]
    public void PrepareTestDatabase()
    {
        original = AppContext.GetData("Marketplace.TestConnection");
        var value = Environment.GetEnvironmentVariable("MARKETPLACE_TEST_DB");
        if (string.IsNullOrWhiteSpace(value)) Assert.Ignore("Укажите отдельную MARKETPLACE_TEST_DB.");
        var cs = new NpgsqlConnectionStringBuilder(value);
        if (cs.Database?.EndsWith("_test", StringComparison.Ordinal) != true)
            Assert.Fail("Имя тестовой БД должно оканчиваться на _test.");
        AppContext.SetData("Marketplace.TestConnection", value);
        Marketplace.DataAccess.Dapper.Database.Initialize();
    }

    [OneTimeTearDown]
    public void RestoreConnection() => AppContext.SetData("Marketplace.TestConnection", original);
}
