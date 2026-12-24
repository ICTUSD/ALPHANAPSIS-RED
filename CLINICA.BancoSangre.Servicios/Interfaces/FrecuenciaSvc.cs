using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class FrecuenciaSvc : ServiceProvider
    {
        public abstract List<Frecuencia> ListarFrecuencia(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Frecuencia ObtenerFrecuencia(int id);
        public abstract void RegistrarFrecuencia(Frecuencia frecuencia);
        public abstract void EliminarFrecuencia(int id, string usuario);
        public abstract void CambiarEstadoFrecuencia(int id, bool estado, string usuario);

    }
}
