using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoCentroSaludSvc : ServiceProvider
    {
        public abstract List<TipoCentroSalud> ListarTipoCentroSalud();


    }
}
