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
    public class PruebaCompatibilidadController : Base
    {
        // GET: PruebaCompatibilidad
        public ActionResult Index()
        {
            return View();
        }
        public JsonResult ListarReceptorPruebaCompatibilidad(int? receptorId, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<ReceptorSvc>.Provider.ListarReceptorPruebaCompatibilidad(receptorId, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Receptor>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RegistrarCompatibilidad(int ReceptorId,int BSAnalisisId, int? HemocomponenteId, int? ResponsableId,int TipoPruebaCompatibilidadId, 
                                                  bool? TarjetaLiss, bool? Salina, bool? Termica, bool? Coombs, string ComTarjetaLiss,
                                                  string ComSalina, string ComTermica, string ComCoombs)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var prueba = new PruebaCompatibilidad()
            {
                CreadoPor = usuario,
                ReceptorId = ReceptorId,
                FechaCreacion = DateTime.Now,
                FlagActivo = true,
                FlagEliminado = false,
                BSAnalisisId = BSAnalisisId,
                HemocomponenteId = HemocomponenteId,
                TarjetaLiss = TarjetaLiss,
                Salina = Salina,
                Termica = Termica,
                Coombs = Coombs,
                TipoPruebaCompatibilidadId = TipoPruebaCompatibilidadId,
                ComentarioTarjetaLiss = ComTarjetaLiss,
                ComentarioCoombs = ComCoombs,
                ComentarioSalina = ComSalina,
                ComentarioTermica = ComTermica,
                ResposableId = ResponsableId
            };           
            ServiceManager<BSAnalisisSvc>.Provider.RegistrarPruebaCompatibilidad(prueba);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarPruebasCompatibilidad(int id, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarPruebasCompatibilidad(id, pageNumber, pageSize, out nroTotalRegistros);
            var datos = new jPagination<PruebaCompatibilidad>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarUltimasPruebasCompatibilidad(int? receptorId, string busquedaGeneral, int pageNumber, int pageSize)
        {
            var nroTotalRegistros = 0;
            var pagina = pageNumber < 1 ? 1 : pageNumber;
            var filas = pageSize < 1 ? 10 : Math.Min(pageSize, 100);
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarUltimasPruebasCompatibilidad(receptorId, busquedaGeneral, pagina, filas, out nroTotalRegistros);
            var datos = new jPagination<PruebaCompatibilidad>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObtenerBarcodeCompatibilidadHemo(string numeroBolsa, string numeroBolsaHemo, string FechaCompatibilidad)
        {
            var evaluacion = ServiceManager<EvaluacionSvc>.Provider.ObtenerEvaluacion_x_Bolsa(numeroBolsa);
            var ruta = Util.ObtenerRutaBarcode(numeroBolsaHemo);
            if (System.IO.File.Exists(ruta))
                System.IO.File.Delete(ruta);
            ruta = new Barcode().Generar(numeroBolsaHemo, FechaCompatibilidad);

            var img = System.IO.File.ReadAllBytes(ruta);
            var base64 = Convert.ToBase64String(img);
            var resultado = new
            {
                Factor = evaluacion.Postulante.Factor,
                Grupo = evaluacion.Postulante.Grupo,
                CentroSalud = evaluacion.CentroSalud,
                NroLote = evaluacion.NumeroLoteDonante,
                //NroLote = evaluacion.NumeroLoteCandidato,
                FechaCreacionStr = evaluacion.FechaCreacionStr,
                BarCode = numeroBolsaHemo,
                img = base64,
                NombreCompleto = evaluacion.Postulante.NombreCompleto
            };
            //var result = new { BarCode = numeroBolsa, img = base64 };
            return Json(resultado, JsonRequestBehavior.AllowGet);
        }

        public JsonResult EliminarPruebaCompatibilidad(int id)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<BSAnalisisSvc>.Provider.EliminarPruebaCompatibilidad(id, usuario);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarTiposReaccionAdversa()
        {
            var tipos = ServiceManager<BSAnalisisSvc>.Provider.ListarTiposReaccionAdversa()
                .Select(tipo => new
                {
                    tipo.TipoReaccionAdversaId,
                    tipo.Nombre
                })
                .ToList();

            return Json(tipos, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult RegistrarReaccionAdversa(int pruebaCompatibilidadId, int tipoReaccionAdversaId, string observacionReaccionAdversa)
        {
            if (pruebaCompatibilidadId <= 0 || tipoReaccionAdversaId <= 0)
                return Json(new { success = false, mensaje = "Seleccione una reacción adversa válida." });

            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            ServiceManager<BSAnalisisSvc>.Provider.RegistrarReaccionAdversa(pruebaCompatibilidadId, tipoReaccionAdversaId, observacionReaccionAdversa, usuario);
            return Json(new { success = true, mensaje = "La reacción adversa fue registrada correctamente." });
        }

        public JsonResult ValidarPruebaCompatibilidad(int idReceptor, int idBsAnalisis, int idHemo)
        {
            var flg = ServiceManager<BSAnalisisSvc>.Provider.ValidarPruebaCompatibilidad(idReceptor, idBsAnalisis, idHemo);

            return Json(flg, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidarLoteAptoDonante(int bsId)
        {
            var result = ServiceManager<BSAnalisisSvc>.Provider.ValidarLoteAptoDonante(bsId);

            return Json(result, JsonRequestBehavior.AllowGet);

        }
    }
}
