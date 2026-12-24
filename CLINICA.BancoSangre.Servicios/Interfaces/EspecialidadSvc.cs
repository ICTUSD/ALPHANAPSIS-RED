using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class EspecialidadSvc : ServiceProvider
    {
        public abstract List<Especialidad> ListarEspecialidad();
        public abstract List<Especialidad> ListarEspecialidad(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Especialidad ObtenerEspecialidad(int id);
        public abstract void RegistrarEspecialidad(Especialidad especialidad);
        public abstract void EliminarEspecialidad(int id, string usuario);
        public abstract void CambiarEstadoEspecialidad(int id, bool estado, string usuario);

    }
}
