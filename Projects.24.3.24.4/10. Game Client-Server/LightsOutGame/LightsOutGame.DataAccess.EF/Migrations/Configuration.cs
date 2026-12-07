namespace LightsOutGame.DataAccess.EF.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<LightsOutGame.DataAccess.EF.DataContext.LightsOutGameDataContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(LightsOutGame.DataAccess.EF.DataContext.LightsOutGameDataContext context)
        {
            // Начальные данные: игрок для входа и пользователи, на которые рассчитаны юнит-тесты.
            // Добавляются только в пустую базу, поэтому повторные запуски ничего не дублируют.
            if (!context.Users.Any())
            {
                context.Users.Add(new LightsOutGame.DataAccess.EF.Entities.User { Name = "Player" });
                context.Users.Add(new LightsOutGame.DataAccess.EF.Entities.User { Name = "TestUser1" });
                context.Users.Add(new LightsOutGame.DataAccess.EF.Entities.User { Name = "TestUser2" });
                context.SaveChanges();
            }
        }
    }
}
