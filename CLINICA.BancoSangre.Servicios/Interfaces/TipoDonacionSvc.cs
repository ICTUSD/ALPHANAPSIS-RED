using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoDonacionSvc : ServiceProvider
    {
        public abstract List<TipoDonacion> ListarTipoDonacion();
        public abstract List<TipoDonacion> ListarTipoDonacion(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract TipoDonacion ObtenerTipoDonacion(int id);
        public abstract void RegistrarTipoDonacion(TipoDonacion tipoDonacion);
        public abstract void EliminarTipoDonacion(int id, string usuario);
        public abstract void CambiarEstadoTipoDonacion(int id, bool estado, string usuario);

    }
}
