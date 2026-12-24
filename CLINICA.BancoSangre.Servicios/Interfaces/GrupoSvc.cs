using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class GrupoSvc : ServiceProvider
    {
        public abstract List<Grupo> ListarGrupo();
        public abstract List<Grupo> ListarGrupo(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Grupo ObtenerGrupo(int id);
        public abstract void RegistrarGrupo(Grupo grupo);
        public abstract void EliminarGrupo(int id, string usuario);
        public abstract void CambiarEstadoGrupo(int id, bool estado, string usuario);

    }
}
