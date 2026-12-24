using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class UsuarioSvc : ServiceProvider
    {
        public abstract void CambiarContrasena(int id, string password, string usuario);
        public abstract List<Usuario> ListarUsuarios(string codigo, string nombre, int? idEspecialidad, int? idCargo, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract int RegistrarUsuario(Usuario objUsuario );
        public abstract bool ValidarCodigoUsuario(string codigo, int idUsuario);
        public abstract Usuario AutenticarUsuario(string username, string password);
        public abstract bool ValidarCorreoUsuario(string correo, int idUsuario);
        public abstract bool ValidarUserName(string username, int idUsuario);
        public abstract Usuario ObtenerUsuario(int id);
        public abstract Usuario ObtenerUsuario(string username);
        public abstract void EliminaUsuario(int id, string usuario);
        public abstract void CambiarEstadoUsuario(int id, bool estado, string usuario);
        public abstract List<Perfil> ListarPerfil();
        public abstract List<Cargo> ListarCargos();
        public abstract List<Usuario> ListarUsuariosMedico();
        //public abstract List<Usuario> ListarUsuariosAutorizados(int? idGrupo, string nombreApellidos, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        //public abstract List<Usuario> ListaGrupoTrabajoBase(int? grupoTrabajoId, int? perfilId, int? cargoId);
        //public abstract List<Usuario> ListaGrupoTrabajoColaboradores(int? grupoTrabajoId,   int? perfilId);

        //public abstract List<Usuario> ListarUsuarios();
        //public abstract List<Usuario> ListaUsuariosGerente ();
        //public abstract List<Usuario> ListaUsuarios(string nombre);
        //public abstract int RegistrarUsuario(Usuario objUsuario, List<int> idsPerfil);
        //public abstract void EliminaUsuario(int id, string usuario);

        //public abstract Usuario ObtenerUsuario(int id);
        //public abstract void CambiarEstadoUsuario(int id, bool estado, string usuario);
        //public abstract List<Usuario> ListaUsuarioProyecto(int proyectoId);

        //public abstract List<Usuario> ListaUsuarioGrupoTrabajo(int? grupoTrabajoId, int? perfilId);



        //public abstract List<Usuario> RegistroMasivoUsuarios(string strXml);


        //public abstract Usuario ObtenerUsuario(string username);

        //public abstract bool ValidarCodigoUsuario(string codigo, int idUsuario);
        //public abstract bool ValidarCorreoUsuario ( string correo, int idUsuario );
        //public abstract bool ValidarUserName ( string username, int idUsuario );
        //public abstract List<Usuario> ListarUsuariosAprobadores();
        //public abstract List<Usuario> ListarUsuariosVencidosObservados();

        //public abstract List<Usuario> ListarPeriodoPorVencer();
    }
}
