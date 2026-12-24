namespace CLINICA.Conector.Datos.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class dbo1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Configuracion",
                c => new
                    {
                        ConfiguracionId = c.Int(nullable: false, identity: true),
                        Parametro = c.String(nullable: false, maxLength: 50, unicode: false),
                        Valor = c.String(nullable: false, maxLength: 100),
                        Descripcion = c.String(nullable: false, maxLength: 250, unicode: false),
                        FlagActivo = c.Boolean(nullable: false),
                        FlagEliminado = c.Boolean(nullable: false),
                        CreadoPor = c.String(nullable: false, maxLength: 100, unicode: false),
                        FechaCreacion = c.DateTime(nullable: false),
                        ModificadoPor = c.String(maxLength: 100, unicode: false),
                        FechaModificacion = c.DateTime(),
                    })
                .PrimaryKey(t => t.ConfiguracionId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Configuracion");
        }
    }
}
