
using CLINICA.BancoSangre.Documentos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class PostulanteController : Base
    {
        // GET: Postulante
        public ActionResult Index()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2017);
            return View(listaPreguntas);
        }

        public ActionResult PostulanteADM()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2017);
            return View(listaPreguntas);
        }

        public ActionResult Registro()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2017);
            return View(listaPreguntas);
        }
        public JsonResult ListarEvaluacionPostulanteADM(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarEvaluacionPostulanteADM(periodo, nombreCompleto, anio, numeroLote, estadoEvaluacionId, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarEvaluacionPostulante(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarEvaluacionPostulante(periodo, nombreCompleto, anio, numeroLote, estadoEvaluacionId, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarTipoEvaluacion()
        {
            var lista = Util.EnumToList<TipoEvaluacion>();
            List<Tuple<int, string>> combo = new List<Tuple<int, string>>();

            foreach (TipoEvaluacion item in lista)
            {
                combo.Add(new Tuple<int, string>((int)item, Utilitarios.Util.GetEnumDescription(item)));
            }
            return Json(combo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarPostulante(Evaluacion evaluacion, List<Protocolo> protocolo)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var nuevaEvluacion = ServiceManager<PostulanteSvc>.Provider.RegistrarPostulante(evaluacion, protocolo, usuario);
            return Json(nuevaEvluacion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarPostulanteNo(Evaluacion evaluacion, List<Protocolo> protocolo)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var nuevaEvluacion = ServiceManager<PostulanteSvc>.Provider.RegistrarPostulanteNo(evaluacion, protocolo, usuario);
            return Json(nuevaEvluacion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarHistoricoDonacion(int id, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarHistoricoDonacion(id, pageNumber, pageSize, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarHistoricoDonacionDet(int tipoDocId, string nroDoc, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarHistoricoDonacionDet(tipoDocId, nroDoc, pageNumber, pageSize, out nroTotalRegistros);
            var datos = new jPagination<ListaEvaluacionHistorico>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerDatosPostulante(int tipoDoc, string nroDoc)
        {
            var dataPost = new Postulante();

            var dataBD = ServiceManager<PostulanteSvc>.Provider.DatosPostulante(tipoDoc, nroDoc);

            if (dataBD == null)
            {
                if (tipoDoc == (int)TipoDocumentoVal.DNI)
                {
                    var dataReniec = ConsultaReniec.ConsultaDataReniec(nroDoc);
                    if (dataReniec.data != null)
                    {
                        dataPost = new Postulante()
                        {
                            Nombres = dataReniec.data.nombres,
                            ApellidoPaterno = dataReniec.data.apellido_paterno,
                            ApellidoMaterno = dataReniec.data.apellido_materno,
                            TipoDocumentoId = (int)TipoDocumentoVal.DNI,
                            NumeroDocumento = dataReniec.data.numero,
                            Domicilio = dataReniec.data.direccion,
                            LugarDomicilio = dataReniec.data.ubigeo_reniec,
                            LugarDomicilioStr = dataReniec.data.departamento + "-" + dataReniec.data.provincia + "-" + dataReniec.data.distrito,
                            LugarDireccion = dataReniec.data.ubigeo_reniec,
                            LugarDireccionStr = dataReniec.data.departamento + "-" + dataReniec.data.provincia + "-" + dataReniec.data.distrito,
                            Sexo = dataReniec.data.sexo

                        };
                        if (!string.IsNullOrEmpty(dataReniec.data.fecha_nacimiento))
                            dataPost.FechaNacimiento = DateTime.Parse(dataReniec.data.fecha_nacimiento);
                    }
                    else
                        dataPost = null;
                }
                else
                    dataPost = null;
            }
            else
            {
                dataPost = new Postulante()
                {
                    PuedeDonar = dataBD.PuedeDonar,
                    PostulanteId = dataBD.PostulanteId,
                    GrupoId = dataBD.GrupoId,
                    FactorId = dataBD.FactorId,
                    TipoDonacionId = dataBD.TipoDonacionId,
                    CodigoPostulante = dataBD.CodigoPostulante,
                    Nombres = dataBD.Nombres,
                    ApellidoPaterno = dataBD.ApellidoPaterno,
                    ApellidoMaterno = dataBD.ApellidoMaterno,
                    FechaNacimiento = dataBD.FechaNacimiento,
                    Sexo = dataBD.Sexo,
                    LugarNacimiento = dataBD.LugarNacimiento,
                    LugarProcedencia = dataBD.LugarProcedencia,
                    CentroTrabajo = dataBD.CentroTrabajo,
                    EstadoCivilId = dataBD.EstadoCivilId,
                    Domicilio = dataBD.Domicilio,
                    Telefono = dataBD.Telefono,
                    Celular = dataBD.Celular,
                    FlagActivo = dataBD.FlagActivo,
                    FlagEliminado = dataBD.FlagEliminado,
                    CreadoPor = dataBD.CreadoPor,
                    FechaCreacion = dataBD.FechaCreacion,
                    ModificadoPor = dataBD.ModificadoPor,
                    FechaModificacion = dataBD.FechaModificacion,
                    Ocupacion = dataBD.Ocupacion,
                    NumeroDocumento = dataBD.NumeroDocumento,
                    TipoDocumentoId = dataBD.TipoDocumentoId,
                    LugarNacimientoStr = dataBD.LugarNacimientoStr,
                    LugarProcedenciaStr = dataBD.LugarProcedenciaStr,
                    LugarDireccion = dataBD.LugarDireccion,
                    LugarDireccionStr = dataBD.LugarDireccionStr,
                    Viaje = dataBD.Viaje,
                    FechaViaje = dataBD.FechaViaje,
                    Permanencia = dataBD.Permanencia,
                    ObservacionViaje = dataBD.ObservacionViaje,
                    Correo = dataBD.Correo
                };

            }
               
        
            return Json(dataPost, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerUltimaEvaluacion(int TipoDocumento, string NumeroDocumento)
        {   
            var evaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerUltimaEvaluacion(TipoDocumento, NumeroDocumento );
            if (evaluacion == null) evaluacion = new UltimaEvaluacionInfo();
            return Json(evaluacion, JsonRequestBehavior.AllowGet);

        }
        public JsonResult ObtenerDatosExclusion(int? evaluacionId)
        {
            var evaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerDatosExclusion(evaluacionId);
            if (evaluacion == null) evaluacion = new Evaluacion();
            return Json(evaluacion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerCorreltivo(int? tipoEvaluacionId)
        {
            var correlativo = 0;
            if (tipoEvaluacionId == null) return Json("", JsonRequestBehavior.AllowGet);
            if (tipoEvaluacionId == (int)TipoEvaluacion.Candidato)
                correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteCandidato();
            else if (tipoEvaluacionId == (int)TipoEvaluacion.Donante)
                correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonante();

            return Json(correlativo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerCorreltivoHD(int? tipoEvaluacionId, int? tipoDonanteId)
        {
            var correlativo = 0;
            var result = "";
            if (tipoEvaluacionId == null) return Json("", JsonRequestBehavior.AllowGet);
            if (tipoEvaluacionId == (int)TipoEvaluacion.Candidato)
                correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteCandidatoHD(tipoDonanteId);
            else if (tipoEvaluacionId == (int)TipoEvaluacion.Donante)
                correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonanteHD(tipoDonanteId);

            if (tipoDonanteId == 2 && tipoEvaluacionId == (int)TipoEvaluacion.Donante)
                result = "AFD" + correlativo.ToString().PadLeft(4, '0');
            else if (tipoDonanteId == 2 && tipoEvaluacionId == (int)TipoEvaluacion.Candidato)
                result = "AFC" + correlativo.ToString().PadLeft(4, '0');
            else
                result = correlativo.ToString();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarNroLoteCandidatoGenerado(int evaluacionId)
        {
            var evaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion(evaluacionId);
            var bResultado = true;

            if (string.IsNullOrEmpty(evaluacion.NumeroLoteCandidato))
            {
                bResultado = false;
            }

            return Json(bResultado, JsonRequestBehavior.AllowGet);


        }
        public JsonResult ActualizarTipoEvaluacion(int evaluacionId, int? tipoEvaluacionId, DateTime? fechaTipoEvaluacion, string codCandidato)
        {
            var usuarioActual = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            string numeroLoteDonante = null;
            string numeroLoteCandidato = null;
            bool cambioLote = false;
            if (tipoEvaluacionId == (int)TipoEvaluacion.Candidato)
            {
                var correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteCandidato(usuario);
                numeroLoteCandidato = string.IsNullOrEmpty(codCandidato) ? (correlativo.Valor).ToString() : codCandidato;
                cambioLote = !string.IsNullOrEmpty(codCandidato);
            }
            else
            {

                numeroLoteDonante = null;// (correlativo.Valor).ToString();
            }

            ServiceManager<EvaluacionSvc>.Provider.ActualizarTipoEvaluacion(evaluacionId, usuarioActual, tipoEvaluacionId, fechaTipoEvaluacion, numeroLoteCandidato, numeroLoteDonante, cambioLote);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ActualizarTipoEvaluacionHD(int evaluacionId, int? tipoEvaluacionId,int? tipoDonanteId, DateTime? fechaTipoEvaluacion, string codCandidato)
        {
            var usuarioActual = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            string numeroLoteDonante = null;
            string numeroLoteCandidato = null;
            bool cambioLote = false;
            if (tipoEvaluacionId == (int)TipoEvaluacion.Candidato)
            {
                var correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteCandidatoHD(usuario, tipoDonanteId);

                var result = "";
                if (tipoDonanteId == 2)
                    result = "AFC" + correlativo.Valor.ToString().PadLeft(4, '0');
                else
                    result = correlativo.Valor.ToString();

                numeroLoteCandidato = string.IsNullOrEmpty(codCandidato) ? result : codCandidato;
                cambioLote = !string.IsNullOrEmpty(codCandidato);
            }
            else
            {

                numeroLoteDonante = null;// (correlativo.Valor).ToString();
            }

            ServiceManager<EvaluacionSvc>.Provider.ActualizarTipoEvaluacion(evaluacionId, usuarioActual, tipoEvaluacionId, fechaTipoEvaluacion, numeroLoteCandidato, numeroLoteDonante, cambioLote);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ActualizarTipoEvaluacionEGB(int evaluacionId, int? tipoEvaluacionId, DateTime? fechaTipoEvaluacion, string codCandidato)
        {
            var usuarioActual = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            string numeroLoteDonante = null;
            string numeroLoteCandidato = null;
            bool cambioLote = false;
            var esCorrelativo = string.IsNullOrEmpty(codCandidato) ? true : false;

            if (tipoEvaluacionId == (int)TipoEvaluacion.Candidato)
            {
                var correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteCandidato(usuario, esCorrelativo, codCandidato);
                numeroLoteCandidato = esCorrelativo ? (correlativo.Valor).ToString() : codCandidato;
                cambioLote = !string.IsNullOrEmpty(codCandidato);
            }
            else
            {

                var correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonante(usuario, esCorrelativo, codCandidato);
                numeroLoteDonante = esCorrelativo ? (correlativo.Valor).ToString() : codCandidato;

            }

            ServiceManager<EvaluacionSvc>.Provider.ActualizarTipoEvaluacionEGB(evaluacionId, usuarioActual, tipoEvaluacionId, fechaTipoEvaluacion, numeroLoteCandidato, numeroLoteDonante, !esCorrelativo);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObtenerPostulante(int postulanteId)
        {
            var postulante = ServiceManager<PostulanteSvc>.Provider.ObtenerPostulante(postulanteId);
            return Json(postulante, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerEvaluacion(int evaluacionId)
        {
            var evaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion(evaluacionId);
            return Json(evaluacion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerExamenClinico(int examenClinicoId)
        {
            var postulante = ServiceManager<ExamenClinicoSvc>.Provider.ObtenerExamenClinico(examenClinicoId);
            return Json(postulante, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerExamenComplementario(int examenComplementarioId)
        {
            var postulante = ServiceManager<ExamenComplementarioSvc>.Provider.ObtenerExamenComplementario(examenComplementarioId);
            return Json(postulante, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerProtocolo(int evaluacionId)
        {
            var protocolo = ServiceManager<ProtocoloSvc>.Provider.ListarProtocolo(evaluacionId);
            return Json(protocolo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminaEvaluacion(int evaluacionId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<EvaluacionSvc>.Provider.EliminarEvaluacion(evaluacionId, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerMensajeExclusion(int posId)
        {
            var data = ServiceManager<EvaluacionSvc>.Provider.ObtenerMensajeExclusion(posId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerInfoExclusion(int tipoDoc, string nroDoc)
        {
            var data = ServiceManager<EvaluacionSvc>.Provider.ObtenerInfoExclusion(tipoDoc, nroDoc);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerDescarteDonacion(int evaluacionId)
        {
            var data = ServiceManager<EvaluacionSvc>.Provider.ObtenerDescarteDonacion(evaluacionId);
            return Json(data ?? new DescarteDonacionInfo { EvaluacionId = evaluacionId }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerAlertaDescarteDonacion(int? tipoDoc, string nroDoc)
        {
            if (!tipoDoc.HasValue || tipoDoc.Value <= 0 || string.IsNullOrWhiteSpace(nroDoc))
                return Json(null, JsonRequestBehavior.AllowGet);

            var data = ServiceManager<EvaluacionSvc>.Provider.ObtenerAlertaDescarteDonacion(tipoDoc.Value, nroDoc);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarDescarteDonacion(int evaluacionId, int? nivelId, string observacion)
        {
            if (!nivelId.HasValue || nivelId.Value < (int)NivelDescarteDonacion.Leve || nivelId.Value > (int)NivelDescarteDonacion.Otro)
                return Json(new { success = false, message = "Selecciona el nivel de la reacción vasovagal." }, JsonRequestBehavior.AllowGet);

            if (observacion != null && observacion.Length > 1000)
                return Json(new { success = false, message = "La observación no puede superar los 1000 caracteres." }, JsonRequestBehavior.AllowGet);

            if (nivelId.Value == (int)NivelDescarteDonacion.Otro && string.IsNullOrWhiteSpace(observacion))
                return Json(new { success = false, message = "Describe la reacción seleccionada como Otros." }, JsonRequestBehavior.AllowGet);

            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<EvaluacionSvc>.Provider.RegistrarDescarteDonacion(evaluacionId, nivelId.Value, observacion, usuario);
            return Json(new { success = true, message = "La reacción fue registrada como No Apto Temporal con la restricción correspondiente." }, JsonRequestBehavior.AllowGet);
        }
        #region FORMATO 2018
        public ActionResult RegistroPost()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2018).OrderBy(x => x.Pregunta.NroPregunta).ToList();
            return View(listaPreguntas);
        }
        public ActionResult RegistroPostHD()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2018).OrderBy(x => x.Pregunta.NroPregunta).ToList();
            return View(listaPreguntas);
        }
        public ActionResult PostulanteADMBS()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2018).OrderBy(x => x.Pregunta.NroPregunta).ToList();
            return View(listaPreguntas);
        }
        public ActionResult Registro2018()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2018).OrderBy(x => x.Pregunta.NroPregunta).ToList();
            return View(listaPreguntas);
        }
        public ActionResult Postulante2018ADM()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2018).OrderBy(x => x.Pregunta.NroPregunta).ToList();
            return View(listaPreguntas);
        }
        public ActionResult ConsultaDonantes()
        {
            return View();
        }
        public ActionResult TrazabilidadDonanteDetalle(string documento, string lote)
        {
            if (String.IsNullOrWhiteSpace(documento))
                return RedirectToAction("ConsultaDonantes");

            var numeroDocumento = documento.Trim();
            var numeroLote = String.IsNullOrWhiteSpace(lote) ? null : lote.Trim();
            var nroTotalRegistros = 0;
            var trazas = ServiceManager<BSAnalisisSvc>.Provider.ListarTrazabilidadDonante(
                numeroDocumento, numeroLote, 1, 1, "FechaMovimiento", "desc", out nroTotalRegistros);
            var traza = trazas.FirstOrDefault();
            var postulantes = ServiceManager<PostulanteSvc>.Provider
                .FiltrarPostulante(numeroDocumento, null)
                .Where(x => String.Equals(x.NumeroDocumento, numeroDocumento, StringComparison.OrdinalIgnoreCase));
            var postulante = traza == null
                ? postulantes.FirstOrDefault()
                : postulantes.FirstOrDefault(x => x.PostulanteId == traza.PostulanteId) ?? postulantes.FirstOrDefault();

            if (postulante == null)
                return RedirectToAction("ConsultaDonantes");

            ViewBag.GrupoSanguineo = postulante.GrupoId.HasValue
                ? ServiceManager<GrupoSvc>.Provider.ObtenerGrupo(postulante.GrupoId.Value).Nombre
                : "No registrado";
            ViewBag.FactorSanguineo = postulante.FactorId.HasValue
                ? ServiceManager<FactorSvc>.Provider.ObtenerFactor(postulante.FactorId.Value).Nombre
                : "";
            ViewBag.TipoDocumento = postulante.TipoDocumentoId.HasValue
                ? ServiceManager<TipoDocumentoSvc>.Provider.ObtenerTipoDocumento(postulante.TipoDocumentoId.Value).Nombre
                : "Documento";
            ViewBag.FenotipoRH = traza == null ? String.Empty : traza.FenotipoRH;
            ViewBag.EvaluacionId = traza == null ? 0 : traza.EvaluacionId;
            ViewBag.CodigoEvaluacion = traza == null || traza.Evaluacion == null
                ? String.Empty
                : traza.Evaluacion.CodigoEvaluacion;

            return View(postulante);
        }
        public JsonResult ListarTrazabilidadDonante(string documento, string lote, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarTrazabilidadDonante(
                documento, lote, pageNumber, pageSize, sortName, sortOrder, out nroTotalRegistros);
            var datos = new jPagination<BSAnalisis>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult ListarHemocomponentesDonante(int evaluacionId, int bsAnalisisId)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemoAlmacenar(
                evaluacionId, bsAnalisisId, 1, 50, "CodigoHemocomponente", "asc", out nroTotalRegistros);
            var datos = new jPagination<ListarAlmacenamientoFracc>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarHistorialClinicoDonante(string documento, int pageNumber, int pageSize)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarHistorialClinicoDonante(
                documento, pageNumber, pageSize, out nroTotalRegistros);
            var datos = new jPagination<HistorialClinicoDonante>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarPostulante2018(Evaluacion evaluacion, List<Protocolo> protocolo, bool? aceptaDonar)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            evaluacion.PeriodoFicha = (int)PeriodoPregunta.Periodo2018;
            evaluacion.AceptaDonar = aceptaDonar;
            var nuevaEvluacion = ServiceManager<PostulanteSvc>.Provider.RegistrarPostulante(evaluacion, protocolo, usuario);
            return Json(nuevaEvluacion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarPostulanteNo2018(Evaluacion evaluacion, List<Protocolo> protocolo, bool? aceptaDonar)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            evaluacion.PeriodoFicha = (int)PeriodoPregunta.Periodo2018;
            evaluacion.AceptaDonar = aceptaDonar;
            var nuevaEvluacion = ServiceManager<PostulanteSvc>.Provider.RegistrarPostulanteNo(evaluacion, protocolo, usuario);
            return Json(nuevaEvluacion, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarConsultaDonantes(string donante, int? anio, int? mes, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PostulanteSvc>.Provider.ConsultaDonantes(donante, anio, mes, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<QryConsultaDonates>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region BS EGB
        public ActionResult PostulanteEGB()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2018).OrderBy(x => x.Pregunta.NroPregunta).ToList();
            return View(listaPreguntas);
        }
        public ActionResult PostulanteEGBADM()
        {
            var listaPreguntas = ServiceManager<PreguntaSvc>.Provider.ListarPregunta((int)PeriodoPregunta.Periodo2018).OrderBy(x => x.Pregunta.NroPregunta).ToList();
            return View(listaPreguntas);
        }
        #endregion

    }
}
