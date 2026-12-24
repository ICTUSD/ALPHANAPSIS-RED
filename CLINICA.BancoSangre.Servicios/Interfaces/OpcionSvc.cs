using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class OpcionSvc : ServiceProvider
    {
        public abstract List<Opcion> ListarOpciones(int UsuarioId);
        public abstract void RegistrarOpcionUsuario(List<int> listaOpciones, int UsuarioId, string usuarioActual);
        public abstract List<OpcionUsuario> ListarOpcionesUsuario(int UsuarioId,out int nroTotalRegistros);
    }
}
