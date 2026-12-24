using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class CentroSaludSvc : ServiceProvider
    {
        public abstract List<CentroSalud> ListarCentroSalud(string codigo, string nombre, int? tipoCentroSaludId, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract CentroSalud ObtenerCentroSalud(int id);
        public abstract void RegistrarCentroSalud(CentroSalud objCentroSalud);
        public abstract void EliminarCentroSalud(int id, string usuario);
        public abstract void CambiarEstadoCentroSalud(int id, bool estado, string usuario);
    }
}
