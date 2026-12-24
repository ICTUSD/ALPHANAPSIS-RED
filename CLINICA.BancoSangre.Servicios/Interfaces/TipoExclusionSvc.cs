using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoExclusionSvc : ServiceProvider
    {
        public abstract List<TipoExclusion> ListarTipoExclusion();
    }
}
