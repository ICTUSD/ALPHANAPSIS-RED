using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoFiliacionSvc : ServiceProvider
    {
        public abstract List<TipoFiliacion> ListarTipoFiliacion(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract TipoFiliacion ObtenerTipoFiliacion(int id);
        public abstract void RegistrarTipoFiliacion(TipoFiliacion tipoFiliacion);
        public abstract void EliminarTipoFiliacion(int id, string usuario);
        public abstract void CambiarEstadoTipoFiliacion(int id, bool estado, string usuario);

    }
}
