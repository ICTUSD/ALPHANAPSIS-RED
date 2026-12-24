using CLINICA.BancoSangre.Documentos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace CLINICA.BancoSangre.Web.Handler
{
    /// <summary>
    /// Summary description for DocumentManager
    /// </summary>
    public class DocumentManager : IHttpHandler, IRequiresSessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            if (context.Session == null || context.Session["LoginUsuario"] == null || context.Session["UsuarioId"] == null)
            {
                ResponderError(context, 401, "Tu sesión ha expirado. Inicia sesión nuevamente.");
                return;
            }

            var strTipoReporte = context.Request["idTipoReporte"];
            int idTipoReporte;
            if (!int.TryParse(strTipoReporte, out idTipoReporte) || !Enum.IsDefined(typeof(TipoReporte), idTipoReporte))
            {
                ResponderError(context, 400, "El tipo de documento solicitado no es válido.");
                return;
            }

            var tipoReporte = (TipoReporte)idTipoReporte;
            var usuarioId = Convert.ToInt32(context.Session["UsuarioId"]);
            var opciones = new MetodosUtiles().ObtenerOpcionesUsuario(usuarioId);
            if (!TienePermisoReporte(tipoReporte, opciones))
            {
                ResponderError(context, 403, "No tienes permisos para descargar este documento.");
                return;
            }

            switch (tipoReporte)
            {
                    case TipoReporte.CartaBS:
                        GenerarCarta(context);
                        break;
                    case TipoReporte.ReporteDonantes:
                        GenerarReporteDonantes(context);
                        break;
                    case TipoReporte.ReporteDonantesPorReceptor:
                        GenerarReporteDonantesPoReceptor(context);
                        break;
                    case TipoReporte.ReporteHemocomponente:
                        GenerarReporteHemocomponente(context);
                        break;
                    case TipoReporte.ReporteStockHemocomponente:
                        GenerarReporteStockHemocomponente(context);
                        break;
                    case TipoReporte.ReporteSalidaReceptor:
                        GenerarReporteSalidaReceptor(context);
                        break;
                    case TipoReporte.ReporteDevolucionReceptor:
                        GenerarReporteDevolucionReceptor(context);
                        break;
                    case TipoReporte.ReporteTrazabilidadTamizaje:
                        GenerarReporteTrazabilidadTamizaje(context);
                        break;
                    case TipoReporte.CartaResultadoTamizaje:
                        GenerarCartaResultadoTam(context);
                        break;
                    case TipoReporte.CartaDescansoMedicoExtraccion:
                        GenerarCartaDescansoMedico(context);
                        break;
                    case TipoReporte.ReporteHemocomponenteTransfusion:
                        GenerarReporteHemocomponentesTransfundidos(context);
                        break;
                    case TipoReporte.ReporteTrazabilidadHemocomponente:
                        GenerarReporteTrazabilidadHemo(context);
                        break;
                    case TipoReporte.ReporteCondicionPostulante:
                        GenerarReporteCondicionPostulante(context);
                        break;
                    case TipoReporte.ReporteCondicionPostulanteRes:
                        GenerarReporteCondicionPostulanteRes(context);
                        break;
                    case TipoReporte.ReporteMuestrasEvaluadas:
                        GenerarReporteMuestraEvaluada(context);
                        break;
                    case TipoReporte.ReporteReactividadMuestras:
                        GenerarReporteReactividadMuestra(context);
                        break;
                    case TipoReporte.ReporteUnidadesAptas:
                        GenerarReporteUnidadesAptas(context);
                        break;
                    case TipoReporte.ReporteUnidadesDespachadas:
                        GenerarReporteUnidadesDespachadas(context);
                        break;
                    case TipoReporte.ReporteUnidadesEliminadas:
                        GenerarReporteUnidadesEliminadas(context);
                        break;
                    case TipoReporte.ReportePronHDonacionSangre:
                        GenerarReportePronHDonacionSangre(context);
                        break;
                    case TipoReporte.ReporteConsultaDonantes:
                        GenerarReporteConsultaDonantes(context);
                        break;
                    default:
                        break;
            }
        }

        private static bool TienePermisoReporte(TipoReporte tipoReporte, IEnumerable<Opcion> opciones)
        {
            switch (tipoReporte)
            {
                case TipoReporte.CartaBS:
                    return TieneAlgunaRuta(opciones,
                        "~/BSAnalisis/ExtraccionHD", "~/BSAnalisis/TamizajeHD", "~/BSAnalisis/TamizajeGlobal");
                case TipoReporte.CartaResultadoTamizaje:
                    return TieneAlgunaRuta(opciones,
                        "~/BSAnalisis/ExtraccionHD", "~/BSAnalisis/TamizajeHD", "~/BSAnalisis/TamizajeGlobal",
                        "~/Postulante/RegistroPostHD", "~/Postulante/PostulanteADMBS");
                case TipoReporte.CartaDescansoMedicoExtraccion:
                    return TieneAlgunaRuta(opciones, "~/BSAnalisis/ExtraccionHD");
                case TipoReporte.ReporteDonantes:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoDonantes");
                case TipoReporte.ReporteDonantesPorReceptor:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoPostulantesPorReceptor");
                case TipoReporte.ReporteHemocomponente:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoHemoComponentesVencidos");
                case TipoReporte.ReporteStockHemocomponente:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoStockHemoComponentes");
                case TipoReporte.ReporteSalidaReceptor:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoReceptorSalida");
                case TipoReporte.ReporteDevolucionReceptor:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoReceptorDevolucion");
                case TipoReporte.ReporteTrazabilidadTamizaje:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoTrazabilidadTamizaje");
                case TipoReporte.ReporteHemocomponenteTransfusion:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoHemocomponentesTransfundidos");
                case TipoReporte.ReporteTrazabilidadHemocomponente:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoTrazabilidadHemocomponentes");
                case TipoReporte.ReporteCondicionPostulante:
                case TipoReporte.ReporteCondicionPostulanteRes:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoCondicionPostulante");
                case TipoReporte.ReporteMuestrasEvaluadas:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoMuestrasEvaluadas");
                case TipoReporte.ReporteReactividadMuestras:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoReactividadMuestras");
                case TipoReporte.ReporteUnidadesAptas:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoUnidadesAptas");
                case TipoReporte.ReporteUnidadesDespachadas:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoUnidadesDespachadas");
                case TipoReporte.ReporteUnidadesEliminadas:
                    return TieneAlgunaRuta(opciones, "~/Reportes/ListadoUnidadesEliminadas");
                case TipoReporte.ReportePronHDonacionSangre:
                    return TieneAlgunaRuta(opciones, "~/Reportes/EstadisticaPronahebas");
                case TipoReporte.ReporteConsultaDonantes:
                    return TieneAlgunaRuta(opciones, "~/Postulante/ConsultaDonantes");
                default:
                    return false;
            }
        }

        private static bool TieneAlgunaRuta(IEnumerable<Opcion> opciones, params string[] rutas)
        {
            return rutas.Any(ruta => AutorizacionPermisos.TieneRuta(opciones, ruta));
        }

        private static void ResponderError(HttpContext context, int estado, string mensaje)
        {
            context.Response.Clear();
            context.Response.StatusCode = estado;
            if (estado == 401)
                context.Response.SuppressFormsAuthenticationRedirect = true;
            context.Response.TrySkipIisCustomErrors = true;
            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.Write(mensaje);
        }

        public void GenerarCarta(HttpContext context)
        {
            var analisisId = default(int);
            var stranalisisId = context.Request["analisisId"];
            if (!string.IsNullOrEmpty(stranalisisId))
                analisisId = int.Parse(stranalisisId);
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ObtenerAnalisisEvaluacion(analisisId);
            var bytes = GeneraCarta.GenerarWord(registros.Postulante.NombreCompleto, registros.Postulante.NumeroDocumento, registros.Receptor.NombreCompleto);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("Carta_{0}.docx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/vnd.ms-word");
        }

        public void GenerarCartaResultadoTam(HttpContext context)
        {
            var analisisId = default(int);
            var stranalisisId = context.Request["analisisId"];
            if (!string.IsNullOrEmpty(stranalisisId))
                analisisId = int.Parse(stranalisisId);
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ObtenerResultadoTamizaje(analisisId);
            var bytes = GeneraCarta.GenerarWordResultadoTamizaje(registros);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("CartaResultadoTam_{0}.docx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/vnd.ms-word");
        }

        public void GenerarCartaDescansoMedico(HttpContext context)
        {
            var analisisId = default(int);
            var stranalisisId = context.Request["analisisId"];
            if (!string.IsNullOrEmpty(stranalisisId))
                analisisId = int.Parse(stranalisisId);
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ObtenerAnalisis(analisisId);
            var bytes = GeneraCarta.GenerarWordDescansoMedico(registros.NombrePostulante, registros.NumeroDocumento, (int)registros.NroHoras);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("CartaDescansoMedico_{0}.docx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/vnd.ms-word");
        }

        public void GenerarReporteDonantes(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strdonante = context.Request["donante"];
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);

            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (strdonante == "")
                strdonante = null;


            int nroTotalRegistros;
            var donantes = ServiceManager<PostulanteSvc>.Provider.ListarDonantes(strdonante,  anio, mes, 1, int.MaxValue, "", "", out nroTotalRegistros);
            donantes.Add(new Evaluacion() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteListadoDonantes(donantes);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoDonantes_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteConsultaDonantes(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strdonante = context.Request["donante"];
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);

            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (strdonante == "")
                strdonante = null;


            int nroTotalRegistros;
            var donantes = ServiceManager<PostulanteSvc>.Provider.ConsultaDonantes(strdonante, anio, mes, 1, int.MaxValue, "", "", out nroTotalRegistros);
            donantes.Add(new QryConsultaDonates() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteConsultaDonantes(donantes);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ConsultaDonantes_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteDonantesPoReceptor(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var receptor = "";
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strreceptor = context.Request["receptor"];
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);

            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);

            if (!string.IsNullOrEmpty(strreceptor))
                receptor = strreceptor;
            else
                receptor = null;


            int nroTotalRegistros;
            var donantes = ServiceManager<PostulanteSvc>.Provider.ListarDonantesPoReceptor(receptor, anio, mes, 1, int.MaxValue, "", "", out nroTotalRegistros);
            donantes.Add(new Evaluacion() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteListadoDonantesPorReceptor(donantes);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoDonantesPorReceptor_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void DescargarArchivo(byte[] archivoBytes, string nomArchivoDescarga, string contentType)
        {

            try
            {
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("Content-Length", archivoBytes.Length.ToString());
                HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}", nomArchivoDescarga));
                HttpContext.Current.Response.ContentType = contentType;
                HttpContext.Current.Response.OutputStream.Write(archivoBytes, 0, archivoBytes.Length);
                HttpContext.Current.Response.Flush();
                HttpContext.Current.Response.End();
            }
            catch
            {

            }
        }

        public void GenerarReporteHemocomponente(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?); 
            var HemocomponenteId = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strestado = context.Request["estado"];
            var strhemo = context.Request["HemocomponenteId"];

            if (!string.IsNullOrEmpty(strhemo))
                HemocomponenteId = int.Parse(strhemo);

            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);

            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);

            if (string.IsNullOrEmpty(strestado))
                strestado = null;


            int nroTotalRegistros;
            var fraccionamientos = ServiceManager<FraccionamientoSvc>.Provider.ListarFraccionamiento(HemocomponenteId,strestado, anio, mes, 1, int.MaxValue, "", "", out nroTotalRegistros);
            fraccionamientos.Add(new BSFraccionamiento() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteHemocomponentes(fraccionamientos);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoHemocomponentes_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteStockHemocomponente(HttpContext context)
        {
            var grupoId = default(int?);
            var hemoId = default(int?);
            var anio = default(int?);
            var mes = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var grupo = context.Request["grupoId"];
            var hemo = context.Request["hemoId"];
            var strestado = context.Request["estado"];

            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);

            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);

            if (!string.IsNullOrEmpty(grupo))
                grupoId = int.Parse(grupo);

            if (!string.IsNullOrEmpty(hemo))
                hemoId = int.Parse(hemo);

            if (string.IsNullOrEmpty(strestado))
                strestado = null;


            int nroTotalRegistros;
            var almacenRegistro = ServiceManager<AlmacenHemocomponenteSvc>.Provider.ListarStockHemocomponente(anio, mes, grupoId, hemoId, strestado, 1, int.MaxValue, "", "", out nroTotalRegistros);
            almacenRegistro.Add(new AlmacenRegistro() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteStockHemocomponentes(almacenRegistro);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoStockHemocomponentes_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteSalidaReceptor(HttpContext context)
        {
            var receptorId = default(int?);
            var anio = default(int?);
            var mes = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var receptor = context.Request["receptorId"];

            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);

            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);

            if (!string.IsNullOrEmpty(receptor))
                receptorId = int.Parse(receptor);


            int nroTotalRegistros;
            var receptorMovimiento = ServiceManager<ReceptorSvc>.Provider.ListarRepSalidaReceptor(anio, mes, receptorId, 1, int.MaxValue, "", "", out nroTotalRegistros);
            receptorMovimiento.Add(new ReceptorMovimiento() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            //receptorMovimiento.Add(new Receptor() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteSalidaReceptor(receptorMovimiento);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoReceptorSalida_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteDevolucionReceptor(HttpContext context)
        {
            var receptorId = default(int?);
            var anio = default(int?);
            var mes = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var receptor = context.Request["receptorId"];

            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);

            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);

            if (!string.IsNullOrEmpty(receptor))
                receptorId = int.Parse(receptor);


            int nroTotalRegistros;
            var receptorMovimiento = ServiceManager<ReceptorSvc>.Provider.ListarRepDevolucionReceptor(anio, mes, receptorId, 1, int.MaxValue, "", "", out nroTotalRegistros);
            receptorMovimiento.Add(new ReceptorMovimiento() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteDevolucionReceptor(receptorMovimiento);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoReceptorReposicion_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteTrazabilidadTamizaje(HttpContext context)
        {
            var receptorId = default(int?);
            var grupoId = default(int?);
            var hemoId = default(int?);
            var anio = default(int?);
            var mes = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var grupo = context.Request["grupoId"];
            var nroLote = context.Request["nroLote"];
            var hemo = context.Request["hemoId"];
            var receptor = context.Request["receptorId"];
            var busquedaGeneral = context.Request["busquedaGeneral"];

            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(receptor))
                receptorId = int.Parse(receptor);

            if (!string.IsNullOrEmpty(grupo))
                grupoId = int.Parse(grupo);

            if (string.IsNullOrEmpty(nroLote))
                nroLote = null;

            if (!string.IsNullOrEmpty(hemo))
                hemoId = int.Parse(hemo);

            int nroTotalRegistros;
            var trazabilidadTamizaje = ServiceManager<BSAnalisisSvc>.Provider.ListarTrazabilidadTamizaje(anio, mes, nroLote, grupoId, hemoId, receptorId, busquedaGeneral, 1, int.MaxValue, "", "", out nroTotalRegistros);
            trazabilidadTamizaje.Add(new BSAnalisis() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteTrazabilidadTamizaje(trazabilidadTamizaje);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoTrazabilidadTamizaje_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteHemocomponentesTransfundidos(HttpContext context)
        {
            var grupoId = default(int?);
            var hemoId = default(int?);
            var anio = default(int?);
            var mes = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var grupo = context.Request["grupoId"];
            var nroLote = context.Request["nroLote"];
            var hemo = context.Request["hemoId"];

            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(grupo))
                grupoId = int.Parse(grupo);

            if (string.IsNullOrEmpty(nroLote))
                nroLote = null;

            if (!string.IsNullOrEmpty(hemo))
                hemoId = int.Parse(hemo);

            int nroTotalRegistros;
            var trazabilidadTamizaje = ServiceManager<BSAnalisisSvc>.Provider.ListarHemocomponentesTransfundidos(anio, mes, nroLote, grupoId, hemoId, 1, int.MaxValue, "", "", out nroTotalRegistros);
            trazabilidadTamizaje.Add(new BSAnalisis() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteHemocomponentesTransfundidos(trazabilidadTamizaje);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoHemoTransfundido_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteTrazabilidadHemo(HttpContext context)
        {
            var receptorId = default(int?);
            var postulanteId = default(int?);
            var grupoId = default(int?);
            var hemoId = default(int?);
            var anio = default(int?);
            var mes = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var grupo = context.Request["grupoId"];
            var nroLote = context.Request["nroLote"];
            var hemo = context.Request["HemocomponenteId"];
            var receptor = context.Request["receptorId"];
            var postulante = context.Request["postulanteId"];
            var busquedaGeneral = context.Request["busquedaGeneral"];

            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(receptor))
                receptorId = int.Parse(receptor);

            if (!string.IsNullOrEmpty(postulante))
                postulanteId = int.Parse(postulante);

            if (!string.IsNullOrEmpty(grupo))
                grupoId = int.Parse(grupo);

            if (string.IsNullOrEmpty(nroLote))
                nroLote = null;

            if (!string.IsNullOrEmpty(hemo))
                hemoId = int.Parse(hemo);

            int nroTotalRegistros;
            var trazabilidadHemo = ServiceManager<BSAnalisisSvc>.Provider.ListarTrazabilidadHemocomponentes(anio, mes, nroLote, grupoId, hemoId, receptorId, postulanteId, busquedaGeneral, 1, int.MaxValue, "", "", out nroTotalRegistros);
            trazabilidadHemo.Add(new BSAnalisis() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteTrazabilidadHemo(trazabilidadHemo);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoTrazabilidadHemo_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteCondicionPostulante(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var dia = default(int?);
            var tipoDonacionId = default(int?);
            var estadoEvalId = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strdia = context.Request["dia"];
            var strtipoDonacion = context.Request["tipoDonacionId"];
            var strestadoEval = context.Request["estadoEvalId"]; 
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(strdia))
                dia = int.Parse(strdia);
            if (!string.IsNullOrEmpty(strestadoEval))
                estadoEvalId = int.Parse(strestadoEval);
            if (!string.IsNullOrEmpty(strtipoDonacion))
                tipoDonacionId = int.Parse(strtipoDonacion);



            int nroTotalRegistros;
            var donantes = ServiceManager<PostulanteSvc>.Provider.ListarCondicionPostulante(anio, mes, dia, tipoDonacionId, estadoEvalId, 1, int.MaxValue, "", "", out nroTotalRegistros);
            donantes.Add(new Evaluacion() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteListadoCondicionPostulante(donantes);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoCondicionPostulante_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteCondicionPostulanteRes(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var dia = default(int?);
            var tipoDonacionId = default(int?);
            var estadoEvalId = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strdia = context.Request["dia"];
            var strtipoDonacion = context.Request["tipoDonacionId"];
            var strestadoEval = context.Request["estadoEvalId"];
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(strdia))
                dia = int.Parse(strdia);
            if (!string.IsNullOrEmpty(strestadoEval))
                estadoEvalId = int.Parse(strestadoEval);
            if (!string.IsNullOrEmpty(strtipoDonacion))
                tipoDonacionId = int.Parse(strtipoDonacion);
            
            var donantes = ServiceManager<PostulanteSvc>.Provider.ReporteCodicionPostulante(anio, mes, dia);

            var bytes = new ReportesExcel().ReporteListadoCondicionPostulantexEdad(donantes);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoCondicionPostulanteRes_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteMuestraEvaluada(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var dia = default(int?);
            var tipoDonacionId = default(int?);
            var bMuestra = default(bool?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strdia = context.Request["dia"];
            var strtipoDonacion = context.Request["tipoDonacionId"];
            var strestadoMuestra = context.Request["estadoMuestraId"];
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(strdia))
                dia = int.Parse(strdia);
            if (!string.IsNullOrEmpty(strestadoMuestra))
            {
                var dato = int.Parse(strestadoMuestra);
                if (dato == 1)
                    bMuestra = true;
                else
                    bMuestra = false;
            }
            if (!string.IsNullOrEmpty(strtipoDonacion))
                tipoDonacionId = int.Parse(strtipoDonacion);

            int nroTotalRegistros;
            var donantes = ServiceManager<PostulanteSvc>.Provider.ListarMuestrasEvaluadas(anio, mes, dia, tipoDonacionId, bMuestra, 1, int.MaxValue, "", "", out nroTotalRegistros);
            donantes.Add(new Evaluacion() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteListadoMuestraEvaluada(donantes);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoMuestrasEvaluadas_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteReactividadMuestra(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var dia = default(int?);
            var tipoDonacionId = default(int?);
            var bMuestra = default(bool?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strdia = context.Request["dia"];
            var strtipoDonacion = context.Request["tipoDonacionId"];
            var strestadoMuestra = context.Request["estadoMuestraId"];
            var strtipoPrueba = context.Request["tipoPrueba"];
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(strdia))
                dia = int.Parse(strdia);
            if (!string.IsNullOrEmpty(strestadoMuestra))
            {
                var dato = int.Parse(strestadoMuestra);
                if (dato == 1)
                    bMuestra = true;
                else
                    bMuestra = false;
            }
            if (!string.IsNullOrEmpty(strtipoDonacion))
                tipoDonacionId = int.Parse(strtipoDonacion);



            int nroTotalRegistros;
            var reactividad = ServiceManager<BSAnalisisSvc>.Provider.ListarReactividadMuestras(anio, mes, dia, tipoDonacionId, bMuestra, strtipoPrueba, 1, int.MaxValue, "", "", out nroTotalRegistros);
            reactividad.Add(new BSAnalisis() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteListadoReactividadMuestra(reactividad);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoReactividadMuestras_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteUnidadesAptas(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var dia = default(int?);
            var tipoDonacionId = default(int?);
            var bPrimeraDonacion = default(bool?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strdia = context.Request["dia"];
            var strtipoDonacion = context.Request["tipoDonacionId"];
            var strtipoPostunate = context.Request["tipoPostulanteId"];
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(strdia))
                dia = int.Parse(strdia);
            if (!string.IsNullOrEmpty(strtipoPostunate))
            {
                var dato = int.Parse(strtipoPostunate);
                if (dato == 1)
                    bPrimeraDonacion = true;
                else
                    bPrimeraDonacion = false;
            }
            if (!string.IsNullOrEmpty(strtipoDonacion))
                tipoDonacionId = int.Parse(strtipoDonacion);

            int nroTotalRegistros;
            var donantes = ServiceManager<PostulanteSvc>.Provider.ListarUnidadesAptas(anio, mes, dia, tipoDonacionId, bPrimeraDonacion, 1, int.MaxValue, "", "", out nroTotalRegistros);
            donantes.Add(new Evaluacion() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteListadoUnidadesAptas(donantes);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoUnidadesAptas_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteUnidadesDespachadas(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var dia = default(int?);
            var hemocomponenteIdId = default(int?);
            var tipoEntregaId = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strdia = context.Request["dia"];
            var strHemocomponenteId = context.Request["hemocomponenteId"];
            var strtipoEntregaId = context.Request["tipoEntregaId"];
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(strdia))
                dia = int.Parse(strdia);
            if (!string.IsNullOrEmpty(strtipoEntregaId))
                tipoEntregaId = int.Parse(strtipoEntregaId);
            if (!string.IsNullOrEmpty(strHemocomponenteId))
                hemocomponenteIdId = int.Parse(strHemocomponenteId);

            int nroTotalRegistros;
            var donantes = ServiceManager<BSAnalisisSvc>.Provider.ListarUnidadesDespachadas(anio, mes, dia, hemocomponenteIdId, tipoEntregaId, 1, int.MaxValue, "", "", out nroTotalRegistros);
            donantes.Add(new BSAnalisis() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteListadoUnidadesDespachadas(donantes);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoUnidadesDespachadas_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReporteUnidadesEliminadas(HttpContext context)
        {
            var anio = default(int?);
            var mes = default(int?);
            var grupoId = default(int?);
            var factorId = default(int?);
            var tipoEliminacionId = default(int?);
            var hemocomponenteIdId = default(int?);
            var stranio = context.Request["anio"];
            var strmes = context.Request["mes"];
            var strgrupoId = context.Request["grupoId"];
            var strfactorId = context.Request["factorId"];
            var strtipoEliminacionId = context.Request["tipoEliminacionId"];
            var strHemocomponenteId = context.Request["hemocomponenteId"];
            if (!string.IsNullOrEmpty(stranio))
                anio = int.Parse(stranio);
            if (!string.IsNullOrEmpty(strmes))
                mes = int.Parse(strmes);
            if (!string.IsNullOrEmpty(strfactorId))
                factorId = int.Parse(strfactorId);
            if (!string.IsNullOrEmpty(strgrupoId))
                grupoId = int.Parse(strgrupoId);
            if (!string.IsNullOrEmpty(strtipoEliminacionId))
                tipoEliminacionId = int.Parse(strtipoEliminacionId);
            if (!string.IsNullOrEmpty(strHemocomponenteId))
                hemocomponenteIdId = int.Parse(strHemocomponenteId);

            int nroTotalRegistros;
            var unidEli = ServiceManager<BSAnalisisSvc>.Provider.ListarUnidadesEliminadas(anio, mes, grupoId, factorId, tipoEliminacionId, hemocomponenteIdId, 1, int.MaxValue, "", "", out nroTotalRegistros);
            unidEli.Add(new BSFraccionamiento() { TotalRegistros = new TotalRegistros() { NroRegistros = nroTotalRegistros } });
            var bytes = new ReportesExcel().ReporteListadoUnidadesEliminadas(unidEli);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("ListadoUnidadesEliminadas_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/xlsx");
        }

        public void GenerarReportePronHDonacionSangre(HttpContext context)
        {
            var anio = ObtenerEnteroOpcional(context, "anio");
            var mes = ObtenerEnteroOpcional(context, "mes");
            var dia = ObtenerEnteroOpcional(context, "dia");

            var ahora = DateTime.Now;
            var tieneAnio = !string.IsNullOrWhiteSpace(context.Request["anio"]);
            var tieneMes = !string.IsNullOrWhiteSpace(context.Request["mes"]);
            var tieneDia = !string.IsNullOrWhiteSpace(context.Request["dia"]);

            anio = anio ?? ahora.Year;
            if (!tieneAnio && !tieneMes && !tieneDia)
            {
                mes = ahora.Month;
            }
            else if (!mes.HasValue)
            {
                // Mes vacío representa todos los meses del año seleccionado.
                dia = null;
            }

            if (anio < 2000 || anio > ahora.Year + 1 || (mes.HasValue && (mes < 1 || mes > 12)) || (dia.HasValue && (dia < 1 || dia > DateTime.DaysInMonth(anio.Value, mes.Value))))
            {
                throw new HttpException(400, "Los filtros seleccionados no son válidos.");
            }

            var donantes = ServiceManager<PostulanteSvc>.Provider.ReporteEstadisticaPronH(anio, mes, dia);

            var bytes = new ReportesExcel().ReportePronHDonacionSangre(donantes);
            var fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nomArchivo = string.Format("EstadisticaPronahebas_{0}.xlsx", fechaActual);
            DescargarArchivo(bytes, nomArchivo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        private int? ObtenerEnteroOpcional(HttpContext context, string nombreParametro)
        {
            int valor;
            return int.TryParse(context.Request[nombreParametro], out valor) ? (int?)valor : null;
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}
