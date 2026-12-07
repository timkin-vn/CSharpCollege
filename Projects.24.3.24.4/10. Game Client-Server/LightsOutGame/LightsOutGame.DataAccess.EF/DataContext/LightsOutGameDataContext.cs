using LightsOutGame.DataAccess.EF.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LightsOutGame.DataAccess.EF.DataContext
{
    public class LightsOutGameDataContext : DbContext
    {
        static LightsOutGameDataContext()
        {
            // База данных и таблицы создаются/обновляются автоматически по миграциям при первом обращении
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<LightsOutGameDataContext, Migrations.Configuration>());
        }

        public LightsOutGameDataContext() : base("EFMain")
        { }

        public DbSet<User> Users { get; set; }

        public DbSet<Game> Games { get; set; }

        public DbSet<Cell> Cells { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");
            base.OnModelCreating(modelBuilder);
        }
    }
}
