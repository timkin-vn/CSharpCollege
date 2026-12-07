namespace FifteenGame.DataAccess.EF.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<FifteenGame.DataAccess.EF.DataContext.FifteenGameDataContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(FifteenGame.DataAccess.EF.DataContext.FifteenGameDataContext context)
        {
            // Начальные данные: игрок для входа и пользователи, на которые рассчитаны юнит-тесты.
            // Добавляются только в пустую базу, поэтому повторные запуски ничего не дублируют.
            if (!context.Users.Any())
            {
                context.Users.Add(new FifteenGame.DataAccess.EF.Entities.User { Name = "Player" });
                context.Users.Add(new FifteenGame.DataAccess.EF.Entities.User { Name = "TestUser1" });
                context.Users.Add(new FifteenGame.DataAccess.EF.Entities.User { Name = "TestUser2" });
                context.SaveChanges();
            }
        }
    }
}
