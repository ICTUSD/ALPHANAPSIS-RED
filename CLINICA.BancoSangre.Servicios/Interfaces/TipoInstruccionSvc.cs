using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoInstruccionSvc : ServiceProvider
    {
        public abstract List<TipoInstruccion> ListarTipoInstruccion(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract TipoInstruccion ObtenerTipoInstruccion(int id);
        public abstract void RegistrarTipoInstruccion(TipoInstruccion tipoInstruccion);
        public abstract void EliminarTipoInstruccion(int id, string usuario);
        public abstract void CambiarEstadoTipoInstruccion(int id, bool estado, string usuario);

    }
}
