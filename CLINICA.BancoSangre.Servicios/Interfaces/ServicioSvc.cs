using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class ServicioSvc : ServiceProvider
    {
        public abstract List<Servicio> ListarServicio(string codigo, string nombre,  bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Servicio ObtenerServicio(int id);
        public abstract void RegistrarServicio(Servicio servicio);
        public abstract void EliminarServicio(int id, string usuario);
        public abstract void CambiarEstadoServicio(int id, bool estado, string usuario);

    }
}
