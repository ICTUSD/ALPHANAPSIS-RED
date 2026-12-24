using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Documentos;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using CLINICA.BancoSangre.Utilitarios.Barcode;
using CLINICA.BancoSangre.Utilitarios.Documentos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class BSAnalisisController : Base
    {
        private const int DefaultStoragePageSize = 50;

        private static void NormalizarPaginacionListado(ref int pageNumber, ref int pageSize)
        {
            pageNumber = pageNumber > 0 ? pageNumber : 1;
            pageSize = pageSize > 0 ? Math.Min(pageSize, 250) : DefaultStoragePageSize;
        }

        // GET: BSAnalisis
        public ActionResult Index()
        {
            return View();
        }
        #region General       
        [HttpPost]
        public JsonResult ObtenerDatosProfesionalRecepcion(string nroDoc)
        {
            var documento = (nroDoc ?? String.Empty).Trim();
            if (documento.Length != 8 || !documento.All(Char.IsDigit))
            {
                return Json(new { success = false, message = "Ingresa un DNI válido de 8 dígitos." }, JsonRequestBehavior.AllowGet);
            }

            var respuesta = ConsultaReniec.ConsultaDataReniec(documento);
            if (respuesta == null || respuesta.data == null)
            {
                return Json(new { success = false, message = "No se encontraron datos para el DNI ingresado." }, JsonRequestBehavior.AllowGet);
            }

            DateTime fechaNacimiento;
            DateTime? fecha = DateTime.TryParse(respuesta.data.fecha_nacimiento, out fechaNacimiento)
                ? fechaNacimiento
                : (DateTime?)null;

            return Json(new
            {
                success = true,
                profesional = new
                {
                    NroDocumento = String.IsNullOrWhiteSpace(respuesta.data.numero) ? documento : respuesta.data.numero,
                    Nombres = respuesta.data.nombres ?? String.Empty,
                    ApellidoPaterno = respuesta.data.apellido_paterno ?? String.Empty,
                    ApellidoMaterno = respuesta.data.apellido_materno ?? String.Empty,
                    Sexo = respuesta.data.sexo ?? String.Empty,
                    FechaNacimiento = fecha.HasValue ? fecha.Value.ToString("yyyy-MM-dd") : String.Empty
                }
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult FiltrarDiagnosticosSalida(string query)
        {
            var diagnosticos = ServiceManager<BSAnalisisSvc>.Provider.ListarDiagnosticosSalida(query);
            var resultado = diagnosticos.Select(x => new
            {
                x.DXSAlidaHemoId,
                Descripcion = (x.Descripcion ?? String.Empty).Trim()
            }).ToList();

            return Json(resultado, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarPruebaPostulante(int postulanteId, int evaluacionId, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<PruebaSvc>.Provider.ListarPruebaPostulante(postulanteId, evaluacionId, out nroTotalRegistros);
            var datos = new jPagination<Prueba>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RegistrarPruebas(List<int> pruebas, int evaluacionId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<PruebaSvc>.Provider.RegistrarPruebas(pruebas, evaluacionId, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarFraccionamientoPostulante(int? anio, string nroLote, string nombres, string nroBolsa, bool? estado, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            NormalizarPaginacionListado(ref pageNumber, ref pageSize);
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarFraccionamientoPostulante(anio, nroLote, nombres, nroBolsa, estado, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarAlmacenamientoPostulante(int? anio, string nroLote, string nombres, string nroBolsa, bool? estado, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            NormalizarPaginacionListado(ref pageNumber, ref pageSize);
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarAlmacenamientoPostulante(anio, nroLote, nombres, nroBolsa, estado, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarAlmacenamientoPostulanteAdm(int? anio, string nroLote, string nombres, string nroBolsa, bool? estado, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            NormalizarPaginacionListado(ref pageNumber, ref pageSize);
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemoAlmacenadoAdm(anio, nroLote, nombres, nroBolsa, estado, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarAnalisisPostulante(int? anio, string nroLote, string nombres, string nroBolsa, string nroFabBolsa, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            NormalizarPaginacionListado(ref pageNumber, ref pageSize);
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarAnalisisPostulante(anio, nroLote, nombres, nroBolsa, nroFabBolsa, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarTamizajePostulante(int? anio, string nroLote, string nombres, string nroBolsa, bool? estado, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            NormalizarPaginacionListado(ref pageNumber, ref pageSize);
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarTamizajePostulante(anio, nroLote, nombres, nroBolsa, estado, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarTamizajePostulanteGlobal(int? anio, string nroLote, string nombres, string nroBolsa, bool? estado, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            NormalizarPaginacionListado(ref pageNumber, ref pageSize);
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarTamizajePostulanteGlobal(anio, nroLote, nombres, nroBolsa, estado, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerAnalisis(int id)
        {
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ObtenerAnalisis(id);

            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        //public JsonResult ObtenerAnalisisEvaluacion(int analisisId)
        //{
        //    var registros = ServiceManager<BSAnalisisSvc>.Provider.ObtenerAnalisisEvaluacion(analisisId);
        //    var fileName = GeneraCarta.GenerarFileWord(registros.Postulante.NombreCompleto, registros.Postulante.NumeroDocumento, registros.Receptor.NombreCompleto);
        //    return Json(fileName, JsonRequestBehavior.AllowGet);            
        //}

        #endregion

        #region Extraccion
        public ActionResult Extraccion()
        {
            return View();
        }
        public ActionResult ExtraccionEGB()
        {
            return View();
        }
        public ActionResult ExtraccionHD()
        {
            return View();
        }
        public JsonResult RegistrarAnalisisExtraccion(BSAnalisis bsAnalisis)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            bsAnalisis.UsuarioExtraccionId = usuarioId;
            bsAnalisis.FechaExtraccion = DateTime.Now;

            // La extracción ya registrada siempre debe conservar su identidad en una
            // edición. Esto evita que un identificador vacío enviado por la pantalla
            // convierta una actualización en un registro nuevo.
            var evaluacionActual = bsAnalisis.EvaluacionId.HasValue
                ? ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion(bsAnalisis.EvaluacionId.Value)
                : null;
            if (bsAnalisis.BSAnalisisId == 0 &&
                evaluacionActual != null &&
                evaluacionActual.BSAnalisisId.HasValue &&
                evaluacionActual.BSAnalisisId.Value > 0)
            {
                bsAnalisis.BSAnalisisId = evaluacionActual.BSAnalisisId.Value;
            }

            if (bsAnalisis.BSAnalisisId == 0)
            {
                bsAnalisis.CreadoPor = usuario;
                bsAnalisis.FechaCreacion = DateTime.Now;
                bsAnalisis.FlagActivo = true;
                bsAnalisis.FlagEliminado = false;
            }
            else
            {
                bsAnalisis.ModificadoPor = usuario;
                bsAnalisis.FechaModificacion = DateTime.Now;
            }

            //ServiceManager<BSAnalisisSvc>.Provider.RegistrarExtraccionEGB(bsAnalisis);  //CUSCO
            ServiceManager<BSAnalisisSvc>.Provider.RegistrarExtraccionHD(bsAnalisis);  //HONORIO
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerCorrelativoLote(int evaluacionId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var evaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion(evaluacionId);
            //if (evaluacion.TipoEvaluacionId == (int)TipoEvaluacion.Candidato)
            //    return Json(evaluacion.NumeroLoteCandidato, JsonRequestBehavior.AllowGet);
            //else
            //{
            var fechaActual = DateTime.Now;
            var valorCorrelativo = "";
            if (string.IsNullOrEmpty(evaluacion.NumeroLoteDonante))
            {
                valorCorrelativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonante().ToString();
                //var ultimaEvaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerUltimaEvaluacion();
                //if (ultimaEvaluacion == null)
                //    valorCorrelativo = "1";
                //else
                //    valorCorrelativo = (int.Parse(ultimaEvaluacion.NumeroLoteDonante) + 1).ToString();
            }
            else
                valorCorrelativo = evaluacion.NumeroLoteDonante;



            return Json(valorCorrelativo, JsonRequestBehavior.AllowGet);
            //}

        }
        public JsonResult ObtenerCorrelativoLoteHD(int evaluacionId, int? tipoDonanteId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var evaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion(evaluacionId);
           
            var fechaActual = DateTime.Now;
            var correlativo = 0;
            var valorCorrelativo = "";
            var result = "";

            if (string.IsNullOrEmpty(evaluacion.NumeroLoteDonante))
            {
                correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonanteHD(tipoDonanteId);
                
                if (tipoDonanteId == 2)
                    result = "AFD" + correlativo.ToString().PadLeft(4, '0');
                else
                    result = correlativo.ToString();

                valorCorrelativo = result;
            }
            else
                valorCorrelativo = evaluacion.NumeroLoteDonante;

           

            return Json(valorCorrelativo, JsonRequestBehavior.AllowGet);

        }
        public JsonResult RegistrarBarcode(int EvaluacionId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var correlativo = ServiceManager<CorrelativoSvc>.Provider.ObtenerCorrelativo((int)TipoGestionCorrelativo.Bolsa, usuario);
            var codigo11digitos = correlativo.CodigoAutogenerado;

            var ruta = new Barcode().Generar(codigo11digitos);
            var img = System.IO.File.ReadAllBytes(ruta);
            var base64 = Convert.ToBase64String(img);
            var result = new { BarCode = codigo11digitos, img = base64 };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerBarcodeNroLote(string nroLote)
        {
            var codigo11digitos = DateTime.Now.Year.ToString() + nroLote.ToString().PadLeft(7, '0');

            var ruta = new Barcode().Generar(codigo11digitos);
            var img = System.IO.File.ReadAllBytes(ruta);
            var base64 = Convert.ToBase64String(img);
            var result = new { BarCode = codigo11digitos, img = base64 };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerBarcode(string numeroBolsa)
        {
            var ruta = Util.ObtenerRutaBarcode(numeroBolsa);
            if (System.IO.File.Exists(ruta))
                System.IO.File.Delete(ruta);

            ruta = new Barcode().Generar(numeroBolsa);

            var img = System.IO.File.ReadAllBytes(ruta);
            var base64 = Convert.ToBase64String(img);
            var result = new { BarCode = numeroBolsa, img = base64 };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerBarcodePostulante(string nroLote, string codigoPostulante, string FechaCodBarra = "")
        {

            var ruta = Util.ObtenerRutaBarcode(nroLote);
            if (System.IO.File.Exists(ruta))
                System.IO.File.Delete(ruta);

            ruta = new Barcode().GenerarEquipo(nroLote, codigoPostulante, FechaCodBarra);

            var img = System.IO.File.ReadAllBytes(ruta);
            var base64 = Convert.ToBase64String(img);

            var result = new { BarCode = codigoPostulante, img = base64 };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerBarcodeExtraccion(string numeroBolsa)
        {

            var evaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion_x_Bolsa(numeroBolsa);
            var ruta = Util.ObtenerRutaBarcode(numeroBolsa);
            if (System.IO.File.Exists(ruta))
                System.IO.File.Delete(ruta);

            ruta = new Barcode().Generar(numeroBolsa);

            var img = System.IO.File.ReadAllBytes(ruta);
            var base64 = Convert.ToBase64String(img);
            var resultado = new
            {
                Factor = evaluacion.Postulante.Factor,
                Grupo = evaluacion.Postulante.Grupo,
                CentroSalud = evaluacion.CentroSalud,
                //NroLote = evaluacion.NumeroLoteCandidato,
                NroLote = evaluacion.NumeroLoteDonante,
                //NroLote = evaluacion.NumeroLoteTemporal,
                FechaCreacionStr = evaluacion.FechaCreacionStr,
                BarCode = numeroBolsa,
                img = base64,
                NombreCompleto = evaluacion.Postulante.NombreCompleto
            };
            //var result = new { BarCode = numeroBolsa, img = base64 };
            return Json(resultado, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerBarcodeHemocomponente(string numeroBolsa, string codigoHemocomponente, int idEval, int idBS, int idBSFracc, string nroLote, bool altaResolucion = false)
        {
            var codigoFinal = string.Concat(numeroBolsa, codigoHemocomponente);
            //var codigoFinal = nroLote.PadLeft(11, '0');
            var registro = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoFraccionamiento(idEval, idBS, idBSFracc);
            string base64;
            string imgMime;

            if (altaResolucion)
            {
                var svg = new Barcode().GenerarHemoVectorial(codigoFinal);
                base64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(svg));
                imgMime = "image/svg+xml";
            }
            else
            {
                var ruta = Util.ObtenerRutaBarcode(codigoFinal);
                if (System.IO.File.Exists(ruta))
                    System.IO.File.Delete(ruta);

                ruta = new Barcode().GenerarHemo(codigoFinal);
                var img = System.IO.File.ReadAllBytes(ruta);
                base64 = Convert.ToBase64String(img);
                imgMime = "image/png";
            }

            var resultado = new
            {
                Grupo = registro.GrupoSanguineo,
                Factor = registro.Factor,
                GFSimb = registro.GrupoSanguineo + "  " + (registro.Factor == "Positivo" ? "+" : registro.Factor == "Negativo" ? "-" : ""),
                CentroSalud = Util.Get<string>("Nombre.Clinica"),
                NroRegistro = Util.Get<string>("HD.NroRegistro"),
                NroLote = registro.NroLote,
                TamizajeResultado = registro.TamizajeResultado,
                NombreAbreviadoPost = registro.NombreAbreviadoPost,
                FechaVencimientoStr = registro.FechaVencimientoStr,
                Volumen = registro.Valor,
                //NroLote = evaluacion.NumeroLoteCandidato,
                FechaExtraccionStr = registro.FechaExtraccionStr,
                BarCode = numeroBolsa,
                CodigoEtiqueta = codigoFinal,
                FechaImpresion = DateTime.Now.ToString("dd/MM/yy, HH:mm"),
                img = base64,
                imgMime = imgMime,
                NombreHemocomponente = registro.SiglaHemocomponente,
                VDRLRPR = registro.VDRLRPR == null ? "." : registro.VDRLRPR,
                HBsAg = registro.HBsAg == null ? "." : registro.HBsAg,
                AntiChagas = registro.AntiChagas == null ? "." : registro.AntiChagas,
                AntiCoreVHB = registro.AntiCoreVHB == null ? "." : registro.AntiCoreVHB,
                AntiVIH = registro.AntiVIH == null ? "." : registro.AntiVIH,
                AntiVHC = registro.AntiVHC == null ? "." : registro.AntiVHC,
                AntiHTLV = registro.AntiHTLV == null ? "." : registro.AntiHTLV,
                FenotipoRH = registro.FenotipoRH == null ? "." : registro.FenotipoRH,
                SelloCalidad = string.IsNullOrEmpty(registro.SelloCalidad) ? "" : "Sello Calidad: " + registro.SelloCalidad,
                RaiId = registro.RAIId == null ? "" : (registro.RAIId.Value == 2 ? "POSITIVO" : "NEGATIVO")
            };
            //var result = new { BarCode = numeroBolsa, img = base64 };
            return Json(resultado, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarNroLoteGenerado(int evaluacionId)
        {            
            var evaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion(evaluacionId);
            var bResultado = true;

            if (string.IsNullOrEmpty(evaluacion.NumeroLoteDonante))
            {
                bResultado = false;
            }
          
            return Json(bResultado, JsonRequestBehavior.AllowGet);
            

        }
        public JsonResult EliminarExtraccion(BSAnalisis bsAnalisis)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();


            ServiceManager<BSAnalisisSvc>.Provider.EliminarExtraccion(bsAnalisis, usuarioId);
                       

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Fraccionamiento
        public ActionResult Fraccionamiento()
        {
            return View();
        }
        public ActionResult FraccionamientoHD()
        {
            return View();
        }
        public JsonResult ListarHemoFraccionamiento(int idEval, int idBS, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemoFraccionamiento(idEval, idBS, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<ListarFraccionamiento>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemoFraccionamiento(int BSid, string FenotipoRH, List<BSFraccionamiento> bsFraccionamiento)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();
            var bsAnalisisId = 0;

            foreach (var item in bsFraccionamiento)
            {
                bsAnalisisId = item.BSAnalisisId;
                if (item.BSFraccionamientoId == 0)
                {
                    item.CreadoPor = usuario;
                    item.FechaCreacion = DateTime.Now;
                    item.FlagActivo = true;
                    item.FlagEliminado = false;
                }
                else
                {
                    item.ModificadoPor = usuario;
                    item.FechaModificacion = DateTime.Now;
                }
            }
            var bsAnalisis = new BSAnalisis()
            {
                BSAnalisisId = bsAnalisisId,
                FechaFracciona = DateTime.Now,
                UsuarioFraccionaId = usuarioId
            };

            ServiceManager<BSAnalisisSvc>.Provider.RegistrarHemoFraccionamiento(bsFraccionamiento);
            ServiceManager<BSAnalisisSvc>.Provider.ActualizarFenotipoRH(BSid, FenotipoRH);
            ServiceManager<BSAnalisisSvc>.Provider.ActualizarUsuarioFracciona(bsAnalisis);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Tamizaje
        public ActionResult Tamizaje()
        {
            return View();
        }
        public ActionResult TamizajeHD()
        {
            return View();
        }
        public ActionResult TamizajeGlobal()
        {
            return View();
        }
        public JsonResult RegistrarAnalisisTamizaje(BSAnalisis bsAnalisis)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            bsAnalisis.UsuarioTamizajeId = usuarioId;
            bsAnalisis.FechaTamizaje = DateTime.Now;

            if (bsAnalisis.BSAnalisisId == 0)
            {
                bsAnalisis.CreadoPor = usuario;
                bsAnalisis.FechaCreacion = DateTime.Now;
                bsAnalisis.FlagActivo = true;
                bsAnalisis.FlagEliminado = false;
            }
            else
            {
                bsAnalisis.ModificadoPor = usuario;
                bsAnalisis.FechaModificacion = DateTime.Now;
            }

            ServiceManager<BSAnalisisSvc>.Provider.RegistrarAnalisisTamizaje(bsAnalisis);

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Almacenamiento Fraccionamiento
        public ActionResult Almacenamiento()
        {
            return View();
        }
        public ActionResult AlmacenamientoHD()
        {
            return View();
        }
        public JsonResult ListarHemoAlmacenar(int idEval, int idBS, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            NormalizarPaginacionListado(ref pageNumber, ref pageSize);
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemoAlmacenar(idEval, idBS, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<ListarAlmacenamientoFracc>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemoAlmacenamiento(int BSid, string FenotipoRH, string SelloCalidad, List<BSFraccionamiento> bsFraccionamiento)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();
            var bsAnalisisID = 0;
            var evaluacionID = 0;
            var selloCalidadFinal = (SelloCalidad ?? String.Empty).Trim();
            if (String.IsNullOrWhiteSpace(selloCalidadFinal))
            {
                selloCalidadFinal = ServiceManager<BSAnalisisSvc>.Provider.ObtenerSelloCalidadAlmacenamiento(BSid);
            }

            if (bsFraccionamiento != null)
            {
                foreach (var item in bsFraccionamiento)
                {
                    // La grilla permite sellos por hemocomponente. Solo se completa
                    // un detalle vacío con el sello vigente; nunca se borra.
                    if (String.IsNullOrWhiteSpace(item.SelloCalidad))
                    {
                        item.SelloGeneral = selloCalidadFinal;
                    }
                }
            }


            ServiceManager<BSAnalisisSvc>.Provider.AlmacenarFraccionamiento(bsFraccionamiento, usuarioId, (int)TipoAlmacenMovimiento.Entrada); 

            //foreach (var item in bsFraccionamiento)
            //{

            //    var almacenRegistro = new AlmacenRegistro()
            //    {
            //        EvaluacionId = item.EvaluacionId,
            //        BSAnalisisId = item.BSAnalisisId,
            //        AlmacenRegistroId = item.AlmacenRegistroId,
            //        AlmacenId = (int)Almacen.Principal,
            //        BSFraccionamientoId = item.BSFraccionamientoId,
            //        FechaIngreso = DateTime.Now,
            //        ValorMovimiento = item.Valor,
            //        CreadoPor = usuario,
            //        FechaCreacion = DateTime.Now,
            //        FlagActivo = true,
            //        FlagEliminado = false,
            //        AlmacenMovimiento = new AlmacenMovimiento()
            //        {
            //            AlmacenRegistroId = item.AlmacenRegistroId,
            //            TipoAlmacenMovimientoId = (int)TipoAlmacenMovimiento.Entrada,
            //            Cantidad = item.Valor,
            //            FechaMovimiento = DateTime.Now,
            //            CreadoPor = usuario,
            //            FechaCreacion = DateTime.Now,
            //            ModificadoPor = usuario,
            //            FechaModificacion = DateTime.Now,
            //            FlagActivo = true,
            //            FlagEliminado = false,
            //        }
            //    };

            //    item.ModificadoPor = usuario;
            //    item.FechaModificacion = DateTime.Now;


            //    ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacen(almacenRegistro);

            //    bsAnalisisID = item.BSAnalisisId;
            //    evaluacionID = item.EvaluacionId;
            //};

            ServiceManager<BSAnalisisSvc>.Provider.ActualizarFenotipoRHSelloCalidad(BSid, FenotipoRH, selloCalidadFinal);

            ////ServiceManager<BSAnalisisSvc>.Provider.ActualizarLoteDonanteAlmacenado(usuario, evaluacionID);

            //ServiceManager<BSAnalisisSvc>.Provider.RegistrarHemoFraccionamiento(bsFraccionamiento);

            //var bsAnalisis = new BSAnalisis()
            //{
            //    BSAnalisisId = bsAnalisisID,
            //    Almacenado = true,
            //    FechaAlmacenado = DateTime.Now,
            //    UsuarioAlmacenaId = usuarioId
            //};

            //ServiceManager<BSAnalisisSvc>.Provider.RegistrarAnalisisAlmacenado(bsAnalisis);

            return Json(new { success = true, SelloCalidad = selloCalidadFinal }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RegistrarHemoAlmacenamientoHD(int BSid, string FenotipoRH, int? raiId, string SelloCalidad, List<BSFraccionamiento> bsFraccionamiento)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();
            var selloCalidadFinal = (SelloCalidad ?? String.Empty).Trim();
            if (String.IsNullOrWhiteSpace(selloCalidadFinal))
            {
                selloCalidadFinal = ServiceManager<BSAnalisisSvc>.Provider.ObtenerSelloCalidadAlmacenamiento(BSid);
            }

            if (bsFraccionamiento != null)
            {
                foreach (var item in bsFraccionamiento)
                {
                    if (String.IsNullOrWhiteSpace(item.SelloCalidad))
                    {
                        item.SelloGeneral = selloCalidadFinal;
                    }
                }
            }

            ServiceManager<BSAnalisisSvc>.Provider.AlmacenarFraccionamiento(bsFraccionamiento, usuarioId, (int)TipoAlmacenMovimiento.Entrada);

            ServiceManager<BSAnalisisSvc>.Provider.ActualizarFenotipoRHSelloCalidadRAI(BSid, FenotipoRH, selloCalidadFinal, raiId);

            return Json(new { success = true, SelloCalidad = selloCalidadFinal }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Almacen Hempocomponente
        public ActionResult SalidaHemocomponente()
        {

            SessionHelper.Set("SalidaHemo", new List<AlmacenRegistro>());
            return View();
        }
        public ActionResult SalidaHemocomponenteHD()
        {

            SessionHelper.Set("SalidaHemo", new List<AlmacenRegistro>());
            return View();
        }
        public ActionResult EliminaHemocomponente()
        {
            SessionHelper.Set("EliminaHemo", new List<AlmacenRegistro>());
            return View();
        }
        public ActionResult ReingresoHemocomponente()
        {
            SessionHelper.Set("ReingresoHemo", new List<AlmacenRegistro>());
            return View();
        }
        public ActionResult AlmacenamientoAdmin()
        {
            return View();
        }
        public ActionResult AlmacenamientoAdminHD()
        {
            return View();
        }
        public JsonResult ListarHemoAlmacenado(int? anio, string nroBolsa, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemoAlmacenado(anio, nroBolsa, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarHemoAdmAlmacenar(int idEval, int idBS, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            NormalizarPaginacionListado(ref pageNumber, ref pageSize);
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemoAdmAlmacenar(idEval, idBS, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<BSFraccionamiento>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObetnerHemoAlmacenados(int? anio, string nroBolsa)
        {
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoAlmacenados(anio, nroBolsa);

            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult AgregarHemoSalidaLista(int? anio, string nroBolsa, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;

            var salidaHemo = SessionHelper.Get<IEnumerable<AlmacenRegistro>>("SalidaHemo") as IEnumerable<AlmacenRegistro>;

            salidaHemo = new List<AlmacenRegistro>();

            var lstHemo = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoSalidaLista(anio, nroBolsa);
            if (lstHemo != null)
            {
                foreach (var registro in lstHemo)
                {
                    if (!salidaHemo.ToList().Exists(o => o.AlmacenRegistroId == registro.AlmacenRegistroId &&
                                                         o.BSAnalisisId == registro.BSAnalisisId &&
                                                         o.EvaluacionId == registro.EvaluacionId &&
                                                         o.BSFraccionamientoId == registro.BSFraccionamientoId))
                    {
                        var salidaHemoList = salidaHemo.ToList();
                        salidaHemoList.Add(registro);
                        salidaHemo = salidaHemoList;
                    }
                }
            }

            nroTotalRegistros = salidaHemo.Count();
            salidaHemo = salidaHemo.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            SessionHelper.Set("SalidaHemo", salidaHemo);

            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = salidaHemo.ToList();
            return Json(datos, JsonRequestBehavior.AllowGet);

        }
        public JsonResult AgregarHemoSalida(int? anio, string nroBolsa, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;

            var salidaHemo = SessionHelper.Get<IEnumerable<AlmacenRegistro>>("SalidaHemo") as IEnumerable<AlmacenRegistro>;

            var registro = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoSalida(anio, nroBolsa);
            if (registro != null)
            {

                if (!salidaHemo.ToList().Exists(o => o.AlmacenRegistroId == registro.AlmacenRegistroId &&
                                                     o.BSAnalisisId == registro.BSAnalisisId &&
                                                     o.EvaluacionId == registro.EvaluacionId &&
                                                     o.BSFraccionamientoId == registro.BSFraccionamientoId))
                {
                    var salidaHemoList = salidaHemo.ToList();
                    salidaHemoList.Add(registro);
                    salidaHemo = salidaHemoList;
                }
            }

            nroTotalRegistros = salidaHemo.Count();
            salidaHemo = salidaHemo.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            SessionHelper.Set("SalidaHemo", salidaHemo);

            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = salidaHemo.ToList();
            return Json(datos, JsonRequestBehavior.AllowGet);

        }
        public JsonResult QuitarHemoSalida(int evalId, int bsaId, int bsfId, int almId)
        {
            var salidaHemo = (SessionHelper.Get<IEnumerable<AlmacenRegistro>>("SalidaHemo") as IEnumerable<AlmacenRegistro>).ToList();

            var salidaHemoDel = salidaHemo.ToList().Where(o => o.EvaluacionId == evalId && o.BSAnalisisId == bsaId &&
                                                               o.BSFraccionamientoId == bsfId && o.AlmacenRegistroId == almId);

            foreach (var item in salidaHemoDel)
            {
                salidaHemo.Remove(item);
            }

            SessionHelper.Set("SalidaHemo", (IEnumerable<AlmacenRegistro>)salidaHemo);


            return Json(true, JsonRequestBehavior.AllowGet);

        }
        public JsonResult AgregarHemoElimina(int? anio, string nroBolsa, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;

            var salidaHemo = SessionHelper.Get<IEnumerable<AlmacenRegistro>>("EliminaHemo") as IEnumerable<AlmacenRegistro>;

            var registro = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoSalida(anio, nroBolsa);
            if (registro != null)
            {

                if (!salidaHemo.ToList().Exists(o => o.AlmacenRegistroId == registro.AlmacenRegistroId &&
                                                 o.BSAnalisisId == registro.BSAnalisisId &&
                                                 o.EvaluacionId == registro.EvaluacionId &&
                                                 o.BSFraccionamientoId == registro.BSFraccionamientoId))
                {
                    //if (registro.ValorAlmacen > 0)
                    //{
                        var salidaHemoList = salidaHemo.ToList();
                        salidaHemoList.Add(registro);
                        salidaHemo = salidaHemoList;
                    //}
                }
            }

            nroTotalRegistros = salidaHemo.Count();
            salidaHemo = salidaHemo.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            SessionHelper.Set("EliminaHemo", salidaHemo);

            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = salidaHemo.ToList();
            return Json(datos, JsonRequestBehavior.AllowGet);

        }
        public JsonResult AgregarHemoEliminaLista(int? anio, string nroBolsa, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;

            var salidaHemo = SessionHelper.Get<IEnumerable<AlmacenRegistro>>("EliminaHemo") as IEnumerable<AlmacenRegistro>;

            salidaHemo = new List<AlmacenRegistro>();

            var lstHemo = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoSalidaLista(anio, nroBolsa);
            if (lstHemo != null)
            {
                foreach (var registro in lstHemo)
                {
                    if (!salidaHemo.ToList().Exists(o => o.AlmacenRegistroId == registro.AlmacenRegistroId &&
                                                         o.BSAnalisisId == registro.BSAnalisisId &&
                                                         o.EvaluacionId == registro.EvaluacionId &&
                                                         o.BSFraccionamientoId == registro.BSFraccionamientoId))
                    {
                        var salidaHemoList = salidaHemo.ToList();
                        salidaHemoList.Add(registro);
                        salidaHemo = salidaHemoList;
                    }
                }
            }

            nroTotalRegistros = salidaHemo.Count();
            salidaHemo = salidaHemo.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            SessionHelper.Set("EliminaHemo", salidaHemo);

            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = salidaHemo.ToList();
            return Json(datos, JsonRequestBehavior.AllowGet);

        }
        public JsonResult QuitarHemoElimina(int evalId, int bsaId, int bsfId, int almId)
        {
            var salidaHemo = (SessionHelper.Get<IEnumerable<AlmacenRegistro>>("EliminaHemo") as IEnumerable<AlmacenRegistro>).ToList();

            var salidaHemoDel = salidaHemo.ToList().Where(o => o.EvaluacionId == evalId && o.BSAnalisisId == bsaId &&
                                                               o.BSFraccionamientoId == bsfId && o.AlmacenRegistroId == almId);

            foreach (var item in salidaHemoDel)
            {
                salidaHemo.Remove(item);
            }

            SessionHelper.Set("EliminaHemo", (IEnumerable<AlmacenRegistro>)salidaHemo);


            return Json(true, JsonRequestBehavior.AllowGet);

        }
        public JsonResult AgregarHemoReingreso(int? anio, string nroBolsa, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;

            var salidaHemo = SessionHelper.Get<IEnumerable<AlmacenRegistro>>("ReingresoHemo") as IEnumerable<AlmacenRegistro>;

            var registro = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoSalida(anio, nroBolsa);
            if (registro != null)
            {
                if (!salidaHemo.ToList().Exists(o => o.AlmacenRegistroId == registro.AlmacenRegistroId &&
                                                      o.BSAnalisisId == registro.BSAnalisisId &&
                                                      o.EvaluacionId == registro.EvaluacionId &&
                                                      o.BSFraccionamientoId == registro.BSFraccionamientoId))
                {
                    var salidaHemoList = salidaHemo.ToList();
                    salidaHemoList.Add(registro);
                    salidaHemo = salidaHemoList;
                }
            }

            nroTotalRegistros = salidaHemo.Count();
            salidaHemo = salidaHemo.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            SessionHelper.Set("ReingresoHemo", salidaHemo);

            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = salidaHemo.ToList();
            return Json(datos, JsonRequestBehavior.AllowGet);

        }
        public JsonResult AgregarHemoReingresoLista(int? anio, string nroBolsa, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;

            var salidaHemo = SessionHelper.Get<IEnumerable<AlmacenRegistro>>("ReingresoHemo") as IEnumerable<AlmacenRegistro>;

            salidaHemo = new List<AlmacenRegistro>();

             var lstHemo = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoSalidaLista(anio, nroBolsa);
            if (lstHemo != null)
            {
                foreach (var registro in lstHemo)
                {
                    if (!salidaHemo.ToList().Exists(o => o.AlmacenRegistroId == registro.AlmacenRegistroId &&
                                                         o.BSAnalisisId == registro.BSAnalisisId &&
                                                         o.EvaluacionId == registro.EvaluacionId &&
                                                         o.BSFraccionamientoId == registro.BSFraccionamientoId))
                    {
                        var salidaHemoList = salidaHemo.ToList();
                        salidaHemoList.Add(registro);
                        salidaHemo = salidaHemoList;
                    }
                }
            }

            nroTotalRegistros = salidaHemo.Count();
            salidaHemo = salidaHemo.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            SessionHelper.Set("ReingresoHemo", salidaHemo);

            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = salidaHemo.ToList();
            return Json(datos, JsonRequestBehavior.AllowGet);

        }
        public JsonResult QuitarHemoReingreso(int evalId, int bsaId, int bsfId, int almId)
        {
            var salidaHemo = (SessionHelper.Get<IEnumerable<AlmacenRegistro>>("ReingresoHemo") as IEnumerable<AlmacenRegistro>).ToList();

            var salidaHemoDel = salidaHemo.ToList().Where(o => o.EvaluacionId == evalId && o.BSAnalisisId == bsaId &&
                                                               o.BSFraccionamientoId == bsfId && o.AlmacenRegistroId == almId);

            foreach (var item in salidaHemoDel)
            {
                salidaHemo.Remove(item);
            }

            SessionHelper.Set("ReingresoHemo", (IEnumerable<AlmacenRegistro>)salidaHemo);


            return Json(true, JsonRequestBehavior.AllowGet);

        }
        public JsonResult RegistrarHemoSalidaAlmacen(List<AlmacenRegistro> almacenRegistro)
        {
            var mensajeValidacion = ValidarSalidaHemocomponente(almacenRegistro);
            if (!String.IsNullOrEmpty(mensajeValidacion))
            {
                Response.StatusCode = 400;
                return Json(new { success = false, message = mensajeValidacion }, JsonRequestBehavior.AllowGet);
            }

            //var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            //foreach (var item in almacenRegistro)
            //{
            //    if (item.ValorMovimiento > 0)
            //    {
            //        if (item.AlmacenRegistroId == 0)
            //        {
            //            item.CreadoPor = usuario;
            //            item.FechaCreacion = DateTime.Now;
            //            item.FlagActivo = true;
            //            item.FlagEliminado = false;
            //        }
            //        else
            //        {
            //            item.ModificadoPor = usuario;
            //            item.FechaModificacion = DateTime.Now;
            //            item.FlagActivo = true;
            //            item.FlagEliminado = false;

            //            item.AlmacenMovimiento = new AlmacenMovimiento()
            //            {
            //                AlmacenRegistroId = item.AlmacenRegistroId,
            //                TipoAlmacenMovimientoId = (int)TipoAlmacenMovimiento.Salida,
            //                Cantidad = item.ValorMovimiento,
            //                FechaMovimiento = DateTime.Now,
            //                TipoEntregaId = item.TipoEntregaId,
            //                ConsultorioId = item.ConsultorioId,
            //                MedicoId = item.MedicoId,
            //                CreadoPor = usuario,
            //                FechaCreacion = DateTime.Now,
            //                FlagActivo = true,
            //                FlagEliminado = false,
            //            };
            //        }

            //        ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacen(item);

            //        var receptorMovimiento = new ReceptorMovimiento()
            //        {
            //            ReceptorId = item.ReceptorId,
            //            AlmacenMovimientoId = item.AlmacenMovimiento.AlmacenMovimientoId,
            //            BSFraccionamientoId = item.BSFraccionamientoId,
            //            CreadoPor = usuario,
            //            FechaCreacion = DateTime.Now,
            //            FlagActivo = true,
            //            FlagEliminado = false,
            //        };

            //        ServiceManager<ReceptorSvc>.Provider.RegistrarReceptorMovimiento(receptorMovimiento);
            //    }
            //}

            ServiceManager<BSAnalisisSvc>.Provider.RegistrarSalidaHemoNew(almacenRegistro, usuarioId, (int)TipoAlmacenMovimiento.Salida);

            SessionHelper.Set("SalidaHemo", new List<AlmacenRegistro>());

            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }

        private static string ValidarSalidaHemocomponente(List<AlmacenRegistro> almacenRegistro)
        {
            if (almacenRegistro == null || !almacenRegistro.Any())
            {
                return "Agregue al menos un hemocomponente para registrar la salida.";
            }

            var salidasSeleccionadas = almacenRegistro.Where(x => x.ValorMovimiento > 0).ToList();
            if (!salidasSeleccionadas.Any())
            {
                return "Seleccione al menos un hemocomponente con una cantidad mayor a cero.";
            }

            foreach (var salida in salidasSeleccionadas)
            {
                int edad;
                if (salida.ReceptorId <= 0)
                {
                    return "Seleccione un receptor válido.";
                }

                if (!Int32.TryParse((salida.Edad ?? String.Empty).Trim(), out edad) || edad < 0 || edad > 130)
                {
                    return "La edad del receptor es obligatoria y debe estar entre 0 y 130 años.";
                }

                if (!salida.TipoEntregaId.HasValue || salida.TipoEntregaId.Value <= 0)
                {
                    return "Seleccione el tipo de entrega.";
                }

                if (!salida.ConsultorioId.HasValue || salida.ConsultorioId.Value <= 0)
                {
                    return "Seleccione el consultorio.";
                }

                var documentoProfesional = (salida.DocumentoProfesionalRecepcion ?? String.Empty).Trim();
                var tieneDatosProfesional = !String.IsNullOrWhiteSpace(documentoProfesional) ||
                                            !String.IsNullOrWhiteSpace(salida.NombresProfesionalRecepcion) ||
                                            !String.IsNullOrWhiteSpace(salida.ApellidoPaternoProfesionalRecepcion) ||
                                            !String.IsNullOrWhiteSpace(salida.ApellidoMaternoProfesionalRecepcion);
                if (tieneDatosProfesional && (documentoProfesional.Length != 8 || !documentoProfesional.All(Char.IsDigit)))
                {
                    return "El DNI del profesional que recibe debe tener 8 dígitos.";
                }

                if (!String.IsNullOrWhiteSpace(documentoProfesional) && String.IsNullOrWhiteSpace(salida.NombresProfesionalRecepcion))
                {
                    return "Consulta y valida los datos del profesional que recibe antes de registrar la salida.";
                }

                if (!String.IsNullOrWhiteSpace(salida.DiagnosticoSalida) && salida.DiagnosticoSalida.Trim().Length > 1000)
                {
                    return "El diagnóstico de salida no puede superar los 1000 caracteres.";
                }

                if (new[] { salida.Hemoglobina, salida.Hematocrito, salida.RecuentoPlaquetas, salida.TP, salida.TPT, salida.INR }
                    .Any(valor => !String.IsNullOrWhiteSpace(valor) && valor.Trim().Length > 20))
                {
                    return "Los resultados clínicos no pueden superar 20 caracteres.";
                }
            }

            return null;
        }
        public JsonResult RegistrarHemoEgresoInstitucion(List<AlmacenRegistro> almacenRegistro)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            foreach (var item in almacenRegistro)
            {
                if (item.ValorMovimiento > 0)
                {
                    var objReceptor = ServiceManager<ReceptorSvc>.Provider.ObtenerReceptorInstitucion((int)item.InstitucionId);
                    if (objReceptor != null)
                        item.ReceptorId = objReceptor.ReceptorId;
                    else
                    {
                        var institucion = ServiceManager<InstitucionSvc>.Provider.ObtenerInstitucion((int)item.InstitucionId);
                        objReceptor = new Receptor()
                        {
                            InstitucionId = item.InstitucionId,
                            Nombres = institucion.Nombre,
                            CreadoPor = usuario,
                            FechaCreacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false,
                        };
                        ServiceManager<ReceptorSvc>.Provider.RegistrarReceptor(objReceptor);
                        item.ReceptorId = objReceptor.ReceptorId;
                    }

                    if (item.AlmacenRegistroId == 0)
                    {
                        item.CreadoPor = usuario;
                        item.FechaCreacion = DateTime.Now;
                        item.FlagActivo = true;
                        item.FlagEliminado = false;
                    }
                    else
                    {
                        item.ModificadoPor = usuario;
                        item.FechaModificacion = DateTime.Now;
                        item.FlagEliminado = false;

                        item.AlmacenMovimiento = new AlmacenMovimiento()
                        {
                            AlmacenRegistroId = item.AlmacenRegistroId,
                            TipoAlmacenMovimientoId = (int)TipoAlmacenMovimiento.Salida,
                            Cantidad = item.ValorMovimiento,
                            FechaMovimiento = DateTime.Now,
                            CreadoPor = usuario,
                            FechaCreacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false,
                        };
                    }

                    ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacen(item);

                    var receptorMovimiento = new ReceptorMovimiento()
                    {
                        ReceptorId = item.ReceptorId,
                        AlmacenMovimientoId = item.AlmacenMovimiento.AlmacenMovimientoId,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        FlagEliminado = false,
                    };

                    ServiceManager<ReceptorSvc>.Provider.RegistrarReceptorMovimiento(receptorMovimiento);
                }
            }

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemoEliminaAlmacenTotal(List<AlmacenRegistro> almacenRegistro)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            foreach (var item in almacenRegistro)
            {
                if (item.ValorMovimiento > 0)
                {
                    if (item.AlmacenRegistroId == 0)
                    {
                        item.CreadoPor = usuario;
                        item.FechaCreacion = DateTime.Now;
                        item.FlagActivo = true;
                        item.FlagEliminado = false;
                    }
                    else
                    {
                        item.ModificadoPor = usuario;
                        item.FechaModificacion = DateTime.Now;
                        item.FlagEliminado = true;

                        if (item.TipoEliminacionHId != null)
                        {
                            item.UsuarioEliminaconId = usuarioId;
                            item.FechaEliminacion = DateTime.Now;
                        }

                        item.AlmacenMovimiento = new AlmacenMovimiento()
                        {
                            AlmacenRegistroId = item.AlmacenRegistroId,
                            TipoAlmacenMovimientoId = (int)TipoAlmacenMovimiento.Elmininado,
                            Cantidad = item.ValorMovimiento,
                            FechaMovimiento = DateTime.Now,
                            CreadoPor = usuario,
                            FechaCreacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false,
                        };
                    }

                    ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacen(item);

                    var receptorMovimiento = new ReceptorMovimiento()
                    {
                        ReceptorId = item.ReceptorId,
                        AlmacenMovimientoId = item.AlmacenMovimiento.AlmacenMovimientoId,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        FlagEliminado = false,
                    };

                    ServiceManager<ReceptorSvc>.Provider.RegistrarReceptorMovimiento(receptorMovimiento);
                }
            }

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemoEliminaAlmacen(List<AlmacenRegistro> almacenRegistro)
        {
            //var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            //foreach (var item in almacenRegistro)
            //{               
            //    if (item.ValorMovimiento > 0)
            //    {
            //        if (item.AlmacenRegistroId == 0)
            //        {
            //            item.CreadoPor = usuario;
            //            item.FechaCreacion = DateTime.Now;

            //            var bsFracc = new BSFraccionamiento()
            //            {
            //                BSFraccionamientoId = item.BSFraccionamientoId,
            //                BSAnalisisId = (int)item.BSAnalisisId,
            //                ModificadoPor = usuario,
            //                FechaModificacion = DateTime.Now,
            //                TipoEliminacionHId = item.TipoEliminacionHId,
            //                UsuarioEliminaconId = usuarioId,
            //                FechaEliminacion = DateTime.Now,
            //                MotivoEliminacion = item.MotivoEliminacion,
            //                FlagActivo = false,
            //                FlagEliminado = true
            //            };

            //            ServiceManager<BSAnalisisSvc>.Provider.RegistrarEliminaFraccHemo(bsFracc);

            //            var receptorMovimientoAl = new ReceptorMovimiento()
            //            {
            //                ReceptorId = item.ReceptorId,
            //                BSFraccionamientoId = item.BSFraccionamientoId,
            //                CreadoPor = usuario,
            //                FechaCreacion = DateTime.Now,
            //                FlagActivo = true,
            //                FlagEliminado = false,
            //            };

            //            ServiceManager<ReceptorSvc>.Provider.RegistrarReceptorMovimiento(receptorMovimientoAl);
            //        }
            //        else
            //        {
            //            item.ModificadoPor = usuario;
            //            item.FechaModificacion = DateTime.Now;
            //            item.FlagActivo = false;
            //            item.FlagEliminado = true;
            //            if (item.TipoEliminacionHId != null)
            //            {
            //                item.UsuarioEliminaconId = usuarioId;
            //                item.FechaEliminacion = DateTime.Now;
            //            }

            //            item.AlmacenMovimiento = new AlmacenMovimiento()
            //            {
            //                AlmacenRegistroId = item.AlmacenRegistroId,
            //                TipoAlmacenMovimientoId = (int)TipoAlmacenMovimiento.Elmininado,
            //                Cantidad = item.ValorMovimiento,
            //                FechaMovimiento = DateTime.Now,
            //                CreadoPor = usuario,
            //                FechaCreacion = DateTime.Now,
            //                FlagActivo = true,
            //                FlagEliminado = false,
            //                MotivoEliminacion = item.MotivoEliminacion
            //            };

            //            ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacen(item);

            //            var receptorMovimiento = new ReceptorMovimiento()
            //            {
            //                ReceptorId = item.ReceptorId,
            //                AlmacenMovimientoId = item.AlmacenMovimiento.AlmacenMovimientoId,
            //                CreadoPor = usuario,
            //                FechaCreacion = DateTime.Now,
            //                FlagActivo = true,
            //                FlagEliminado = false,
            //            };

            //            ServiceManager<ReceptorSvc>.Provider.RegistrarReceptorMovimiento(receptorMovimiento);
            //        }                    
            //    }
            //}

            ServiceManager<BSAnalisisSvc>.Provider.RegistrarEliminarHemoNew(almacenRegistro, usuarioId, (int)TipoAlmacenMovimiento.Elmininado);

            SessionHelper.Set("EliminaHemo", new List<AlmacenRegistro>());

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemoFraccionado(List<AlmacenRegistro> almacenRegistro)
        {

            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            ServiceManager<BSAnalisisSvc>.Provider.RegistrarEliminarHemoNew(almacenRegistro, usuarioId, (int)TipoAlmacenMovimiento.Elmininado);

            SessionHelper.Set("EliminaHemo", new List<AlmacenRegistro>());

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarFraccionamientoHemo(List<AlmacenRegistro> almacenRegistro)
        {

            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            ServiceManager<BSAnalisisSvc>.Provider.EliminarFraccionamientoHemoNew(almacenRegistro, usuarioId);

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemoEliminaFracc(List<AlmacenRegistro> almacenRegistro)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            foreach (var item in almacenRegistro)
            {               

                if (item.ValorMovimiento > 0)
                {

                    var bsFracc = new BSFraccionamiento()
                    {
                        BSFraccionamientoId = item.BSFraccionamientoId,
                        BSAnalisisId = (int)item.BSAnalisisId,
                        ModificadoPor = usuario,
                        FechaModificacion = DateTime.Now,
                        TipoEliminacionHId = item.TipoEliminacionHId,
                        UsuarioEliminaconId = usuarioId,
                        FechaEliminacion = DateTime.Now,
                        MotivoEliminacion = item.MotivoEliminacion,
                        FlagActivo = false,
                        FlagEliminado = true
                    };

                    ServiceManager<BSAnalisisSvc>.Provider.RegistrarEliminaFraccHemo(bsFracc);

                    var receptorMovimiento = new ReceptorMovimiento()
                    {
                        ReceptorId = item.ReceptorId,
                        BSFraccionamientoId = item.BSFraccionamientoId,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        FlagEliminado = false,
                    };

                    ServiceManager<ReceptorSvc>.Provider.RegistrarReceptorMovimiento(receptorMovimiento);
                }
            }

            SessionHelper.Set("EliminaHemo", new List<AlmacenRegistro>());

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemoReingresoAlmacen(List<AlmacenRegistro> almacenRegistro)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            foreach (var item in almacenRegistro)
            {
                if (item.ValorMovimiento > 0)
                {
                    item.FlagActivo = true;
                    item.FlagEliminado = false;
                    if (item.AlmacenRegistroId == 0)
                    {
                        item.CreadoPor = usuario;
                        item.FechaCreacion = DateTime.Now;
                    }
                    else
                    {
                        item.ModificadoPor = usuario;
                        item.FechaModificacion = DateTime.Now;

                        item.AlmacenMovimiento = new AlmacenMovimiento()
                        {
                            AlmacenRegistroId = item.AlmacenRegistroId,
                            TipoAlmacenMovimientoId = (int)TipoAlmacenMovimiento.Reingreso,
                            Cantidad = item.ValorMovimiento,
                            FechaMovimiento = DateTime.Now,
                            CreadoPor = usuario,
                            FechaCreacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false,
                        };
                    }

                    ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacen(item);

                    var receptor = ServiceManager<ReceptorSvc>.Provider.ObtenerReceptorSalida(item.NroBolsaHemo);
                    if (receptor != null)
                        item.ReceptorId = receptor.ReceptorId;
                    else
                        item.ReceptorId = ServiceManager<ReceptorSvc>.Provider.ObtenerReceptorHospital().ReceptorId;

                    ServiceManager<ReceptorSvc>.Provider.DevolucionReceptorMovimiento(item.ReceptorId, item.AlmacenRegistroId, usuario);

                    var receptorMovimiento = new ReceptorMovimiento()
                    {
                        ReceptorId = item.ReceptorId,
                        AlmacenMovimientoId = item.AlmacenMovimiento.AlmacenMovimientoId,
                        BSFraccionamientoId = item.BSFraccionamientoId,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        FlagEliminado = false,
                    };

                    ServiceManager<ReceptorSvc>.Provider.RegistrarReceptorMovimiento(receptorMovimiento);
                }
            }

            SessionHelper.Set("ReingresoHemo", new List<AlmacenRegistro>());

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerHemoSalidaReceptor(int evalId, int bsAnalisisId, int bsFraccId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            var registro = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoSalidaReceptor(evalId, bsAnalisisId, bsFraccId);

            return Json(registro, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerHemoEliminado(int evalId, int bsAnalisisId, int bsFraccId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            var registro = ServiceManager<BSAnalisisSvc>.Provider.ObtenerHemoEliminado(evalId, bsAnalisisId, bsFraccId);

            return Json(registro, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemoAdmAlmacenamiento(int BSid, string FenotipoRH, string SelloCalidad, List<BSFraccionamiento> bsFraccionamiento)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();
            var bsAnalisisID = 0;
            var selloCalidadFinal = (SelloCalidad ?? String.Empty).Trim();
            if (String.IsNullOrWhiteSpace(selloCalidadFinal))
            {
                selloCalidadFinal = ServiceManager<BSAnalisisSvc>.Provider.ObtenerSelloCalidadAlmacenamiento(BSid);
            }

            if(bsFraccionamiento != null)
            {

                foreach (var item in bsFraccionamiento)
                {
                    item.CreadoPor = usuario;
                    item.FechaCreacion = DateTime.Now;
                    item.FlagActivo = true;
                    item.FlagEliminado = false;

                    ServiceManager<BSAnalisisSvc>.Provider.RegistrarHemoFraccionamientoUpd(item);

                    var almacenRegistro = new AlmacenRegistro()
                    {
                        EvaluacionId = item.EvaluacionId,
                        BSAnalisisId = item.BSAnalisisId,
                        AlmacenId = (int)Almacen.Principal,
                        BSFraccionamientoId = item.BSFraccionamientoId,
                        AlmacenRegistroId = 0,
                        FechaIngreso = DateTime.Now,
                        ValorMovimiento = item.Valor,
                        ValorAlmacen = item.ValorHemocomponente - item.Valor,
                        SelloCalidad = selloCalidadFinal,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        FlagEliminado = false,
                        AlmacenMovimiento = new AlmacenMovimiento()
                        {
                            AlmacenRegistroId = 0,
                            TipoAlmacenMovimientoId = item.ValorHemocomponente == 0 ? (int)TipoAlmacenMovimiento.Entrada : (int)TipoAlmacenMovimiento.Ajuste,
                            Cantidad = item.Valor - item.ValorHemocomponente,
                            FechaMovimiento = DateTime.Now,
                            CreadoPor = usuario,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = usuario,
                            FechaModificacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false,
                        }
                    };

                    item.ModificadoPor = usuario;
                    item.FechaModificacion = DateTime.Now;

                    ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacenAdm(almacenRegistro);
                    
                    bsAnalisisID = item.BSAnalisisId;
                };

            }

            ServiceManager<BSAnalisisSvc>.Provider.ActualizarFenotipoRHSelloCalidadALM(BSid, FenotipoRH, selloCalidadFinal);
            ServiceManager<BSAnalisisSvc>.Provider.ActualizarSelloCalidadAlmacenamiento(BSid, selloCalidadFinal, usuario);

            return Json(new { success = true, SelloCalidad = selloCalidadFinal }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarHemoAdmAlmacenamientoHD(int BSid, string FenotipoRH, int? raiId, string SelloCalidad, List<BSFraccionamiento> bsFraccionamiento)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();
            var bsAnalisisID = 0;
            var selloCalidadFinal = (SelloCalidad ?? String.Empty).Trim();
            if (String.IsNullOrWhiteSpace(selloCalidadFinal))
            {
                selloCalidadFinal = ServiceManager<BSAnalisisSvc>.Provider.ObtenerSelloCalidadAlmacenamiento(BSid);
            }

            if (bsFraccionamiento != null)
            {

                foreach (var item in bsFraccionamiento)
                {
                    item.CreadoPor = usuario;
                    item.FechaCreacion = DateTime.Now;
                    item.FlagActivo = true;
                    item.FlagEliminado = false;

                    ServiceManager<BSAnalisisSvc>.Provider.RegistrarHemoFraccionamientoUpd(item);

                    var almacenRegistro = new AlmacenRegistro()
                    {
                        EvaluacionId = item.EvaluacionId,
                        BSAnalisisId = item.BSAnalisisId,
                        AlmacenId = (int)Almacen.Principal,
                        BSFraccionamientoId = item.BSFraccionamientoId,
                        AlmacenRegistroId = 0,
                        FechaIngreso = DateTime.Now,
                        ValorMovimiento = item.Valor,
                        ValorAlmacen = item.ValorHemocomponente - item.Valor,
                        SelloCalidad = selloCalidadFinal,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        FlagEliminado = false,
                        AlmacenMovimiento = new AlmacenMovimiento()
                        {
                            AlmacenRegistroId = 0,
                            TipoAlmacenMovimientoId = item.ValorHemocomponente == 0 ? (int)TipoAlmacenMovimiento.Entrada : (int)TipoAlmacenMovimiento.Ajuste,
                            Cantidad = item.Valor - item.ValorHemocomponente,
                            FechaMovimiento = DateTime.Now,
                            CreadoPor = usuario,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = usuario,
                            FechaModificacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false,
                        }
                    };

                    item.ModificadoPor = usuario;
                    item.FechaModificacion = DateTime.Now;

                    ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacenAdm(almacenRegistro);

                    bsAnalisisID = item.BSAnalisisId;
                };

            }

            ServiceManager<BSAnalisisSvc>.Provider.ActualizarFenotipoRHSelloCalidadRAIALM(BSid, FenotipoRH, selloCalidadFinal, raiId);
            ServiceManager<BSAnalisisSvc>.Provider.ActualizarSelloCalidadAlmacenamiento(BSid, selloCalidadFinal, usuario);

            return Json(new { success = true, SelloCalidad = selloCalidadFinal }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerReceptorHospital()
        {            
            var registro = ServiceManager<ReceptorSvc>.Provider.ObtenerReceptorHospital();

            return Json(registro, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerReceptorSalida(string nroBolsa)
        {
            var registro = ServiceManager<ReceptorSvc>.Provider.ObtenerReceptorSalida(nroBolsa);

            return Json(registro, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarNroBolsaAptoDonante(int bsAnio, string bsBolsa)
        {
            var result = ServiceManager<BSAnalisisSvc>.Provider.ValidarNroBolsaAptoDonante(bsAnio, bsBolsa);

            return Json(result, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region CripPrecipitado
        public ActionResult RegistroCrioPrecipitado()
        {
            return View();
        }
        public JsonResult ListarHemoPlasmaAlmacenado(int? anio, string nroBolsa, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemoPlasmaAlmacenado(anio, nroBolsa, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarHemoCrioAlmacenar(int? anio, string nroBolsa, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarHemoCrioAlmacenar(anio, nroBolsa, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<AlmacenRegistro>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarPlasmaAlmacenado(int? anio, string nroBolsa)
        {
            var registro = ServiceManager<BSAnalisisSvc>.Provider.ValidarPlasmaAlmacenado(anio, nroBolsa);
            return Json(registro, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarCrioAlmacen(List<AlmacenRegistro> almacenRegistro)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            foreach (var item in almacenRegistro)
            {

                item.CreadoPor = usuario;
                item.FechaCreacion = DateTime.Now;
                item.ModificadoPor = usuario;
                item.FechaModificacion = DateTime.Now;
                item.FlagActivo = true;
                item.FlagEliminado = false;
                item.UsuarioEliminaconId = usuarioId;

            }

            ServiceManager<BSAnalisisSvc>.Provider.RegistrarCrioAlmacen(almacenRegistro);

            return Json(true, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Reportes

        #endregion

        #region Corregir Lote Donante
        public ActionResult EliminarLoteDonante()
        {            
            return View();
        }
        public JsonResult ListarEvaluacionDonante(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, DateTime? fecha, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarEvaluacionDonante(periodo, nombreCompleto, anio, numeroLote, estadoEvaluacionId, fecha, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarEvaluacionAlm(int evaluacionId)
        {
            var bResultado = ServiceManager<BSAnalisisSvc>.Provider.ValidarHemoAlmacenado(evaluacionId);
            
            return Json(bResultado, JsonRequestBehavior.AllowGet);

        }

        public JsonResult EliminaEvaluacionLote(int evaluacionId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<BSAnalisisSvc>.Provider.EliminarEvaluacionLote(evaluacionId);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Impresión Equiqueta
        public ActionResult ImpresionEtiquetasLote()
        {
            return View();
        }
       
        public JsonResult ListarEtiquetasLote(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, DateTime? fecha, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarEvaluacionDonante(periodo, nombreCompleto, anio, numeroLote, estadoEvaluacionId, fecha, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Serologia
        public ActionResult SerologiaHD()
        {

            return View();
        }
        public JsonResult RegistrarSerologiaHD(int BSid, string FenotipoRH, int? raiId)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();

            ServiceManager<BSAnalisisSvc>.Provider.ActualizarFenotipoRHRAI(BSid, FenotipoRH, raiId);

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}
