namespace CLINICA.BancoSangre.Datos.Migrations
{
    using CLINICA.BancoSangre.Entidades;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<CLINICA.BancoSangre.Datos.ModelBD>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;            
        }


        protected override void Seed(CLINICA.BancoSangre.Datos.ModelBD context)
        {
            //context.Set<Perfil>().AddOrUpdate(
            //      p => p.Nombre,
            //      new Perfil { Nombre = "Administrador", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            //      new Perfil { Nombre = "Usuario", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            //      new Perfil { Nombre = "Aprobador", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            //       new Perfil { Nombre = "Externo", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now }
            //    );

            ////context.Set<Area>().AddOrUpdate(
            ////     p => p.Nombre,
            ////     new Area { Nombre = "햞ea 1", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            ////     new Area { Nombre = "햞ea 2", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            ////     new Area { Nombre = "햞ea 3", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            ////     new Area { Nombre = "햞ea 4", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now }
            ////   );

            //context.Set<Cargo>().AddOrUpdate(
            //     p => p.Nombre,
            //     new Cargo { Nombre = "Analista", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            //     new Cargo { Nombre = "Jefe de Propuesta", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            //     new Cargo { Nombre = "Jefe de Disciplina", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            //     new Cargo { Nombre = "Gerente", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now }
            //   );

            //context.Set<ParametroConfiguracion>().AddOrUpdate(
            //     p => p.Nombre,
            //     new ParametroConfiguracion { Nombre = "Parametro 01", Valor = 00, FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            //     new ParametroConfiguracion { Nombre = "Parametro 02", Valor = 00, FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            //     new ParametroConfiguracion { Nombre = "Parametro 03", Valor = 00, FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now },
            //     new ParametroConfiguracion { Nombre = "Parametro 04", Valor = 00, FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now }
            //   );

            //context.Set<Usuario>().AddOrUpdate(
            //   p => p.Codigo,
            //   new Usuario { Codigo = "0001", Nombres = "Myriam", ApellidoPaterno = "Mogollon", ApellidoMaterno = "Mogollon",  CargoId = 1, CorreoElectronico = "mmogollon@cosapi.com.pe", Username = "mmogollon", FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now }
            // );

            //context.Set<UsuarioPerfil>().AddOrUpdate(
            //  p => p.UsuarioId,
            //  new UsuarioPerfil { UsuarioId = 1, PerfilId = 1, FlagActivo = true, FlagEliminado = false, CreadoPor = "AUTO", FechaCreacion = DateTime.Now }
            //);
        }
    }
}
