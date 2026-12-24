using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class FactorSvc : ServiceProvider
    {
        public abstract List<Factor> ListarFactor();
        public abstract List<Factor> ListarFactor(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Factor ObtenerFactor(int id);
        public abstract void RegistrarFactor(Factor factor);
        public abstract void EliminarFactor(int id, string usuario);
        public abstract void CambiarEstadoFactor(int id, bool estado, string usuario);

    }
}
