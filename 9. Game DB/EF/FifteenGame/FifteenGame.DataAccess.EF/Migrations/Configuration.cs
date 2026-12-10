namespace FifteenGame.DataAccess.EF.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;
    using System.Data.Entity.Migrations.Model;
    using System.Data.Entity.Migrations.Sql;

    internal sealed class Configuration : DbMigrationsConfiguration<FifteenGame.DataAccess.EF.DataContext.FifteenGameDataContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            SetSqlGenerator("Npgsql", new PostgresMigrationSqlGenerator());
        }

        private sealed class PostgresMigrationSqlGenerator : Npgsql.NpgsqlMigrationSqlGenerator
        {
            public override IEnumerable<MigrationStatement> Generate(
                IEnumerable<MigrationOperation> migrationOperations, string providerManifestToken)
            {
                // PostgreSQL may append a distribution name to the numeric server version.
                var separator = providerManifestToken.IndexOf(' ');
                var version = separator < 0 ? providerManifestToken : providerManifestToken.Substring(0, separator);
                return base.Generate(migrationOperations, version);
            }
        }

        protected override void Seed(FifteenGame.DataAccess.EF.DataContext.FifteenGameDataContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
