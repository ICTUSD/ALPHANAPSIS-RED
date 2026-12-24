
using CLINICA.Conector.Entidad;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace CLINICA.Conector.Datos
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
            modelBuilder.Entity<BIntPostulante>();
            modelBuilder.Entity<BIntPrueba>();
            modelBuilder.Entity<Configuracion>();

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
