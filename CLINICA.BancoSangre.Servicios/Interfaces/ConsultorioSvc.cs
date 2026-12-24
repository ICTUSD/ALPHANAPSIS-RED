using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class ConsultorioSvc : ServiceProvider
    {
        public abstract List<Consultorio> ListarConsultorio();
        public abstract List<Consultorio> ListarConsultorio(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Consultorio ObtenerConsultorio(int id);
        public abstract void RegistrarConsultorio(Consultorio consultorio);
        public abstract void EliminarConsultorio(int id, string usuario);
        public abstract void CambiarEstadoConsultorio(int id, bool estado, string usuario);


        public abstract List<Procedencia> ListarProcedencia();
        public abstract List<Procedencia> ListarProcedencia(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Procedencia ObtenerProcedencia(int id);
        public abstract void RegistrarProcedencia(Procedencia consultorio);
        public abstract void EliminarProcedencia(int id, string usuario);
        public abstract void CambiarEstadoProcedencia(int id, bool estado, string usuario);
    }
}
