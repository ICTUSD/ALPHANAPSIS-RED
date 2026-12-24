namespace CLINICA.Conector.Datos.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class dbo4 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Prueba", "FechaProcesaMaglumi", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Prueba", "FechaProcesaMaglumi");
        }
    }
}
