using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;


namespace CLINICA.BancoSangre.Utilitarios
{
    public static class Settings
    {
        public static string CadenaConexion
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["ModelBD"].ConnectionString;
            }
        }



        public static T Get<T>(string key)
        {
            var appSetting = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(appSetting)) return default(T);

            var converter = TypeDescriptor.GetConverter(typeof(T));
            return (T)(converter.ConvertFromInvariantString(appSetting));
        }

        public static T ConvertirEntidad<T>(string data)
        {
            CultureInfo defaultCultureInfo = CultureInfo.CurrentCulture;
            JavaScriptSerializer jsserialize = new JavaScriptSerializer();
            var entidad = (T)JsonConvert.DeserializeObject(data, typeof(T));


            return entidad;
        }


        public static string RutaCarpetaDescarga
        {
            get
            {
                var ruta = ConfigurationManager.AppSettings["CarpetaDescarga"];
                return ruta;
            }
        }

        public static string PrefijoCodigoPeco
        {
            get
            {
                var prefijo = ConfigurationManager.AppSettings["Prefijo.Codigo.Peco"];
                return prefijo;
            }
        }

        public static int IdGrupoTrabajoBase
        {
            get
            {
                var prefijo = int.Parse(ConfigurationManager.AppSettings["Codigo.GrupoTrabajo.Base"]);
                return prefijo;
            }
        } 
        public static int IdCargoGrupoTrabajoBase
        {
            get
            {
                var prefijo = int.Parse(ConfigurationManager.AppSettings["Cargo.GrupoTrabajo.Base"]);
                return prefijo;
            }
        } 
        public static int IdPerfilAprobador
        {
            get
            {
                var prefijo = int.Parse(ConfigurationManager.AppSettings["Perfil.Aprobador"]);
                return prefijo;
            }
        }
        public static int IdPerfilUsuario
        {
            get
            {
                var prefijo = int.Parse(ConfigurationManager.AppSettings["Perfil.Usuario"]);
                return prefijo;
            }
        }


    }
}
