using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoDonanteSvc : ServiceProvider
    {
        public abstract List<TipoDonante> ListarTipoDonante(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<TipoDonante> ListarTipoDonante();
        public abstract TipoDonante ObtenerTipoDonante(int id);
        public abstract void RegistrarTipoDonante(TipoDonante tipoDonante);
        public abstract void EliminarTipoDonante(int id, string usuario);
        public abstract void CambiarEstadoTipoDonante(int id, bool estado, string usuario);

    }
}
