using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class PruebaSvc : ServiceProvider
    {
        public abstract void RegistrarPruebas(List<int> pruebas, int evaluacionId, string usuario);
        public abstract List<Prueba> ListarPruebaPostulante(int postulanteId, int evaluacionId, out int nroTotalRegistros);
        public abstract List<Prueba> ListarPrueba(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Prueba ObtenerPrueba(int id);
        public abstract void RegistrarPrueba(Prueba prueba);
        public abstract void EliminarPrueba(int id, string usuario);
        public abstract void CambiarEstadoPrueba(int id, bool estado, string usuario);

    }
}
