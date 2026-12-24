using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class InstitucionalController : Base
    {
        // GET: Institucional
        public ActionResult IngresoHemo()
        {
            return View();
        }

        public ActionResult EgresoHemo()
        {
            return View();
        }

        public JsonResult ListarIngresoHemocomponentes(string nroLote, string nombres, string nroBolsa, bool? estado, string busquedaGeneral, int pageNumber, int pageSize, string sortOrder, string sortName)
        {
            var nroTotalRegistros = 0;
            var registros = ServiceManager<InstitucionSvc>.Provider.ListarIngresoHemocomponentes(nroLote, nombres, nroBolsa, estado, busquedaGeneral, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
            var datos = new jPagination<Evaluacion>();
            datos.total = nroTotalRegistros;
            datos.rows = registros;
            return Json(datos, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RegistrarIngresoHemocomponente(Evaluacion evaluacion, List<BSFraccionamiento> bsFraccionamiento)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuarioId = new MetodosUtiles().ObtenerUsuarioIdLogueado();
            var bsAnalisisId = 0;

            evaluacion.CreadoPor = usuario;
            evaluacion.FechaCreacion = DateTime.Now;
            evaluacion.FlagActivo = true;
            evaluacion.FlagEliminado = false;
            evaluacion.EntrevistaDorId = usuarioId;
            evaluacion.CalificadorId = usuarioId;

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

            ServiceManager<InstitucionSvc>.Provider.RegistrarIngresoHemocomponente(evaluacion, bsFraccionamiento);

            return Json(true, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult ListarEgresoHemocomponentes(string nroLote, string nombres, string nroBolsa, bool? estado, int pageNumber, int pageSize, string sortOrder, string sortName)
        //{
        //    var nroTotalRegistros = 0;
        //    var registros = ServiceManager<InstitucionSvc>.Provider.ListarIngresoHemocomponentes(nroLote, nombres, nroBolsa, estado, pageNumber, pageSize, sortOrder, sortName, out nroTotalRegistros);
        //    var datos = new jPagination<Evaluacion>();
        //    datos.total = nroTotalRegistros;
        //    datos.rows = registros;
        //    return Json(datos, JsonRequestBehavior.AllowGet);
        //}
    }
}
