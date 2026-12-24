using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoPostulanteSvc : ServiceProvider
    {
        public abstract List<TipoPostulante> ListarTipoPostulante(string codigo, string nombre,  bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract TipoPostulante ObtenerTipoPostulante(int id);
        public abstract void RegistrarTipoPostulante(TipoPostulante tipoPostulante);
        public abstract void EliminarTipoPostulante(int id, string usuario);
        public abstract void CambiarEstadoTipoPostulante(int id, bool estado, string usuario);

    }
}
