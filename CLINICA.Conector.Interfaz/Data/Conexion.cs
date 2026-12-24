using System.Configuration;
namespace CLINICA.Conector.Interfaz.Data
{
    public class Conexion
    {
        public static string CadenaConexion()
        {
            return ConfigurationManager.ConnectionStrings["ModelBD"].ConnectionString;
        }
    }
}
