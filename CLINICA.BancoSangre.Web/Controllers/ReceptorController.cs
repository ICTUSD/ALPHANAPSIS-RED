using CLINICA.BancoSangre.Documentos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class ReceptorController : Base
    {
        // GET: Receptor
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ReceptorHD()
        {
            return View();
        }

        public JsonResult ListarReceptor(string codigo, string codigoInterno, string nombres, string histClinica, int? idMedico, bool? estado, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ReceptorSvc>.Provider.ListarReceptor(codigo, codigoInterno, nombres, histClinica, idMedico, estado, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Receptor>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarReceptorConsultorio(int id, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ReceptorSvc>.Provider.ListarConsultaInterna(id, pageNumber, pageSize, out nroTotalRegistros);
            var datos = new jPagination<ReceptorConsultorio>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarHistoricoSalida(int id, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ReceptorSvc>.Provider.ListarHistoricoSalida(id, pageNumber, pageSize, out nroTotalRegistros);
            var datos = new jPagination<ReceptorMovimiento>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarDonantesReceptor(int id, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ReceptorSvc>.Provider.ListarDonantes(id, pageNumber, pageSize, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarHistoricoDevolucion(int id, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ReceptorSvc>.Provider.ListarHistoricoDevolucion(id, pageNumber, pageSize, out nroTotalRegistros);
            var datos = new jPagination<ReceptorMovimiento>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }
       
        public JsonResult ObtenerReceptor(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Receptor = ServiceManager<ReceptorSvc>.Provider.ObtenerReceptor(id);
            return Json(Receptor, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerReceptorConsultorio(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Receptor = ServiceManager<ReceptorSvc>.Provider.ObtenerReceptorConsultorio(id);
            return Json(Receptor, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarReceptor(Receptor objReceptor)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objReceptor.ReceptorId == 0)
            {
                var correlativo = ServiceManager<CorrelativoSvc>.Provider.RegistrarCorrelativo((int)TipoCorrelativo.RECEPTOR, usuario);
                objReceptor.CodigoReceptor = correlativo.CodigoAutogenerado;

                objReceptor.CreadoPor = usuario;
                objReceptor.FechaCreacion = DateTime.Now;
                objReceptor.FlagActivo = true;
                objReceptor.FlagEliminado = false;
            }
            else
            {
                objReceptor.CreadoPor = usuario;
                objReceptor.ModificadoPor = usuario;
                objReceptor.FechaModificacion = DateTime.Now;
            }
            ServiceManager<ReceptorSvc>.Provider.RegistrarReceptor(objReceptor);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegistrarReceptorConsultorio(ReceptorConsultorio objReceptorConsultorio)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            if (objReceptorConsultorio.ReceptorConsultorioId == 0)
            {
                objReceptorConsultorio.CreadoPor = usuario;
                objReceptorConsultorio.FechaCreacion = DateTime.Now;
                objReceptorConsultorio.FlagActivo = true;
                objReceptorConsultorio.FlagEliminado = false;
            }
            else
            {
                objReceptorConsultorio.ModificadoPor = usuario;
                objReceptorConsultorio.FechaModificacion = DateTime.Now;
            }

            ServiceManager<ReceptorSvc>.Provider.RegistrarReceptorConsultorio(objReceptorConsultorio);

            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EliminarReceptor(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<ReceptorSvc>.Provider.EliminarReceptor(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarEstadoReceptor(int id, bool estado)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<ReceptorSvc>.Provider.CambiarEstadoReceptor(id, estado, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarCodigoReceptor(string codigo, int idReceptor)
        {
            var flg = ServiceManager<ReceptorSvc>.Provider.ValidarCodigoReceptor(codigo, idReceptor);

            return Json(flg, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarReceptor(int? tipoDocumento, string numeroDocumento)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var Receptor = ServiceManager<ReceptorSvc>.Provider.ValidarReceptor(tipoDocumento, numeroDocumento);
            var flg = Receptor != null;
            return Json(flg, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambioReceptor(int receptorId, string newReceptor)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();

            ServiceManager<ReceptorSvc>.Provider.CambioReceptor(receptorId, newReceptor);

            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObtenerDatosReceptor(int tipoDoc, string nroDoc)
        {
            var dataRecep = new Receptor();

            var dataBD = ServiceManager<ReceptorSvc>.Provider.DatosReceptor(tipoDoc, nroDoc);

            if (dataBD == null)
            {
                var dataReniec = ConsultaReniec.ConsultaDataReniec(nroDoc);
                if (dataReniec.data != null)
                {
                    dataRecep = new Receptor()
                    {
                        Nombres = dataReniec.data.nombres,
                        ApellidoPaterno = dataReniec.data.apellido_paterno,
                        ApellidoMaterno = dataReniec.data.apellido_materno,
                        TipoDocumentoId = 1,
                        NroDocumento = dataReniec.data.numero,
                        Sexo = dataReniec.data.sexo
                    };
                    if (!string.IsNullOrEmpty(dataReniec.data.fecha_nacimiento))
                        dataRecep.FechaNacimiento = DateTime.Parse(dataReniec.data.fecha_nacimiento);
                }
                else
                    dataRecep = null;
            }
            else
            {
                dataRecep = new Receptor()
                {
                    ReceptorId = dataBD.ReceptorId,
                    GrupoId = dataBD.GrupoId,
                    FactorId = dataBD.FactorId,
                    CodigoReceptor = dataBD.CodigoReceptor,
                    Nombres = dataBD.Nombres,
                    ApellidoPaterno = dataBD.ApellidoPaterno,
                    ApellidoMaterno = dataBD.ApellidoMaterno,
                    FechaNacimiento = dataBD.FechaNacimiento,
                    Sexo = dataBD.Sexo,
                    NroDocumento = dataBD.NroDocumento,
                    TipoDocumentoId = dataBD.TipoDocumentoId,
                };

            }


            return Json(dataRecep, JsonRequestBehavior.AllowGet);
        }
    }
}
