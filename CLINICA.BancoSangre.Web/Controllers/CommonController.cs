using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class CommonController : Base
    {
        public JsonResult ListarAniosFraccionamiento()
        {
            var result = ServiceManager<FraccionamientoSvc>.Provider
                .ListarAniosFraccionamiento()
                .Select(anio => new { Value = anio, Text = anio })
                .ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarMesesFraccionamiento(int? anio)
        {
            var result = ServiceManager<FraccionamientoSvc>.Provider
                .ListarMesesFraccionamiento(anio)
                .Select(mes => new { Value = mes, Text = ObtenerNombreMes(mes) })
                .ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarReceptores(int? anio, int? mes)
        {
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarEvaluaciones();
            var result = registros.Where(p => p.Receptor.ReceptorId != 0 && (anio == null || p.FechaCreacion.Year == anio) && (mes == null || p.FechaCreacion.Month == mes) && p.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto).
                GroupBy(m => new { Value = m.Receptor.ReceptorId, Text = m.Receptor.NombreCompleto }).
                Select(m => new { Value = m.Key.Value, Text = m.Key.Text }).OrderBy(p => p.Text).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarAnios()
        {
            var result = ServiceManager<PostulanteSvc>.Provider
                .ListarAniosEvaluacionesAptas()
                .Select(anio => new { Value = anio, Text = anio })
                .ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarMeses(int? anio)
        {
            var result = ServiceManager<PostulanteSvc>.Provider
                .ListarMesesEvaluacionesAptas(anio)
                .Select(mes => new { Value = mes, Text = ObtenerNombreMes(mes) })
                .ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        private static string ObtenerNombreMes(int mes)
        {
            var cultura = CultureInfo.GetCultureInfo("es-PE");
            var nombre = cultura.DateTimeFormat.GetMonthName(mes);
            return cultura.TextInfo.ToTitleCase(nombre);
        }

        public JsonResult ListarDias(int? anio, int? mes)
        {            
            var result = new[] { new { Value = 0, Text = Util.Get<string>("Select.Seleccione") } };

            if (anio != null && mes != null)
            {
                var cantD = DateTime.DaysInMonth((int)anio, (int)mes);
                
                var lstDias = result.ToList();

                for (int iix = 1; iix <= cantD; iix++)
                {
                    var d = new { Value = iix, Text = iix.ToString() };
                    lstDias.Add(d);
                }

                return Json(lstDias, JsonRequestBehavior.AllowGet);
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarPerfiles()
        {
            var registros = ServiceManager<UsuarioSvc>.Provider.ListarPerfil();
            var result = registros.Select(m => new { m.PerfilId, m.Nombre }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarTipoEliminacionH()
        {
            var registros = ServiceManager<TipoEliminacionHSvc>.Provider.ListarTipoEliminacion();
            var result = registros.Select(m => new { m.TipoEliminacionHId, m.Nombre }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarTipoEliminacionHAlm()
        {
            var registros = ServiceManager<TipoEliminacionHSvc>.Provider.ListarTipoEliminacionHemoAlm();
            var result = registros.Select(m => new { m.TipoEliminacionHId, m.Nombre }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarTipoEliminacionHFracc()
        {
            var registros = ServiceManager<TipoEliminacionHSvc>.Provider.ListarTipoEliminacionHemoFracc();
            var result = registros.Select(m => new { m.TipoEliminacionHId, m.Nombre }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarTipoEliminacionE()
        {
            var registros = ServiceManager<BSAnalisisSvc>.Provider.ListarTipoEliminacionE();
            var result = registros.Select(m => new { m.TipoEliminacionEId, m.Nombre }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarTipoParentesco()
        {
            var registros = ServiceManager<PostulanteSvc>.Provider.ListarTipoParentesco();
            var result = registros.Select(m => new { m.TipoParentescoId, m.Nombre }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarCargos()
        {
            var registros = ServiceManager<UsuarioSvc>.Provider.ListarCargos();
            var result = registros.Select(m => new { m.CargoId, m.Nombre }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarEspecialidad()
        {
            var registros = ServiceManager<EspecialidadSvc>.Provider.ListarEspecialidad();
            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarTipoCentroSalud()
        {
            var registros = ServiceManager<TipoCentroSaludSvc>.Provider.ListarTipoCentroSalud();
            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarCorreoUsuario(string correo, int idUsuario)
        {
            var flg = ServiceManager<UsuarioSvc>.Provider.ValidarCodigoUsuario(correo, idUsuario);

            return Json(flg, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarCodigoUsuario(string codigo, int idUsuario)
        {
            var flg = ServiceManager<UsuarioSvc>.Provider.ValidarCodigoUsuario(codigo, idUsuario);

            return Json(flg, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarUserName(string username, int idUsuario)
        {
            var flg = ServiceManager<UsuarioSvc>.Provider.ValidarUserName(username, idUsuario);

            return Json(flg, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerUsuario(int id)
        {
            var usuario = ServiceManager<UsuarioSvc>.Provider.ObtenerUsuario(id);

            return Json(usuario, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarDepartamentoProvinciaDistrito(string query)
        {
            var lista = ServiceManager<UbigeoSvc>.Provider.ListarDepartamentoProvinciaDistrito(query);
            return Json(lista, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListarReceptor(string query)
        {
            var lista = ServiceManager<ReceptorSvc>.Provider.ListarReceptor(query);
            return Json(lista, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerTipoDocumento(int tipoDocumentoId)
        {
            var lista = ServiceManager<TipoDocumentoSvc>.Provider.ObtenerTipoDocumento(tipoDocumentoId);
            return Json(lista, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FiltrarPostulante(string query, int? tipoDocumento)
        {
            var lista = ServiceManager<PostulanteSvc>.Provider.FiltrarPostulante(query, tipoDocumento);
            return Json(lista, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FiltrarNumeroBolsa(int? anio, string numeroBolsa)
        {
            var evaluacion = ServiceManager<BSAnalisisSvc>.Provider.ListarAnalisisPostulante(anio, numeroBolsa);
            var user = new MetodosUtiles().ObtenerUsuarioLogueado();
            var usuario = ServiceManager<UsuarioSvc>.Provider.ObtenerUsuario(user);
            var resul = new { usuario = usuario, evaluacion = evaluacion };
            return Json(resul, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarDepartamento()
        {
            var lista = ServiceManager<UbigeoSvc>.Provider.ListarDepartamento();
            var departamentos = lista.Select(p => new { p.Departamento, p.DepartamentoId }).ToList();
            return Json(departamentos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarProvincia(string departamentoId)
        {
            var lista = ServiceManager<UbigeoSvc>.Provider.ListarProvincia(departamentoId);
            var provincias = lista.Select(p => new { p.Provincia, p.ProvinciaId }).ToList();
            return Json(provincias, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarProvincia(string departamentoId, string provinciaId)
        {
            var lista = ServiceManager<UbigeoSvc>.Provider.ListarDistrito(departamentoId, provinciaId);
            var distritos = lista.Select(p => new { p.Distrito, p.DistritoId }).ToList();
            return Json(distritos, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GenerarCodigoParametrica(int tipoCorrelativo)
        {
            var usuario = new MetodosUtiles().ObtenerUsuarioLogueado();
            var correlativo = ServiceManager<CorrelativoSvc>.Provider.RegistrarCorrelativo(tipoCorrelativo, usuario);
            return Json(correlativo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarGrupo()
        {
            var registros = ServiceManager<GrupoSvc>.Provider.ListarGrupo();
            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarFactor()
        {
            var registros = ServiceManager<FactorSvc>.Provider.ListarFactor();
            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarInstitucion()
        {
            var registros = ServiceManager<InstitucionSvc>.Provider.ListarInstitucion();
            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarHemocomponente()
        {
            var registros = ServiceManager<HemocomponenteSvc>.Provider.ListarHemocomponente();
            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarTipoDonacion()
        {
            var registros = ServiceManager<TipoDonacionSvc>.Provider.ListarTipoDonacion();
            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarEstadoCivil()
        {
            var registros = ServiceManager<EstadoCivilSvc>.Provider.ListarEstadoCivil();
            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarConsultorio()
        {
            var registros = ServiceManager<ConsultorioSvc>.Provider.ListarConsultorio();
            return Json(registros, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarCombosPostulante()
        {
            var estadoCivil = ServiceManager<EstadoCivilSvc>.Provider.ListarEstadoCivil();
            var grupoSanguineo = ServiceManager<GrupoSvc>.Provider.ListarGrupo();
            var factor = ServiceManager<FactorSvc>.Provider.ListarFactor();
            var tipoDonacion = ServiceManager<TipoDonacionSvc>.Provider.ListarTipoDonacion();
            var tipoDonante = ServiceManager<TipoDonanteSvc>.Provider.ListarTipoDonante();
            var tipoDocumento = ServiceManager<TipoDocumentoSvc>.Provider.ListarTipoDocumento();
            var tipoExclusion = ServiceManager<TipoExclusionSvc>.Provider.ListarTipoExclusion();
            var lista = new
            {
                EstadoCivil = estadoCivil,
                GrupoSanguineo = grupoSanguineo,
                Factor = factor,
                TipoDonacion = tipoDonacion,
                TipoDocumentoIdentidad = tipoDocumento,
                TipoDonante = tipoDonante,
                TipoExclusion = tipoExclusion
            };
            return Json(lista, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarCombosReceptor()
        {
            var consultorio = ServiceManager<ConsultorioSvc>.Provider.ListarConsultorio();
            var procedencia = ServiceManager<ConsultorioSvc>.Provider.ListarProcedencia();
            var grupoSanguineo = ServiceManager<GrupoSvc>.Provider.ListarGrupo();
            var factor = ServiceManager<FactorSvc>.Provider.ListarFactor();
            var medico = ServiceManager<MedicoSvc>.Provider.ListarMedicos();
            var tipoDocumento = ServiceManager<TipoDocumentoSvc>.Provider.ListarTipoDocumento();
            var lista = new
            {
                Consultorio = consultorio,
                Procedencia = procedencia,
                GrupoSanguineo = grupoSanguineo,
                Factor = factor,
                Medico = medico,
                TipoDocumento = tipoDocumento
            };
            return Json(lista, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarCombosMedico()
        {
            
            var tipoDocumento = ServiceManager<TipoDocumentoSvc>.Provider.ListarTipoDocumento();
            var lista = new
            {
                
                TipoDocumento = tipoDocumento
            };
            return Json(lista, JsonRequestBehavior.AllowGet);
        }
        public JsonResult FiltrarReceptor(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 3)
            {
                return Json(new List<Receptor>(), JsonRequestBehavior.AllowGet);
            }

            var lista = ServiceManager<ReceptorSvc>.Provider.FiltrarReceptor(query);
            return Json(lista, JsonRequestBehavior.AllowGet);
        }
        public JsonResult FiltrarMedico(string query)
        {
            var lista = ServiceManager<MedicoSvc>.Provider.FiltrarMedico(query);
            return Json(lista, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarCorreoMedico(string correo, int idMedico)
        {
            var flg = ServiceManager<MedicoSvc>.Provider.ValidarCorreoMedico(correo, idMedico);

            return Json(flg, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerMedico(int id)
        {
            var medico = ServiceManager<MedicoSvc>.Provider.ObtenerMedico(id);

            return Json(medico, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidarCodigoMedico(string codigo, int idMedico)
        {
            var flg = ServiceManager<MedicoSvc>.Provider.ValidarCodigoMedico(codigo, idMedico);

            return Json(flg, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ListarTipoRAI()
        {
            var lista = Util.EnumToList<TipoRAI>();
            List<Tuple<int, string>> combo = new List<Tuple<int, string>>();

            foreach (TipoRAI item in lista)
            {
                combo.Add(new Tuple<int, string>((int)item, Utilitarios.Util.GetEnumDescription(item)));
            }
            return Json(combo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult KeepActiveSession()
        {
            var user = Session["LoginUsuario"];
            var usuarioId = Session["UsuarioId"];

            return Json(true, JsonRequestBehavior.AllowGet);
        }
    }
}
