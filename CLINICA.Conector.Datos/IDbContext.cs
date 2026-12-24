
using CLINICA.Conector.Entidad;
using System.Data.Entity;

namespace CLINICA.Conector.Datos
{
    public interface IDbContext
    {        
        IDbSet<TEntity> Set<TEntity>() where TEntity : EntidadBase;
        
        int SaveChanges();                       
    }
}
