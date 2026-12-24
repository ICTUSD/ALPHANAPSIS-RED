using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using System;
using System.Linq;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    /// <summary>
    /// Punto de entrada del módulo de trazabilidad.
    /// Durante esta primera etapa reutiliza la experiencia y las consultas de Receptores;
    /// la fuente de datos podrá separarse sin cambiar la ruta pública del módulo.
    /// </summary>
    public class TrazabilidadController : Base
    {
        public ActionResult TrazabilidadHD()
        {
            ViewBag.EsModuloTrazabilidad = true;
            return View("~/Views/Receptor/ReceptorHD.cshtml");
        }

        /// <summary>
        /// Vista de consulta integral para la trazabilidad de un receptor.
        /// Mantiene el historial fuera de un modal para que las tablas y sus
        /// detalles puedan consultarse con el espacio necesario.
        /// </summary>
        public ActionResult TrazabilidadDetalle(int id)
        {
            Receptor receptor = ServiceManager<ReceptorSvc>.Provider.ObtenerReceptor(id);

            if (receptor == null)
            {
                return RedirectToAction("TrazabilidadHD");
            }

            ViewBag.GrupoSanguineo = receptor.GrupoId.HasValue
                ? ServiceManager<GrupoSvc>.Provider.ObtenerGrupo(receptor.GrupoId.Value).Nombre
                : "No registrado";
            ViewBag.FactorSanguineo = receptor.FactorId.HasValue
                ? ServiceManager<FactorSvc>.Provider.ObtenerFactor(receptor.FactorId.Value).Nombre
                : "";
            ViewBag.TipoDocumento = receptor.TipoDocumentoId.HasValue
                ? ServiceManager<TipoDocumentoSvc>.Provider.ObtenerTipoDocumento(receptor.TipoDocumentoId.Value).Nombre
                : "Documento";

            return View(receptor);
        }

        /// <summary>
        /// Recupera el recorrido integral de las unidades entregadas al receptor.
        /// Reutiliza la misma consulta del reporte de trazabilidad, pero se expone
        /// dentro del mÃ³dulo para no requerir permisos adicionales de Reportes.
        /// </summary>
        public JsonResult ListarHistorialIntegral(int id, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarTrazabilidadHemocomponentes(
                null,
                null,
                null,
                null,
                null,
                id,
                null,
                null,
                pageNumber,
                pageSize,
                sortName,
                sortOrder,
                out nroTotalRegistros);

            var datos = new jPagination<BSAnalisis>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Obtiene los hemocomponentes fraccionados de la unidad seleccionada,
        /// incluidos sus datos de almacenamiento para el detalle integral.
        /// </summary>
        [HttpPost]
        public JsonResult ListarHemocomponentesUnidad(int evaluacionId, int bsAnalisisId)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemoAlmacenar(
                evaluacionId,
                bsAnalisisId,
                1,
                50,
                "CodigoHemocomponente",
                "asc",
                out nroTotalRegistros);

            var datos = new jPagination<ListarAlmacenamientoFracc>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Devuelve exclusivamente los siete marcadores de tamizaje de una unidad
        /// para la consulta de trazabilidad. Los marcadores no realizados se
        /// representan vacíos; no existe el estado "Indeterminado".
        /// </summary>
        [HttpPost]
        public JsonResult ObtenerDetalleTamizaje(int bsAnalisisId)
        {
            var analisis = ServiceManager<BSAnalisisSvc>.Provider.ObtenerAnalisis(bsAnalisisId);
            Func<bool?, string> resultado = valor => !valor.HasValue
                ? string.Empty
                : (valor.Value ? "Reactivo" : "No reactivo");

            if (analisis == null)
            {
                return Json(new
                {
                    realizado = false,
                    fechaTamizaje = string.Empty,
                    resultado = string.Empty,
                    marcadores = new object[0]
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                realizado = analisis.FechaTamizaje.HasValue,
                fechaTamizaje = analisis.FechaTamizajeStr,
                resultado = analisis.TamizajeAptoStr,
                marcadores = new[]
                {
                    new { nombre = "Anti VIH I/II", resultado = resultado(analisis.TamizajeAntiVIH) },
                    new { nombre = "Anti VHC", resultado = resultado(analisis.TamizajeAntiVHC) },
                    new { nombre = "Anti HTLV I/II", resultado = resultado(analisis.TamizajeAntiHTLV) },
                    new { nombre = "Anti Core VHB", resultado = resultado(analisis.TamizajeAntiCoreVHB) },
                    new { nombre = "Anti Chagas", resultado = resultado(analisis.TamizajeAntiChagas) },
                    new { nombre = "Sifilis", resultado = resultado(analisis.TamizajeSifilis) },
                    new { nombre = "HBsAg", resultado = resultado(analisis.TamizajeHBSAg) }
                }
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Centraliza el detalle de un lote de donación para poder abrirlo desde
        /// donantes, receptores y compatibilidad sin duplicar consultas ni perder
        /// hemocomponentes que todavía no tienen salida.
        /// </summary>
        [HttpPost]
        public JsonResult ObtenerDetalleLoteDonante(string documento, string lote, int? evaluacionId)
        {
            documento = String.IsNullOrWhiteSpace(documento) ? String.Empty : documento.Trim();
            lote = String.IsNullOrWhiteSpace(lote) ? String.Empty : lote.Trim();

            if (String.IsNullOrWhiteSpace(documento) || (String.IsNullOrWhiteSpace(lote) && !evaluacionId.HasValue))
            {
                return Json(new { success = false, message = "No se recibió el donante, lote o evaluación seleccionada.", rows = new object[0] }, JsonRequestBehavior.AllowGet);
            }

            var totalTrazas = 0;
            var trazas = String.IsNullOrWhiteSpace(lote)
                ? Enumerable.Empty<BSAnalisis>().ToList()
                : ServiceManager<BSAnalisisSvc>.Provider.ListarTrazabilidadDonante(
                    documento, lote, 1, 100, "AbreviaturaHemo", "asc", out totalTrazas);

            var totalHistorial = 0;
            var historial = ServiceManager<PostulanteSvc>.Provider.ListarHistorialClinicoDonante(
                documento, 1, 250, out totalHistorial);
            var contexto = evaluacionId.HasValue
                ? historial.FirstOrDefault(x => x.EvaluacionId == evaluacionId.Value)
                : historial.FirstOrDefault(x => String.Equals(x.Lote ?? String.Empty, lote, StringComparison.OrdinalIgnoreCase));
            var principal = trazas.FirstOrDefault();
            var evaluacion = evaluacionId.HasValue
                ? ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion(evaluacionId.Value)
                : (contexto == null ? null : ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion(contexto.EvaluacionId));

            if (principal == null && contexto == null && evaluacion == null)
            {
                return Json(new { success = false, message = "No se encontró información para la trazabilidad seleccionada.", rows = new object[0] }, JsonRequestBehavior.AllowGet);
            }

            var loteContexto = contexto == null ? lote : contexto.Lote;
            if (String.Equals(loteContexto, "No registrado", StringComparison.OrdinalIgnoreCase)) loteContexto = String.Empty;
            var donante = principal == null ? String.Empty : principal.NombrePostulante;
            if (String.IsNullOrWhiteSpace(donante) && evaluacion != null && evaluacion.Postulante != null)
            {
                donante = String.Format("{0} {1} {2}", evaluacion.Postulante.Nombres, evaluacion.Postulante.ApellidoPaterno, evaluacion.Postulante.ApellidoMaterno).Trim();
            }

            return Json(new
            {
                success = true,
                contexto = new
                {
                    donante = donante,
                    documento = documento,
                    lote = loteContexto,
                    evaluacionId = contexto == null ? (evaluacion == null ? (principal == null ? 0 : principal.EvaluacionId) : evaluacion.EvaluacionId) : contexto.EvaluacionId,
                    codigoEvaluacion = contexto == null
                        ? (evaluacion == null ? (principal == null || principal.Evaluacion == null ? String.Empty : principal.Evaluacion.CodigoEvaluacion) : evaluacion.CodigoEvaluacion)
                        : contexto.CodigoEvaluacion,
                    claseDonante = contexto == null ? String.Empty : contexto.ClaseDonante,
                    tipoDonacion = contexto == null ? String.Empty : contexto.TipoDonacion,
                    parentesco = contexto == null ? String.Empty : contexto.Parentesco,
                    evaluacion = contexto == null ? (evaluacion == null ? String.Empty : evaluacion.EstadoEvaluacionStr) : contexto.EstadoEvaluacion,
                    aceptaDonar = contexto == null ? String.Empty : contexto.AceptaDonar,
                    tamizaje = contexto == null || String.Equals(contexto.ResultadoTamizaje, "Pendiente", StringComparison.OrdinalIgnoreCase)
                        ? String.Empty
                        : contexto.ResultadoTamizaje,
                    restriccion = contexto == null ? String.Empty : contexto.TipoExclusion,
                    reaccion = contexto == null ? String.Empty : contexto.ReaccionVasovagal,
                    observacion = contexto == null ? String.Empty : contexto.Observacion
                },
                rows = trazas
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
