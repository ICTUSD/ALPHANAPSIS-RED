
using CLINICA.BancoSangre.Entidades;
using System.Data.Entity;

namespace CLINICA.BancoSangre.Datos
{
    public interface IDbContext
    {        
        IDbSet<TEntity> Set<TEntity>() where TEntity : EntidadBase;
        
        int SaveChanges();                       
    }
}
