using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class HemocomponenteSvc : ServiceProvider
    {
        public abstract List<Hemocomponente> ListarHemocomponente();
        public abstract List<Hemocomponente> ListarHemocomponente(string codigo, string nombre,  bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Hemocomponente ObtenerHemocomponente(int id);
        public abstract void RegistrarHemocomponente(Hemocomponente hemocomponente);
        public abstract void EliminarHemocomponente(int id, string usuario);
        public abstract void CambiarEstadoHemocomponente(int id, bool estado, string usuario);

    }
}
