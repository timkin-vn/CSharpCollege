namespace FifteenGame.DataAccess.EF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RoundDeadline : DbMigration
    {
        public override void Up()
        {
            AddColumn("public.Games", "DeadlineUnixMilliseconds", c => c.Long());
        }
        
        public override void Down()
        {
            DropColumn("public.Games", "DeadlineUnixMilliseconds");
        }
    }
}
