namespace CLINICA.Conector.Datos.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class dbo : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Usuario",
                c => new
                    {
                        UsuarioId = c.Int(nullable: false, identity: true),
                        Nombres = c.String(),
                        ApellidoPaterno = c.String(),
                        ApellidoMaterno = c.String(),
                        Documento = c.String(),
                        NumeroOrden = c.String(),
                        TramaEnvio = c.String(),
                        TramaResultado = c.String(),
                        EstadoMaglumiId = c.Int(nullable: false),
                        FlagActivo = c.Boolean(nullable: false),
                        FlagEliminado = c.Boolean(nullable: false),
                        CreadoPor = c.String(nullable: false, maxLength: 100, unicode: false),
                        FechaCreacion = c.DateTime(nullable: false),
                        ModificadoPor = c.String(maxLength: 100, unicode: false),
                        FechaModificacion = c.DateTime(),
                    })
                .PrimaryKey(t => t.UsuarioId);
            
            CreateTable(
                "dbo.Prueba",
                c => new
                    {
                        PruebaId = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(),
                        CodigoUnico = c.Int(nullable: false),
                        CodigoUnicoExamen = c.Int(nullable: false),
                        UsuarioId = c.Int(nullable: false),
                        FlagActivo = c.Boolean(nullable: false),
                        FlagEliminado = c.Boolean(nullable: false),
                        CreadoPor = c.String(nullable: false, maxLength: 100, unicode: false),
                        FechaCreacion = c.DateTime(nullable: false),
                        ModificadoPor = c.String(maxLength: 100, unicode: false),
                        FechaModificacion = c.DateTime(),
                    })
                .PrimaryKey(t => t.PruebaId)
                .ForeignKey("dbo.Usuario", t => t.UsuarioId)
                .Index(t => t.UsuarioId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Prueba", "UsuarioId", "dbo.Usuario");
            DropIndex("dbo.Prueba", new[] { "UsuarioId" });
            DropTable("dbo.Prueba");
            DropTable("dbo.Usuario");
        }
    }
}
