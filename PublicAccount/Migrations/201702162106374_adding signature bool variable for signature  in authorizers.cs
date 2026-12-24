namespace PublicAccount.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addingsignatureboolvariableforsignatureinauthorizers : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Authorizers", "isSignatureActive", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Authorizers", "isSignatureActive");
        }
    }
}
