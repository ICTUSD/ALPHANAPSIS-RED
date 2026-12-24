using System;
using System.Collections.Generic;
using CLINICA.BancoSangre.Servicios.Interfaces;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace CLINICA.BancoSangre.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            ThreadPool.QueueUserWorkItem(_ => PrecalentarAccesoDatos());
        }

        private static void PrecalentarAccesoDatos()
        {
            try
            {
                Thread.Sleep(1500);
                ServiceManager<UsuarioSvc>.Provider.ListarPerfil();
            }
            catch
            {
                // El login mostrará el error habitual si la base de datos no está disponible.
            }
        }
    }
}
