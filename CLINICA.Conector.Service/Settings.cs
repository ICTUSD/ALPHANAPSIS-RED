using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.Conector.Service
{
    class SettingsServicio
    {
        public static string RutaCarpetaLogGeneral
        {
            get
            {
                var ruta = ConfigurationManager.AppSettings["RutaCarpetaLogGeneral"];
                Directory.CreateDirectory(ruta);
                return ruta;
            }
        }
    }
    public enum TipoServicio : int
    {
        ProcesoTodos = 0
    }
}
