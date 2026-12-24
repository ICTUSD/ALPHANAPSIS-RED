using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using CLINICA.BancoSangre.Utilitarios.Barcode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }
        public JsonResult Autenticar(string username, string password)
        {
            var user = ServiceManager<UsuarioSvc>.Provider.AutenticarUsuario(username, password);
            if (user != null)
            {
                //if (user.ListaPerfiles.Count() == 1)
                //{
                new MetodosUtiles().LimpiarCacheOpcionesUsuario();
                Session["LoginUsuario"] = user;
                //Session["PerfilId"] = user.ListaPerfiles.FirstOrDefault().PerfilId;
                Session["UsuarioId"] = user.UsuarioId;
                // Menú, dashboard y validación de rutas usan la misma carga de permisos.
                new MetodosUtiles().ObtenerOpcionesUsuario(user.UsuarioId);
                //}

                return Json(new { user.UsuarioId }, JsonRequestBehavior.AllowGet);
            }
            else
                return Json(null, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CerrarSesion()
        {

            Session["LoginUsuario"] = null;
            //Session["PerfilId"] = null;
            Session["UsuarioId"] = null;
            new MetodosUtiles().LimpiarCacheOpcionesUsuario();

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult IniciarSession(int usuarioId, int perfilId)
        {
            var user = ServiceManager<UsuarioSvc>.Provider.ObtenerUsuario(usuarioId);
            new MetodosUtiles().LimpiarCacheOpcionesUsuario();
            Session["LoginUsuario"] = user;
            Session["UsuarioId"] = user.UsuarioId;
            new MetodosUtiles().ObtenerOpcionesUsuario(user.UsuarioId);
            //Session["PerfilId"] = perfilId;
            return Json(true, JsonRequestBehavior.AllowGet);
        }

    }
}
