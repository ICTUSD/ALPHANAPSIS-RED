using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class CargoSvc : ServiceProvider
    {
        public abstract List<Cargo> ListarCargo(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Cargo ObtenerCargo(int id);
        public abstract void RegistrarCargo(Cargo cargo);
        public abstract void EliminarCargo(int id, string usuario);
        public abstract void CambiarEstadoCargo(int id, bool estado, string usuario);

    }
}
