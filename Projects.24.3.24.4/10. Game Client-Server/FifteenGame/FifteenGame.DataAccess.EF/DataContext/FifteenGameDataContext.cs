using FifteenGame.DataAccess.EF.Entities;
using System.Data.Entity;

namespace FifteenGame.DataAccess.EF.DataContext
{
    public class FifteenGameDataContext : DbContext
    {
        static FifteenGameDataContext()
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<FifteenGameDataContext>());
        }

        public FifteenGameDataContext() : base("EFMain")
        { }

        public DbSet<User> Users { get; set; }

        public DbSet<Game> Games { get; set; }

        public DbSet<Cell> Cells { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo");
            base.OnModelCreating(modelBuilder);
        }
    }
}
