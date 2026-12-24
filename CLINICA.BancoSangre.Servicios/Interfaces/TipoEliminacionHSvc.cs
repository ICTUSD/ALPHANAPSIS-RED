using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoEliminacionHSvc : ServiceProvider
    {
        public abstract List<TipoEliminacionH> ListarTipoEliminacion(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<TipoEliminacionH> ListarTipoEliminacion();
        public abstract List<ListarTipoEliminacion> ListarTipoEliminacionHemoAlm();
        public abstract List<ListarTipoEliminacion> ListarTipoEliminacionHemoFracc();
        public abstract TipoEliminacionH ObtenerTipoEliminacion(int id);
        public abstract void RegistrarTipoEliminacion(TipoEliminacionH tipoEliminacion);
        public abstract void EliminarTipoEliminacion(int id, string usuario);
        public abstract void CambiarEstadoTipoEliminacion(int id, bool estado, string usuario);        
    }
}
