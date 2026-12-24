using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class ReportesController : Base
    {
        // GET: Reportes
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ListadoDonantes()
        {
            return View();
        }
        public JsonResult ListarDonantes(string donante,int? anio, int? mes, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarDonantes(donante,anio, mes, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoPostulantesPorReceptor()
        {
            return View();
        }
        public JsonResult ListarDonantesPorReceptor(string receptor, int? anio, int? mes, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarDonantesPoReceptor(receptor, anio, mes, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoHemoComponentesVencidos()
        {
            return View();
        }
        public JsonResult ListarHemoComponentesVencidos(int? HemocomponenteId, string estado, int? anio, int? mes, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<FraccionamientoSvc>.Provider.ListarFraccionamiento(HemocomponenteId, estado, anio, mes, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<BSFraccionamiento>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoStockHemoComponentes()
        {
            return View();
        }
        public JsonResult ListarStockHemoComponentes(int? anio, int? mes, int? grupoId, int? hemoId, string estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        {            
            var nroTotalRegistros = 0;
            var registros = ServiceManager<AlmacenHemocomponenteSvc>.Provider.ListarStockHemocomponente(anio, mes, grupoId, hemoId, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoReceptorSalida()
        {
            return View();
        }
        public JsonResult ListarSalidaReceptor(int? anio, int? mes, int? receptorId, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ReceptorSvc>.Provider.ListarRepSalidaReceptor(anio, mes, receptorId, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<ReceptorMovimiento>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoReceptorDevolucion()
        {
            return View();
        }
        public JsonResult ListarDevolucionReceptor(int? anio, int? mes, int? receptorId, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ReceptorSvc>.Provider.ListarRepDevolucionReceptor(anio, mes, receptorId, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<ReceptorMovimiento>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoTrazabilidadTamizaje()
        {
            return View();
        }
        public JsonResult ListarTrazabilidadTamizaje(int? anio, int? mes, string nroLote, int? grupoId, int? HemocomponenteId, int? receptorId, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
			var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarTrazabilidadTamizaje(anio, mes, nroLote, grupoId, HemocomponenteId, receptorId, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<BSAnalisis>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoHemocomponentesTransfundidos()
        {
            return View();
        }
        public JsonResult ListarHemocomponentesTransfundidos(int? anio, int? mes, string nroLote, int? grupoId, int? HemocomponenteId, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemocomponentesTransfundidos(anio, mes, nroLote, grupoId, HemocomponenteId, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<BSAnalisis>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoTrazabilidadHemocomponentes()
        {
            return View();
        }
        public JsonResult ListarTrazabilidadHemocomponentes(int? anio, int? mes, string nroLote, int? grupoId, int? HemocomponenteId, int? receptorId, int? postulanteId, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarTrazabilidadHemocomponentes(anio, mes, nroLote, grupoId, HemocomponenteId, receptorId, postulanteId, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<BSAnalisis>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoCondicionPostulante()
        {
            return View();
        }
        public JsonResult ListarCondicionPostulante(int? anio, int? mes, int? dia, int? tipoDonacionId, int? estadoEvalId, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarCondicionPostulante(anio, mes, dia, tipoDonacionId, estadoEvalId, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoMuestrasEvaluadas()
        {
            return View();
        }
        public JsonResult ListarMuestrasEvaluadas(int? anio, int? mes, int? dia, int? tipoDonacionId, int? estadoMuestraId, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var bMuestra = default(bool?);
            if (estadoMuestraId != null)
            {
                if (estadoMuestraId == 1)
                    bMuestra = true;
                else
                    bMuestra = false;
            }
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarMuestrasEvaluadas(anio, mes, dia, tipoDonacionId, bMuestra, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoReactividadMuestras()
        {
            return View();
        }
        public JsonResult ListarReactividadMuestras(int? anio, int? mes, int? dia, int? tipoDonacionId, int? estadoMuestraId, string tipoPrueba, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var bMuestra = default(bool?);
            if (estadoMuestraId != null)
            {
                if (estadoMuestraId == 1)
                    bMuestra = true;
                else
                    bMuestra = false;
            }
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarReactividadMuestras(anio, mes, dia, tipoDonacionId, bMuestra, tipoPrueba, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<BSAnalisis>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoUnidadesAptas()
        {
            return View();
        }
        public JsonResult ListarUnidadesAptas(int? anio, int? mes, int? dia, int? tipoDonacionId, int? tipoPostulanteId, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var bPrimeraDonacion = default(bool?);
            if (tipoPostulanteId != null)
            {
                if (tipoPostulanteId == 1)
                    bPrimeraDonacion = true;
                else
                    bPrimeraDonacion = false;
            }
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarUnidadesAptas(anio, mes, dia, tipoDonacionId, bPrimeraDonacion, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoUnidadesDespachadas()
        {
            return View();
        }
        public JsonResult ListarUnidadesDespachadas(int? anio, int? mes, int? dia, int? hemocomponenteId, int? tipoEntregaId, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarUnidadesDespachadas(anio, mes, dia, hemocomponenteId, tipoEntregaId, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<BSAnalisis>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListadoUnidadesEliminadas()
        {
            return View();
        }
        public JsonResult ListarUnidadesEliminadas(int? anio, int? mes, int? grupoId, int? factorId, int? tipoEliminacionId, int? hemocomponenteId, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarUnidadesEliminadas(anio, mes, grupoId, factorId, tipoEliminacionId, hemocomponenteId, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<BSFraccionamiento>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ObtenerEstadisticaPronahebas(int? anio, int? mes)
        {
            try
            {
                var ahora = DateTime.Now;
                anio = anio ?? ahora.Year;

                // Mes vacío significa todo el año. PRONAHEBAS no filtra por día.
                if (anio < 2000 || anio > ahora.Year + 1 || (mes.HasValue && (mes < 1 || mes > 12)))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Los filtros seleccionados no son válidos."
                    }, JsonRequestBehavior.AllowGet);
                }

                var reporte = ServiceManager<PostulanteSvc>.Provider.ReporteEstadisticaPronH(anio, mes, null);

                return Json(new
                {
                    success = true,
                    filters = new { anio, mes },
                    data = reporte
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "No fue posible cargar la estadística del período seleccionado. Inténtalo nuevamente."
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult ObtenerTendenciaPronahebas(int? anio, int? mes)
        {
            try
            {
                var ahora = DateTime.Now;
                anio = anio ?? ahora.Year;
                if (anio < 2000 || anio > ahora.Year + 1 || (mes.HasValue && (mes < 1 || mes > 12)))
                {
                    return Json(new { success = false, message = "Los filtros seleccionados no son válidos." }, JsonRequestBehavior.AllowGet);
                }

                var cacheKey = string.Format("pronahebas-tendencia-{0}-{1}", anio.Value, mes ?? 0);
                var tendencia = HttpRuntime.Cache[cacheKey] as List<ReporteTendenciaPronH>;
                if (tendencia == null)
                {
                    tendencia = ServiceManager<PostulanteSvc>.Provider.ObtenerTendenciaPronahebas(anio.Value, mes, null);
                    HttpRuntime.Cache.Insert(cacheKey, tendencia, null, DateTime.Now.AddMinutes(2), System.Web.Caching.Cache.NoSlidingExpiration);
                }

                return Json(new
                {
                    success = true,
                    granularity = !mes.HasValue ? "monthly" : "weekly",
                    filters = new { anio, mes },
                    data = tendencia
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "No fue posible cargar la tendencia del período seleccionado. Inténtalo nuevamente." }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EstadisticaPronahebas()
        {
            return View();
        }
    }
}
