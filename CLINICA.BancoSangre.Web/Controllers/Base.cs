using System;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class Base : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            var request = filterContext.HttpContext.Request;

            if (session == null || Session["LoginUsuario"] == null || Session["UsuarioId"] == null)
            {
                FormsAuthentication.SignOut();

                if (request.IsAjaxRequest())
                {
                    filterContext.HttpContext.Response.StatusCode = 401;
                    filterContext.HttpContext.Response.SuppressFormsAuthenticationRedirect = true;
                    filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
                    filterContext.Result = new JsonResult
                    {
                        Data = new { success = false, Message = "Tu sesión ha expirado. Inicia sesión nuevamente." },
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                    return;
                }

                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                {
                    { "action", "Index" },
                    { "controller", "Login" },
                    { "returnUrl", request.RawUrl }
                });
                return;
            }

            var usuarioId = (int)Session["UsuarioId"];
            var opciones = new MetodosUtiles().ObtenerOpcionesUsuario(usuarioId);
            var controlador = Convert.ToString(filterContext.RouteData.Values["controller"]);
            var accion = Convert.ToString(filterContext.RouteData.Values["action"]);

            if (!AutorizacionPermisos.EstaAutorizado(controlador, accion, opciones))
            {
                const string mensaje = "No tienes permisos para acceder a esta opción.";

                if (request.IsAjaxRequest())
                {
                    filterContext.HttpContext.Response.StatusCode = 403;
                    filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
                    filterContext.Result = new JsonResult
                    {
                        Data = new { success = false, Message = mensaje },
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                    return;
                }

                TempData["PermisoDenegado"] = mensaje;
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                {
                    { "action", "Bienvenido" },
                    { "controller", "Mantenimiento" },
                    { "returnUrl", request.RawUrl }
                });
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
