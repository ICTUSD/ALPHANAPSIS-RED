using CLINICA.BancoSangre.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Servicios.Interfaces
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
