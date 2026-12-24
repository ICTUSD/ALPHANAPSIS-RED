namespace CLINICA.Conector.Datos.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class dbo2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Usuario", "Edad", c => c.Int(nullable: false));
            AddColumn("dbo.Usuario", "FechaNacimiento", c => c.DateTime(nullable: false));
            AddColumn("dbo.Usuario", "Sexo", c => c.String());
            AddColumn("dbo.Prueba", "ResultadoPrueba", c => c.String());
            AlterColumn("dbo.Prueba", "CodigoUnico", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Prueba", "CodigoUnico", c => c.Int(nullable: false));
            DropColumn("dbo.Prueba", "ResultadoPrueba");
            DropColumn("dbo.Usuario", "Sexo");
            DropColumn("dbo.Usuario", "FechaNacimiento");
            DropColumn("dbo.Usuario", "Edad");
        }
    }
}
