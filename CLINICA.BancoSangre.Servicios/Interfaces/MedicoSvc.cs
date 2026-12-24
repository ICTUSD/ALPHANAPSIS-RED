using CLINICA.BancoSangre.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class MedicoSvc : ServiceProvider
    {

        public abstract List<Medico> ListarMedicos(string codigo, string codigoInterno, string nombre, int? idEspecialidad, int? idCargo, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract int RegistrarMedico(Medico objMedico);
        public abstract bool ValidarCodigoMedico(string codigo, int idMedico);
        public abstract bool ValidarCorreoMedico(string correo, int idMedico);
        public abstract Medico ObtenerMedico(int id);
        public abstract void EliminaMedico(int id, string usuario);
        public abstract void CambiarEstadoMedico(int id, bool estado, string usuario);
        public abstract List<Medico> ListarMedicos();
        public abstract FindMedico DatosMedico(int tipoDocumento, string nroDoc);
        public abstract List<Medico> FiltrarMedico(string query);
    }
}
