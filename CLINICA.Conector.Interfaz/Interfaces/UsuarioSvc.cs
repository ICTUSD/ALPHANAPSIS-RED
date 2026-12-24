using CLINICA.Conector.Entidad;
using System.Collections.Generic;

namespace CLINICA.Conector.Interfaz.Interfaces
{
    public abstract class UsuarioSvc : ServiceProvider
    {
        public abstract BIntPostulante ObtenerUsuario(string orden);
        public abstract List<BIntPrueba> ListarPruebaUsuario(string orden);
        public abstract void CambiarEstadoUsuario(BIntPostulante usuario);
        public abstract void EnviarTramaUsuario(string orden, string trama);
        public abstract void RecibirTramaUsuario(string orden, string trama);
        public abstract void ActualizarPruebas(List<BIntPrueba> pruebas);
    }
}
