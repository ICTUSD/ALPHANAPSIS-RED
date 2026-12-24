using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class EstadoCivilSvc : ServiceProvider
    {
        public abstract List<EstadoCivil> ListarEstadoCivil();
        public abstract List<EstadoCivil> ListarEstadoCivil(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract EstadoCivil ObtenerEstadoCivil(int id);
        public abstract void RegistrarEstadoCivil(EstadoCivil estadoCivil);
        public abstract void EliminarEstadoCivil(int id, string usuario);
        public abstract void CambiarEstadoEstadoCivil(int id, bool estado, string usuario);

    }
}
