
using CLINICA.BancoSangre.Entidades;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace CLINICA.BancoSangre.Datos
{
    public class ModelBD : DbContext, IDbContext
    {

        public ModelBD()
            : base("ModelBD")
        {
            Configuration.ProxyCreationEnabled = false;
            Configuration.LazyLoadingEnabled = false;
        }



        #region Utilities

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            //modelBuilder.Entity<ActivosMetadata>();

            var instance = System.Data.Entity.SqlServer.SqlProviderServices.Instance;

            modelBuilder.Entity<Configuracion>().Ignore(a => a.CreadoPor).Ignore(a => a.FechaCreacion).Ignore(a => a.FlagEliminado).Ignore(a => a.FlagActivo);
            modelBuilder.Entity<GestionCorrelativo>().Ignore(a => a.FlagEliminado).Ignore(a => a.FlagActivo);
            modelBuilder.Entity<Pregunta>().Ignore(a => a.CreadoPor).Ignore(a => a.FechaCreacion).Ignore(a => a.FlagEliminado).Ignore(a => a.FlagActivo);
            modelBuilder.Entity<Respuesta>().Ignore(a => a.CreadoPor).Ignore(a => a.FechaCreacion).Ignore(a => a.FlagEliminado).Ignore(a => a.FlagActivo);
            modelBuilder.Entity<PreguntaRespuesta>().Ignore(a => a.CreadoPor).Ignore(a => a.FechaCreacion).Ignore(a => a.FlagEliminado).Ignore(a => a.FlagActivo);
            modelBuilder.Entity<TipoRespuesta>().Ignore(a => a.CreadoPor).Ignore(a => a.FechaCreacion).Ignore(a => a.FlagEliminado).Ignore(a => a.FlagActivo);
            modelBuilder.Entity<Ubigeo>().Ignore(a => a.CreadoPor).Ignore(a => a.FechaCreacion).Ignore(a => a.FlagEliminado).Ignore(a => a.FlagActivo);
            modelBuilder.Entity<CorrelativoLoteDonante>().Ignore(a => a.CreadoPor).Ignore(a => a.FechaCreacion).Ignore(a => a.FlagEliminado).Ignore(a => a.FlagActivo);
            modelBuilder.Entity<CorrelativoLoteCandidato>().Ignore(a => a.CreadoPor).Ignore(a => a.FechaCreacion).Ignore(a => a.FlagEliminado).Ignore(a => a.FlagActivo);
            modelBuilder.Entity<CorrelativoLoteTemporal>().Ignore(a => a.CreadoPor).Ignore(a => a.FechaCreacion).Ignore(a => a.FlagEliminado);
            modelBuilder.Entity<Correlativo>();
            modelBuilder.Entity<Usuario>();
            modelBuilder.Entity<Perfil>();
            modelBuilder.Entity<UsuarioPerfil>();
            modelBuilder.Entity<Cargo>();
            modelBuilder.Entity<CentroSalud>();
            modelBuilder.Entity<TipoCentroSalud>();
            modelBuilder.Entity<TipoPostulante>();
            modelBuilder.Entity<TipoDonante>();
            modelBuilder.Entity<TipoReposicion>();
            modelBuilder.Entity<TipoFiliacion>();
            modelBuilder.Entity<TipoDocumento>();
            modelBuilder.Entity<TipoInstruccion>();
            modelBuilder.Entity<EstadoCivil>();
            modelBuilder.Entity<Frecuencia>();
            modelBuilder.Entity<Servicio>();
            modelBuilder.Entity<Grupo>();
            modelBuilder.Entity<Factor>();
            modelBuilder.Entity<TipoDonacion>();
            modelBuilder.Entity<Especialidad>();
            modelBuilder.Entity<Hemocomponente>();
            modelBuilder.Entity<Consultorio>();
            modelBuilder.Entity<Procedencia>();
            modelBuilder.Entity<Postulante>();
            modelBuilder.Entity<Receptor>();
            modelBuilder.Entity<Protocolo>();
            modelBuilder.Entity<Evaluacion>();
            modelBuilder.Entity<ExamenClinico>();
            modelBuilder.Entity<ExamenComplementario>();
            modelBuilder.Entity<BSAnalisis>();
            modelBuilder.Entity<BSFraccionamiento>();
            modelBuilder.Entity<AlmacenRegistro>();
            modelBuilder.Entity<AlmacenMovimiento>();
            modelBuilder.Entity<PruebaCompatibilidad>();
            modelBuilder.Entity<TipoReaccionAdversa>();
            modelBuilder.Entity<ReceptorMovimiento>();
            modelBuilder.Entity<ReceptorConsultorio>();
            modelBuilder.Entity<Opcion>();
            modelBuilder.Entity<OpcionUsuario>();
            modelBuilder.Entity<Medico>();
            modelBuilder.Entity<DXSAlidaHemo>();
            modelBuilder.Entity<ProfesionalRecepcionHemo>();
            modelBuilder.Entity<Prueba>();
            modelBuilder.Entity<PruebaPostulante>();
            modelBuilder.Entity<Institucion>();
            modelBuilder.Entity<TipoEliminacionH>();

            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            base.OnModelCreating(modelBuilder);
        }


        #endregion       

        #region Methods

        /// <summary>
        /// Get DbSet
        /// </summary>
        /// <typeparam name="TEntity">Entity type</typeparam>
        /// <returns>DbSet</returns>
        public new IDbSet<TEntity> Set<TEntity>() where TEntity : EntidadBase
        {
            return base.Set<TEntity>();
        }
        #endregion

    }
}
