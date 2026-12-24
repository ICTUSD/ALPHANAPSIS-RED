using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoReposicionSvc : ServiceProvider
    {
        public abstract List<TipoReposicion> ListarTipoReposicion(string codigo, string nombre,  bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract TipoReposicion ObtenerTipoReposicion(int id);
        public abstract void RegistrarTipoReposicion(TipoReposicion tipoReposicion);
        public abstract void EliminarTipoReposicion(int id, string usuario);
        public abstract void CambiarEstadoTipoReposicion(int id, bool estado, string usuario);

    }
}
