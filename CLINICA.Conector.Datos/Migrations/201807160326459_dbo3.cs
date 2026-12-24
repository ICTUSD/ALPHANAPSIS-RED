namespace CLINICA.Conector.Datos.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class dbo3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Prueba", "EstadoMaglumiId", c => c.Int(nullable: false));
            DropColumn("dbo.Usuario", "EstadoMaglumiId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Usuario", "EstadoMaglumiId", c => c.Int(nullable: false));
            DropColumn("dbo.Prueba", "EstadoMaglumiId");
        }
    }
}
