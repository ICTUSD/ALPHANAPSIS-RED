using CLINICA.Conector.Entidad;
using System.Collections.Generic;

namespace CLINICA.Conector.Interfaz.Interfaces
{
    public abstract partial class ConfiguracionSvc : ServiceProvider
    {
        #region METODOS PARA TABLA PARAMETRO


        public abstract Configuracion ObtenerParametroXCodigo(string codigo);

        public abstract List<Configuracion> ListarParametro(string filtro);

        public abstract void ActualizarParametro(int id, string valor, string descripcion, string usuario);

        #endregion
    }
}
