using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class InstitucionSvc : ServiceProvider
    {
        public abstract List<Institucion> ListarInstitucion();
        public abstract List<Institucion> ListarInstitucion(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Institucion ObtenerInstitucion(int id);
        public abstract void RegistrarInstitucion(Institucion institucion);
        public abstract void EliminarInstitucion(int id, string usuario);
        public abstract void CambiarEstadoInstitucion(int id, bool estado, string usuario);

        public abstract List<Evaluacion> ListarIngresoHemocomponentes(string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);

        public abstract void RegistrarIngresoHemocomponente(Evaluacion evaluacion, List<BSFraccionamiento> bsFraccionamiento);

        //public abstract List<Evaluacion> ListarEgresoHemocomponentes(string nroLote, string nombre, string nroBolsa, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);

    }
}
