using CLINICA.BancoSangre.Documentos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class MantenimientoController : Base
    {
        // GET: Mantenimiento
        public ActionResult Bienvenido(string returnUrl)
        {
            if (String.Equals((returnUrl ?? String.Empty).TrimEnd('/'), "/Mantenimiento", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("CentroMantenimiento");
            }

            return View();
        }

        /// <summary>
        /// Portada de acceso a los catálogos de mantenimiento.
        /// </summary>
        public ActionResult CentroMantenimiento()
        {
            return View("Index");
        }

        /// <summary>
        /// Devuelve únicamente los contadores del panel principal.
        /// La respuesta no incluye filas, nombres ni datos de detalle.
        /// </summary>
        public JsonResult ObtenerResumenDashboard()
        {
            var ahora = DateTime.Now;
            var resumen = ServiceManager<DashboardSvc>.Provider.ObtenerResumen(ahora.Date, ahora.Date.AddDays(1));
            return Json(resumen, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Entrega el stock vigente de almacén agrupado por grupo sanguíneo.
        /// No incluye información identificable de donantes o receptores.
        /// </summary>
        [HttpGet]
        public JsonResult ObtenerExistenciasPorGrupo(int? hemocomponenteId)
        {
            var resumen = ServiceManager<DashboardSvc>.Provider.ObtenerExistenciasPorGrupo(hemocomponenteId, DateTime.Now);
            return Json(resumen, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Entrega los totales activos de los catálogos de mantenimiento.
        /// No expone registros ni información personal.
        /// </summary>
        [HttpGet]
        public JsonResult ObtenerResumenMantenimiento()
        {
            const string cacheKey = "mantenimiento-resumen-catalogos-v1";
            var resumen = HttpRuntime.Cache[cacheKey] as Dictionary<string, int>;

            if (resumen == null)
            {
                resumen = ServiceManager<DashboardSvc>.Provider.ObtenerResumenMantenimiento();

                HttpRuntime.Cache.Insert(cacheKey, resumen, null, DateTime.Now.AddSeconds(45), System.Web.Caching.Cache.NoSlidingExpiration);
            }

            return Json(new { success = true, data = resumen }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GestionColas()
        {
            return View();
        }
        public ActionResult Index()
        {
            return RedirectToAction("CentroMantenimiento");
        }
        #region Usuario
        public ActionResult Usuario()
        {
            return View();
        }
        public JsonResult ListarUsuarios(string codigo, string nombres, int? idEspecialidad, int? idCargo, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<UsuarioSvc>.Provider.ListarUsuarios(codigo, nombres, idEspecialidad, idCargo, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Usuario>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarOpcionesUsuario(int UsuarioId,int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<OpcionSvc>.Provider.ListarOpcionesUsuario(UsuarioId,out nroTotalRegistros);
            var datos = new jPagination<OpcionUsuario>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RegistrarOpcionUsuario(List<int> listaOpciones, int UsuarioId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<OpcionSvc>.Provider.RegistrarOpcionUsuario(listaOpciones, UsuarioId, usuario);
            new MetodosUtiles().InvalidarOpcionesUsuario(UsuarioId);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RegistrarUsuario(Usuario objUsuario)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objUsuario.UsuarioId == 0)
            {
                objUsuario.CreadoPor = usuario;
                objUsuario.FechaCreacion = DateTime.Now;
                objUsuario.FlagActivo = true;
            }
            else
            {
                objUsuario.CreadoPor = usuario;
                objUsuario.ModificadoPor = usuario;
                objUsuario.FechaModificacion = DateTime.Now;
            }
            var id = ServiceManager<UsuarioSvc>.Provider.RegistrarUsuario(objUsuario);
            return Json(id, JsonRequestBehavior.AllowGet);
        }

        public JsonResult EliminarUsuario(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var user = ServiceManager<UsuarioSvc>.Provider.ObtenerUsuario(usuario);
            if (id == user.UsuarioId)
                return Json(false, JsonRequestBehavior.AllowGet);
            else
                ServiceManager<UsuarioSvc>.Provider.EliminaUsuario(id, usuario);

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerUsuarioLogueado()
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var user = ServiceManager<UsuarioSvc>.Provider.ObtenerUsuario(usuario);

            return Json(user, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstado(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<UsuarioSvc>.Provider.CambiarEstadoUsuario(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CambiarContrasena(int id, string password)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<UsuarioSvc>.Provider.CambiarContrasena(id, password, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        #endregion
        #region Centro Salud
        public ActionResult CentroSalud()
        {
            return View();
        }
        public JsonResult ListarCentroSalud(string codigo, string nombres, int? tipoCentroSaludId, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<CentroSaludSvc>.Provider.ListarCentroSalud(codigo, nombres, tipoCentroSaludId, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<CentroSalud>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerCentroSalud(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var centroSalud = ServiceManager<CentroSaludSvc>.Provider.ObtenerCentroSalud(id);
            return Json(centroSalud, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarCentroSalud(CentroSalud objCentroSalud)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objCentroSalud.CentroSaludId == 0)
            {
                objCentroSalud.CreadoPor = usuario;
                objCentroSalud.FechaCreacion = DateTime.Now;
                objCentroSalud.FlagActivo = true;
                objCentroSalud.FlagEliminado = false;
            }
            else
            {
                objCentroSalud.CreadoPor = usuario;
                objCentroSalud.ModificadoPor = usuario;
                objCentroSalud.FechaModificacion = DateTime.Now;
            }
            ServiceManager<CentroSaludSvc>.Provider.RegistrarCentroSalud(objCentroSalud);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarCentroSalud(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<CentroSaludSvc>.Provider.EliminarCentroSalud(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoCentroSalud(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<CentroSaludSvc>.Provider.CambiarEstadoCentroSalud(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Cargo
        public ActionResult Cargo()
        {
            return View();
        }
        public JsonResult ListarCargo(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<CargoSvc>.Provider.ListarCargo(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Cargo>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerCargo(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Cargo = ServiceManager<CargoSvc>.Provider.ObtenerCargo(id);
            return Json(Cargo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarCargo(Cargo objCargo)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objCargo.CargoId == 0)
            {
                objCargo.CreadoPor = usuario;
                objCargo.FechaCreacion = DateTime.Now;
                objCargo.FlagActivo = true;
                objCargo.FlagEliminado = false;
            }
            else
            {
                objCargo.CreadoPor = usuario;
                objCargo.ModificadoPor = usuario;
                objCargo.FechaModificacion = DateTime.Now;
            }
            ServiceManager<CargoSvc>.Provider.RegistrarCargo(objCargo);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarCargo(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<CargoSvc>.Provider.EliminarCargo(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoCargo(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<CargoSvc>.Provider.CambiarEstadoCargo(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Tipo Postulante
        public ActionResult TipoPostulante()
        {
            return View();
        }

        public JsonResult ListarTipoPostulante(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<TipoPostulanteSvc>.Provider.ListarTipoPostulante(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<TipoPostulante>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerTipoPostulante(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var TipoPostulante = ServiceManager<TipoPostulanteSvc>.Provider.ObtenerTipoPostulante(id);
            return Json(TipoPostulante, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarTipoPostulante(TipoPostulante objTipoPostulante)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objTipoPostulante.TipoPostulanteId == 0)
            {
                objTipoPostulante.CreadoPor = usuario;
                objTipoPostulante.FechaCreacion = DateTime.Now;
                objTipoPostulante.FlagActivo = true;
                objTipoPostulante.FlagEliminado = false;
            }
            else
            {
                objTipoPostulante.CreadoPor = usuario;
                objTipoPostulante.ModificadoPor = usuario;
                objTipoPostulante.FechaModificacion = DateTime.Now;
            }
            ServiceManager<TipoPostulanteSvc>.Provider.RegistrarTipoPostulante(objTipoPostulante);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarTipoPostulante(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoPostulanteSvc>.Provider.EliminarTipoPostulante(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoTipoPostulante(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoPostulanteSvc>.Provider.CambiarEstadoTipoPostulante(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Tipo Donante
        public ActionResult TipoDonante()
        {
            return View();
        }

        public JsonResult ListarTipoDonante(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<TipoDonanteSvc>.Provider.ListarTipoDonante(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<TipoDonante>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerTipoDonante(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var TipoDonante = ServiceManager<TipoDonanteSvc>.Provider.ObtenerTipoDonante(id);
            return Json(TipoDonante, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarTipoDonante(TipoDonante objTipoDonante)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objTipoDonante.TipoDonanteId == 0)
            {
                objTipoDonante.CreadoPor = usuario;
                objTipoDonante.FechaCreacion = DateTime.Now;
                objTipoDonante.FlagActivo = true;
                objTipoDonante.FlagEliminado = false;
            }
            else
            {
                objTipoDonante.CreadoPor = usuario;
                objTipoDonante.ModificadoPor = usuario;
                objTipoDonante.FechaModificacion = DateTime.Now;
            }
            ServiceManager<TipoDonanteSvc>.Provider.RegistrarTipoDonante(objTipoDonante);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarTipoDonante(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoDonanteSvc>.Provider.EliminarTipoDonante(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoTipoDonante(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoDonanteSvc>.Provider.CambiarEstadoTipoDonante(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        #endregion
        #region Tipo Reposicion
        public ActionResult TipoReposicion()
        {
            return View();
        }

        public JsonResult ListarTipoReposicion(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<TipoReposicionSvc>.Provider.ListarTipoReposicion(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<TipoReposicion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerTipoReposicion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var TipoReposicion = ServiceManager<TipoReposicionSvc>.Provider.ObtenerTipoReposicion(id);
            return Json(TipoReposicion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarTipoReposicion(TipoReposicion objTipoReposicion)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objTipoReposicion.TipoReposicionId == 0)
            {
                objTipoReposicion.CreadoPor = usuario;
                objTipoReposicion.FechaCreacion = DateTime.Now;
                objTipoReposicion.FlagActivo = true;
                objTipoReposicion.FlagEliminado = false;
            }
            else
            {
                objTipoReposicion.CreadoPor = usuario;
                objTipoReposicion.ModificadoPor = usuario;
                objTipoReposicion.FechaModificacion = DateTime.Now;
            }
            ServiceManager<TipoReposicionSvc>.Provider.RegistrarTipoReposicion(objTipoReposicion);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarTipoReposicion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoReposicionSvc>.Provider.EliminarTipoReposicion(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoTipoReposicion(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoReposicionSvc>.Provider.CambiarEstadoTipoReposicion(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        #endregion
        #region Tipo Filiacion
        public ActionResult TipoFiliacion()
        {
            return View();
        }
        public JsonResult ListarTipoFiliacion(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<TipoFiliacionSvc>.Provider.ListarTipoFiliacion(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<TipoFiliacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerTipoFiliacion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var TipoFiliacion = ServiceManager<TipoFiliacionSvc>.Provider.ObtenerTipoFiliacion(id);
            return Json(TipoFiliacion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarTipoFiliacion(TipoFiliacion objTipoFiliacion)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objTipoFiliacion.TipoFiliacionId == 0)
            {
                objTipoFiliacion.CreadoPor = usuario;
                objTipoFiliacion.FechaCreacion = DateTime.Now;
                objTipoFiliacion.FlagActivo = true;
                objTipoFiliacion.FlagEliminado = false;
            }
            else
            {
                objTipoFiliacion.CreadoPor = usuario;
                objTipoFiliacion.ModificadoPor = usuario;
                objTipoFiliacion.FechaModificacion = DateTime.Now;
            }
            ServiceManager<TipoFiliacionSvc>.Provider.RegistrarTipoFiliacion(objTipoFiliacion);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarTipoFiliacion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoFiliacionSvc>.Provider.EliminarTipoFiliacion(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoTipoFiliacion(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoFiliacionSvc>.Provider.CambiarEstadoTipoFiliacion(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        #endregion
        #region Tipo Documento
        public ActionResult TipoDocumento()
        {
            return View();
        }
        public JsonResult ListarTipoDocumento(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<TipoDocumentoSvc>.Provider.ListarTipoDocumento(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<TipoDocumento>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerTipoDocumento(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var TipoDocumento = ServiceManager<TipoDocumentoSvc>.Provider.ObtenerTipoDocumento(id);
            return Json(TipoDocumento, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarTipoDocumento(TipoDocumento objTipoDocumento)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objTipoDocumento.TipoDocumentoId == 0)
            {
                objTipoDocumento.CreadoPor = usuario;
                objTipoDocumento.FechaCreacion = DateTime.Now;
                objTipoDocumento.FlagActivo = true;
                objTipoDocumento.FlagEliminado = false;
            }
            else
            {
                objTipoDocumento.CreadoPor = usuario;
                objTipoDocumento.ModificadoPor = usuario;
                objTipoDocumento.FechaModificacion = DateTime.Now;
            }
            ServiceManager<TipoDocumentoSvc>.Provider.RegistrarTipoDocumento(objTipoDocumento);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarTipoDocumento(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoDocumentoSvc>.Provider.EliminarTipoDocumento(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoTipoDocumento(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoDocumentoSvc>.Provider.CambiarEstadoTipoDocumento(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Tipo Instruccion
        public ActionResult TipoInstruccion()
        {
            return View();
        }
        public JsonResult ListarTipoInstruccion(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<TipoInstruccionSvc>.Provider.ListarTipoInstruccion(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<TipoInstruccion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerTipoInstruccion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var TipoInstruccion = ServiceManager<TipoInstruccionSvc>.Provider.ObtenerTipoInstruccion(id);
            return Json(TipoInstruccion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarTipoInstruccion(TipoInstruccion objTipoInstruccion)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objTipoInstruccion.TipoInstruccionId == 0)
            {
                objTipoInstruccion.CreadoPor = usuario;
                objTipoInstruccion.FechaCreacion = DateTime.Now;
                objTipoInstruccion.FlagActivo = true;
                objTipoInstruccion.FlagEliminado = false;
            }
            else
            {
                objTipoInstruccion.CreadoPor = usuario;
                objTipoInstruccion.ModificadoPor = usuario;
                objTipoInstruccion.FechaModificacion = DateTime.Now;
            }
            ServiceManager<TipoInstruccionSvc>.Provider.RegistrarTipoInstruccion(objTipoInstruccion);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarTipoInstruccion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoInstruccionSvc>.Provider.EliminarTipoInstruccion(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoTipoInstruccion(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoInstruccionSvc>.Provider.CambiarEstadoTipoInstruccion(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Estado Civil
        public ActionResult EstadoCivil()
        {
            return View();
        }

        public JsonResult ListarEstadoCivil(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<EstadoCivilSvc>.Provider.ListarEstadoCivil(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<EstadoCivil>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerEstadoCivil(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var EstadoCivil = ServiceManager<EstadoCivilSvc>.Provider.ObtenerEstadoCivil(id);
            return Json(EstadoCivil, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarEstadoCivil(EstadoCivil objEstadoCivil)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objEstadoCivil.EstadoCivilId == 0)
            {
                objEstadoCivil.CreadoPor = usuario;
                objEstadoCivil.FechaCreacion = DateTime.Now;
                objEstadoCivil.FlagActivo = true;
                objEstadoCivil.FlagEliminado = false;
            }
            else
            {
                objEstadoCivil.CreadoPor = usuario;
                objEstadoCivil.ModificadoPor = usuario;
                objEstadoCivil.FechaModificacion = DateTime.Now;
            }
            ServiceManager<EstadoCivilSvc>.Provider.RegistrarEstadoCivil(objEstadoCivil);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarEstadoCivil(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<EstadoCivilSvc>.Provider.EliminarEstadoCivil(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoEstadoCivil(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<EstadoCivilSvc>.Provider.CambiarEstadoEstadoCivil(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Frecuencia
        public ActionResult Frecuencia()
        {
            return View();
        }

        public JsonResult ListarFrecuencia(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<FrecuenciaSvc>.Provider.ListarFrecuencia(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Frecuencia>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerFrecuencia(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Frecuencia = ServiceManager<FrecuenciaSvc>.Provider.ObtenerFrecuencia(id);
            return Json(Frecuencia, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarFrecuencia(Frecuencia objFrecuencia)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objFrecuencia.FrecuenciaId == 0)
            {
                objFrecuencia.CreadoPor = usuario;
                objFrecuencia.FechaCreacion = DateTime.Now;
                objFrecuencia.FlagActivo = true;
                objFrecuencia.FlagEliminado = false;
            }
            else
            {
                objFrecuencia.CreadoPor = usuario;
                objFrecuencia.ModificadoPor = usuario;
                objFrecuencia.FechaModificacion = DateTime.Now;
            }
            ServiceManager<FrecuenciaSvc>.Provider.RegistrarFrecuencia(objFrecuencia);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarFrecuencia(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<FrecuenciaSvc>.Provider.EliminarFrecuencia(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoFrecuencia(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<FrecuenciaSvc>.Provider.CambiarEstadoFrecuencia(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Servicios
        public ActionResult Servicios()
        {
            return View();
        }

        public JsonResult ListarServicio(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ServicioSvc>.Provider.ListarServicio(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Servicio>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerServicio(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Servicio = ServiceManager<ServicioSvc>.Provider.ObtenerServicio(id);
            return Json(Servicio, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarServicio(Servicio objServicio)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objServicio.ServicioId == 0)
            {
                objServicio.CreadoPor = usuario;
                objServicio.FechaCreacion = DateTime.Now;
                objServicio.FlagActivo = true;
                objServicio.FlagEliminado = false;
            }
            else
            {
                objServicio.CreadoPor = usuario;
                objServicio.ModificadoPor = usuario;
                objServicio.FechaModificacion = DateTime.Now;
            }
            ServiceManager<ServicioSvc>.Provider.RegistrarServicio(objServicio);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarServicio(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<ServicioSvc>.Provider.EliminarServicio(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoServicio(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<ServicioSvc>.Provider.CambiarEstadoServicio(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Grupo
        public ActionResult Grupo()
        {
            return View();
        }

        public JsonResult ListarGrupo(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<GrupoSvc>.Provider.ListarGrupo(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Grupo>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerGrupo(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Grupo = ServiceManager<GrupoSvc>.Provider.ObtenerGrupo(id);
            return Json(Grupo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarGrupo(Grupo objGrupo)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objGrupo.GrupoId == 0)
            {
                objGrupo.CreadoPor = usuario;
                objGrupo.FechaCreacion = DateTime.Now;
                objGrupo.FlagActivo = true;
                objGrupo.FlagEliminado = false;
            }
            else
            {
                objGrupo.CreadoPor = usuario;
                objGrupo.ModificadoPor = usuario;
                objGrupo.FechaModificacion = DateTime.Now;
            }
            ServiceManager<GrupoSvc>.Provider.RegistrarGrupo(objGrupo);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarGrupo(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<GrupoSvc>.Provider.EliminarGrupo(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoGrupo(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<GrupoSvc>.Provider.CambiarEstadoGrupo(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Factor
        public ActionResult Factor()
        {
            return View();
        }

        public JsonResult ListarFactor(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<FactorSvc>.Provider.ListarFactor(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Factor>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerFactor(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Factor = ServiceManager<FactorSvc>.Provider.ObtenerFactor(id);
            return Json(Factor, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarFactor(Factor objFactor)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objFactor.FactorId == 0)
            {
                objFactor.CreadoPor = usuario;
                objFactor.FechaCreacion = DateTime.Now;
                objFactor.FlagActivo = true;
                objFactor.FlagEliminado = false;
            }
            else
            {
                objFactor.CreadoPor = usuario;
                objFactor.ModificadoPor = usuario;
                objFactor.FechaModificacion = DateTime.Now;
            }
            ServiceManager<FactorSvc>.Provider.RegistrarFactor(objFactor);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarFactor(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<FactorSvc>.Provider.EliminarFactor(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoFactor(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<FactorSvc>.Provider.CambiarEstadoFactor(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Tipo Donacion
        public ActionResult TipoDonacion()
        {
            return View();
        }
        public JsonResult ListarTipoDonacion(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<TipoDonacionSvc>.Provider.ListarTipoDonacion(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<TipoDonacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerTipoDonacion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var TipoDonacion = ServiceManager<TipoDonacionSvc>.Provider.ObtenerTipoDonacion(id);
            return Json(TipoDonacion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarTipoDonacion(TipoDonacion objTipoDonacion)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objTipoDonacion.TipoDonacionId == 0)
            {
                objTipoDonacion.CreadoPor = usuario;
                objTipoDonacion.FechaCreacion = DateTime.Now;
                objTipoDonacion.FlagActivo = true;
                objTipoDonacion.FlagEliminado = false;
            }
            else
            {
                objTipoDonacion.CreadoPor = usuario;
                objTipoDonacion.ModificadoPor = usuario;
                objTipoDonacion.FechaModificacion = DateTime.Now;
            }
            ServiceManager<TipoDonacionSvc>.Provider.RegistrarTipoDonacion(objTipoDonacion);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarTipoDonacion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoDonacionSvc>.Provider.EliminarTipoDonacion(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoTipoDonacion(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoDonacionSvc>.Provider.CambiarEstadoTipoDonacion(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Especialidad
        public ActionResult Especialidad()
        {
            return View();
        }
        public JsonResult ListarEspecialidad(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<EspecialidadSvc>.Provider.ListarEspecialidad(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Especialidad>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerEspecialidad(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Especialidad = ServiceManager<EspecialidadSvc>.Provider.ObtenerEspecialidad(id);
            return Json(Especialidad, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarEspecialidad(Especialidad objEspecialidad)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objEspecialidad.EspecialidadId == 0)
            {
                objEspecialidad.CreadoPor = usuario;
                objEspecialidad.FechaCreacion = DateTime.Now;
                objEspecialidad.FlagActivo = true;
                objEspecialidad.FlagEliminado = false;
            }
            else
            {
                objEspecialidad.CreadoPor = usuario;
                objEspecialidad.ModificadoPor = usuario;
                objEspecialidad.FechaModificacion = DateTime.Now;
            }
            ServiceManager<EspecialidadSvc>.Provider.RegistrarEspecialidad(objEspecialidad);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarEspecialidad(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<EspecialidadSvc>.Provider.EliminarEspecialidad(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoEspecialidad(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<EspecialidadSvc>.Provider.CambiarEstadoEspecialidad(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Valores Hemocomponentes
        public ActionResult Hemocomponentes()
        {
            return View();
        }

        public JsonResult ListarHemocomponente(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<HemocomponenteSvc>.Provider.ListarHemocomponente(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Hemocomponente>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerHemocomponente(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Hemocomponente = ServiceManager<HemocomponenteSvc>.Provider.ObtenerHemocomponente(id);
            return Json(Hemocomponente, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemocomponente(Hemocomponente objHemocomponente)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objHemocomponente.HemocomponenteId == 0)
            {
                objHemocomponente.CreadoPor = usuario;
                objHemocomponente.FechaCreacion = DateTime.Now;
                objHemocomponente.FlagActivo = true;
                objHemocomponente.FlagEliminado = false;
            }
            else
            {
                objHemocomponente.CreadoPor = usuario;
                objHemocomponente.ModificadoPor = usuario;
                objHemocomponente.FechaModificacion = DateTime.Now;
            }
            ServiceManager<HemocomponenteSvc>.Provider.RegistrarHemocomponente(objHemocomponente);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarHemocomponente(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<HemocomponenteSvc>.Provider.EliminarHemocomponente(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoHemocomponente(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<HemocomponenteSvc>.Provider.CambiarEstadoHemocomponente(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Consultorio
        public ActionResult Consultorio()
        {
            return View();
        }
        public JsonResult ListarConsultorio(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ConsultorioSvc>.Provider.ListarConsultorio(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Consultorio>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerConsultorio(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Consultorio = ServiceManager<ConsultorioSvc>.Provider.ObtenerConsultorio(id);
            return Json(Consultorio, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarConsultorio(Consultorio objConsultorio)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objConsultorio.ConsultorioId == 0)
            {
                objConsultorio.CreadoPor = usuario;
                objConsultorio.FechaCreacion = DateTime.Now;
                objConsultorio.FlagActivo = true;
                objConsultorio.FlagEliminado = false;
            }
            else
            {
                objConsultorio.CreadoPor = usuario;
                objConsultorio.ModificadoPor = usuario;
                objConsultorio.FechaModificacion = DateTime.Now;
            }
            ServiceManager<ConsultorioSvc>.Provider.RegistrarConsultorio(objConsultorio);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarConsultorio(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<ConsultorioSvc>.Provider.EliminarConsultorio(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoConsultorio(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<ConsultorioSvc>.Provider.CambiarEstadoConsultorio(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Medico
        public ActionResult Medico()
        {
            return View();
        }
        public JsonResult ListarMedicos(string codigo, string codigoInterno, string nombres, int? idEspecialidad, int? idCargo, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<MedicoSvc>.Provider.ListarMedicos(codigo, codigoInterno, nombres, idEspecialidad, idCargo, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Medico>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RegistrarMedico(Medico objMedico)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objMedico.MedicoId == 0)
            {
                objMedico.CreadoPor = usuario;
                objMedico.FechaCreacion = DateTime.Now;
                objMedico.FlagActivo = true;
            }
            else
            {
                objMedico.CreadoPor = usuario;
                objMedico.ModificadoPor = usuario;
                objMedico.FechaModificacion = DateTime.Now;
            }
            var id = ServiceManager<MedicoSvc>.Provider.RegistrarMedico(objMedico);
            return Json(id, JsonRequestBehavior.AllowGet);
        }

        public JsonResult EliminarMedico(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            //var user = ServiceManager<MedicoSvc>.Provider.ObtenerMedico(id);
            //if (id == user.MedicoId)
            //    return Json(false, JsonRequestBehavior.AllowGet);
            //else
            ServiceManager<MedicoSvc>.Provider.EliminaMedico(id, usuario);

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoMedico(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<MedicoSvc>.Provider.CambiarEstadoMedico(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerDatosMedico(int tipoDoc, string nroDoc)
        {
            var dataMedic = new Medico();

            var dataBD = ServiceManager<MedicoSvc>.Provider.DatosMedico(tipoDoc, nroDoc);

            if (dataBD == null)
            {
                var dataReniec = ConsultaReniec.ConsultaDataReniec(nroDoc);
                if (dataReniec.data != null)
                {
                    dataMedic = new Medico()
                    {
                        Nombres = dataReniec.data.nombres,
                        ApellidoPaterno = dataReniec.data.apellido_paterno,
                        ApellidoMaterno = dataReniec.data.apellido_materno,
                        TipoDocumentoId = 1,
                        NroDocumento = dataReniec.data.numero,
                        Sexo = dataReniec.data.sexo
                    };
                    if (!string.IsNullOrEmpty(dataReniec.data.fecha_nacimiento))
                        dataMedic.FechaNacimiento = DateTime.Parse(dataReniec.data.fecha_nacimiento);
                }
                else
                    dataMedic = null;
            }
            else
            {
                dataMedic = new Medico()
                {
                    MedicoId = dataBD.MedicoId,
                    CargoId = dataBD.CargoId,
                    EspecialidadId = dataBD.EspecialidadId,
                    Nombres = dataBD.Nombres,
                    ApellidoPaterno = dataBD.ApellidoPaterno,
                    ApellidoMaterno = dataBD.ApellidoMaterno,
                    FechaNacimiento = dataBD.FechaNacimiento,
                    Sexo = dataBD.Sexo,
                    NroDocumento = dataBD.NroDocumento,
                    TipoDocumentoId = dataBD.TipoDocumentoId,
                    CorreoElectronico = dataBD.CorreoElectronico,
                    NroColegiatura = dataBD.NroColegiatura
                };

            }


            return Json(dataMedic, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Prueba
        public ActionResult Prueba()
        {
            return View();
        }
        public JsonResult ListarPrueba(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PruebaSvc>.Provider.ListarPrueba(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Prueba>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerPrueba(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Cargo = ServiceManager<PruebaSvc>.Provider.ObtenerPrueba(id);
            return Json(Cargo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarPrueba(Prueba obj)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (obj.PruebaId == 0)
            {
                obj.CreadoPor = usuario;
                obj.FechaCreacion = DateTime.Now;
                obj.FlagActivo = true;
                obj.FlagEliminado = false;
            }
            else
            {
                obj.CreadoPor = usuario;
                obj.ModificadoPor = usuario;
                obj.FechaModificacion = DateTime.Now;
            }
            ServiceManager<PruebaSvc>.Provider.RegistrarPrueba(obj);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarPrueba(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<PruebaSvc>.Provider.EliminarPrueba(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoPrueba(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<PruebaSvc>.Provider.CambiarEstadoPrueba(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Institucion
        public ActionResult Institucion()
        {
            return View();
        }
        public JsonResult ListarInstitucion(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<InstitucionSvc>.Provider.ListarInstitucion(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Institucion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerInstitucion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Institucion = ServiceManager<InstitucionSvc>.Provider.ObtenerInstitucion(id);
            return Json(Institucion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarInstitucion(Institucion objInstitucion)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objInstitucion.InstitucionId == 0)
            {
                objInstitucion.CreadoPor = usuario;
                objInstitucion.FechaCreacion = DateTime.Now;
                objInstitucion.FlagActivo = true;
                objInstitucion.FlagEliminado = false;
            }
            else
            {
                objInstitucion.CreadoPor = usuario;
                objInstitucion.ModificadoPor = usuario;
                objInstitucion.FechaModificacion = DateTime.Now;
            }
            ServiceManager<InstitucionSvc>.Provider.RegistrarInstitucion(objInstitucion);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarInstitucion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<InstitucionSvc>.Provider.EliminarInstitucion(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoInstitucion(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<InstitucionSvc>.Provider.CambiarEstadoInstitucion(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Tipo Eliminación H
        public ActionResult TipoEliminacion()
        {
            return View();
        }
        public JsonResult ListarTipoEliminacion(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<TipoEliminacionHSvc>.Provider.ListarTipoEliminacion(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<TipoEliminacionH>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerTipoEliminacion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var TipoFiliacion = ServiceManager<TipoEliminacionHSvc>.Provider.ObtenerTipoEliminacion(id);
            return Json(TipoFiliacion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarTipoEliminacion(TipoEliminacionH objTipoEliminacion)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objTipoEliminacion.TipoEliminacionHId == 0)
            {
                objTipoEliminacion.CreadoPor = usuario;
                objTipoEliminacion.FechaCreacion = DateTime.Now;
                objTipoEliminacion.FlagActivo = true;
                objTipoEliminacion.FlagEliminado = false;
            }
            else
            {
                objTipoEliminacion.CreadoPor = usuario;
                objTipoEliminacion.ModificadoPor = usuario;
                objTipoEliminacion.FechaModificacion = DateTime.Now;
            }
            ServiceManager<TipoEliminacionHSvc>.Provider.RegistrarTipoEliminacion(objTipoEliminacion);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarTipoEliminacion(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoEliminacionHSvc>.Provider.EliminarTipoEliminacion(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoTipoEliminacion(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<TipoEliminacionHSvc>.Provider.CambiarEstadoTipoEliminacion(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        #endregion
        #region Procedencia
        public ActionResult Procedencia()
        {
            return View();
        }
        public JsonResult ListarProcedencia(string codigo, string nombres, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ConsultorioSvc>.Provider.ListarProcedencia(codigo, nombres, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Procedencia>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerProcedencia(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Procedencia = ServiceManager<ConsultorioSvc>.Provider.ObtenerProcedencia(id);
            return Json(Procedencia, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarProcedencia(Procedencia objProcedencia)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objProcedencia.ProcedenciaId == 0)
            {
                objProcedencia.CreadoPor = usuario;
                objProcedencia.FechaCreacion = DateTime.Now;
                objProcedencia.FlagActivo = true;
                objProcedencia.FlagEliminado = false;
            }
            else
            {
                objProcedencia.CreadoPor = usuario;
                objProcedencia.ModificadoPor = usuario;
                objProcedencia.FechaModificacion = DateTime.Now;
            }
            ServiceManager<ConsultorioSvc>.Provider.RegistrarProcedencia(objProcedencia);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarProcedencia(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<ConsultorioSvc>.Provider.EliminarProcedencia(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoProcedencia(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<ConsultorioSvc>.Provider.CambiarEstadoProcedencia(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}
