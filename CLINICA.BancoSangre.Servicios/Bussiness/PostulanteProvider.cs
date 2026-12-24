
using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class PostulanteProvider : PostulanteSvc
    {
        private static string[] ObtenerTerminosBusquedaPostulante(params string[] filtros)
        {
            return filtros
                .Where(filtro => !string.IsNullOrWhiteSpace(filtro))
                .SelectMany(filtro => filtro.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(termino => termino.Trim().ToUpperInvariant())
                .Where(termino => termino.Length > 0)
                .Distinct()
                .ToArray();
        }

        public override Evaluacion RegistrarPostulante(Evaluacion evaluacion, List<Protocolo> protocolo, string usuarioActual)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> rep = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> recep = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Evaluacion> eva = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Protocolo> pro = new EfRepositorio<Protocolo>(ctx);
                    IRepositorio<ExamenClinico> exac = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> exaco = new EfRepositorio<ExamenComplementario>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);

                    var usuario = (from a in repUsuario.Table
                                   where a.Username == usuarioActual
                                   select a).FirstOrDefault();

                    //var puedeDonar = (evaluacion.EstadoEvaluacionId != (int)EstadoEvaluacion.NoAptoPermanente);
                    var ENTREVISTADOR_ID = default(int?);
                    var CAMBIOENTREVISTA = false; 
                    var CAMBIOPOSTULANTE = false;
                    var postulanteId = default(int?);
                    var evaluacionId = default(int?);
                    var examenClinicoId = default(int?);
                    var examenComplementarioId = default(int?);
                    var codigoPostulante = "";

                    #region Postulante
                    if (evaluacion.Postulante.PostulanteId == 0)
                    {
                        evaluacion.Postulante.CreadoPor = usuarioActual;
                        evaluacion.Postulante.FechaCreacion = DateTime.Now;
                        evaluacion.Postulante.FlagActivo = true;                        
                        ENTREVISTADOR_ID = usuario.UsuarioId;
                        CAMBIOENTREVISTA = true;

                        if (evaluacion.Postulante.PuedeDonar == false && evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar != null)
                            evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar = evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar.Value.AddHours(23).AddMinutes(59);
                        
                        rep.Insert(evaluacion.Postulante);

                        postulanteId = evaluacion.Postulante.PostulanteId;
                        codigoPostulante = string.Format("{0}{1}", DateTime.Now.ToString("yymm"), postulanteId.ToString());
                        var obj = rep.GetById(postulanteId);
                        obj.CodigoPostulante = codigoPostulante;
                        rep.Update(obj);

                        if (!string.IsNullOrEmpty(evaluacion.Postulante.CodigoPostulanteManual))
                            codigoPostulante = evaluacion.Postulante.CodigoPostulanteManual;

                    }
                    else
                    {
                        postulanteId = evaluacion.Postulante.PostulanteId;
                        var postulanteBD = rep.GetById(postulanteId);
                         
                        var evaluacionBD = eva.GetById(evaluacion.EvaluacionId);

                        CAMBIOENTREVISTA = (postulanteBD.GrupoId != evaluacion.Postulante.GrupoId ||
                        postulanteBD.FactorId != evaluacion.Postulante.FactorId ||
                        postulanteBD.TipoDonacionId != evaluacion.Postulante.TipoDonacionId ||
                        postulanteBD.Nombres != evaluacion.Postulante.Nombres ||
                        postulanteBD.ApellidoPaterno != evaluacion.Postulante.ApellidoPaterno ||
                        postulanteBD.ApellidoMaterno != evaluacion.Postulante.ApellidoMaterno ||
                        postulanteBD.FechaNacimiento != evaluacion.Postulante.FechaNacimiento ||
                        postulanteBD.Sexo != evaluacion.Postulante.Sexo ||
                        postulanteBD.LugarNacimiento != evaluacion.Postulante.LugarNacimiento ||
                        postulanteBD.LugarProcedencia != evaluacion.Postulante.LugarProcedencia ||
                        postulanteBD.CentroTrabajo != evaluacion.Postulante.CentroTrabajo ||
                        postulanteBD.EstadoCivilId != evaluacion.Postulante.EstadoCivilId ||
                        postulanteBD.Domicilio != evaluacion.Postulante.Domicilio ||
                        postulanteBD.Telefono != evaluacion.Postulante.Telefono ||
                        postulanteBD.Celular != evaluacion.Postulante.Celular ||
                        postulanteBD.Ocupacion != evaluacion.Postulante.Ocupacion ||
                        postulanteBD.NumeroDocumento != evaluacion.Postulante.NumeroDocumento ||
                        postulanteBD.TipoDocumentoId != evaluacion.Postulante.TipoDocumentoId ||
                        postulanteBD.Correo != evaluacion.Postulante.Correo ||
                        postulanteBD.LugarNacimientoStr != evaluacion.Postulante.LugarNacimientoStr ||
                        postulanteBD.LugarProcedenciaStr != evaluacion.Postulante.LugarProcedenciaStr ||
                        postulanteBD.PuedeDonar != evaluacion.Postulante.PuedeDonar ||
                        postulanteBD.FechaHastaCuandoNoPuedeDonar != evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar ||
                        postulanteBD.Observacion != evaluacion.Postulante.Observacion);

                        ENTREVISTADOR_ID = (CAMBIOENTREVISTA) ? usuario.UsuarioId: (evaluacionBD == null ? usuario.UsuarioId : evaluacionBD.EntrevistaDorId);                        

                        postulanteBD.GrupoId = evaluacion.Postulante.GrupoId;
                        postulanteBD.FactorId = evaluacion.Postulante.FactorId;
                        postulanteBD.TipoDonacionId = evaluacion.Postulante.TipoDonacionId;
                        postulanteBD.Nombres = evaluacion.Postulante.Nombres;
                        postulanteBD.ApellidoPaterno = evaluacion.Postulante.ApellidoPaterno;
                        postulanteBD.ApellidoMaterno = evaluacion.Postulante.ApellidoMaterno;
                        postulanteBD.FechaNacimiento = evaluacion.Postulante.FechaNacimiento;
                        postulanteBD.Sexo = evaluacion.Postulante.Sexo;
                        postulanteBD.LugarNacimiento = evaluacion.Postulante.LugarNacimiento;
                        postulanteBD.LugarProcedencia = evaluacion.Postulante.LugarProcedencia;
                        postulanteBD.CentroTrabajo = evaluacion.Postulante.CentroTrabajo;
                        postulanteBD.EstadoCivilId = evaluacion.Postulante.EstadoCivilId;
                        postulanteBD.Domicilio = evaluacion.Postulante.Domicilio;
                        postulanteBD.Telefono = evaluacion.Postulante.Telefono;
                        postulanteBD.Celular = evaluacion.Postulante.Celular;
                        postulanteBD.ModificadoPor = usuarioActual;
                        postulanteBD.FechaModificacion = DateTime.Now;
                        postulanteBD.Ocupacion = evaluacion.Postulante.Ocupacion;
                        postulanteBD.NumeroDocumento = evaluacion.Postulante.NumeroDocumento;
                        postulanteBD.TipoDocumentoId = evaluacion.Postulante.TipoDocumentoId;
                        postulanteBD.Correo = evaluacion.Postulante.Correo;
                        postulanteBD.LugarNacimientoStr = evaluacion.Postulante.LugarNacimientoStr;
                        postulanteBD.LugarProcedenciaStr = evaluacion.Postulante.LugarProcedenciaStr;
                        postulanteBD.PuedeDonar = evaluacion.Postulante.PuedeDonar;

                        postulanteBD.LugarDomicilio = evaluacion.Postulante.LugarDomicilio;
                        postulanteBD.LugarDomicilioStr = evaluacion.Postulante.LugarDomicilioStr;
                        postulanteBD.Viaje = evaluacion.Postulante.Viaje;
                        postulanteBD.FechaViaje = evaluacion.Postulante.FechaViaje;
                        postulanteBD.Permanencia = evaluacion.Postulante.Permanencia;
                        postulanteBD.LugarDireccionStr = evaluacion.Postulante.LugarDireccionStr;
                        postulanteBD.ObservacionViaje = evaluacion.Postulante.ObservacionViaje;
                        postulanteBD.LugarDireccion = evaluacion.Postulante.LugarDireccion;

                        if(evaluacionBD != null)
                        {
                            if (evaluacionBD.CodigoPostulante != evaluacion.Postulante.CodigoPostulanteManual)
                            {
                                codigoPostulante = evaluacion.Postulante.CodigoPostulanteManual;
                                CAMBIOPOSTULANTE = true;
                            }
                        }
                        else
                             if (!string.IsNullOrEmpty(evaluacion.Postulante.CodigoPostulanteManual))
                                codigoPostulante = evaluacion.Postulante.CodigoPostulanteManual;


                        if (postulanteBD.PuedeDonar == true)
                        {
                            postulanteBD.FechaHastaCuandoNoPuedeDonar = null;
                            postulanteBD.Observacion = null;
                        }
                        else
                        {
                            postulanteBD.FechaHastaCuandoNoPuedeDonar = evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar;
                            postulanteBD.Observacion = evaluacion.Postulante.Observacion;
                        }
                        rep.Update(evaluacion.Postulante);
                    }

                    #endregion

                    #region Ecamen Clinico
                    if (evaluacion.ExamenClinico.ExamenClinicoId == 0)
                    {
                        var n = new ExamenClinico()
                        {
                            Peso = evaluacion.ExamenClinico.Peso,
                            Talla = evaluacion.ExamenClinico.Talla,
                            PAmmhg = evaluacion.ExamenClinico.PAmmhg,
                            Pulso = evaluacion.ExamenClinico.Pulso,
                            EstadoAccesoVenoso = evaluacion.ExamenClinico.EstadoAccesoVenoso,
                            Observaciones = evaluacion.ExamenClinico.Observaciones,
                            FechaCreacion = DateTime.Now,
                            CreadoPor = usuarioActual,
                            FlagActivo = true,
                            ExaminadorId = (!string.IsNullOrEmpty(evaluacion.ExamenClinico.Peso) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.Talla) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.PAmmhg) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.Pulso) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.EstadoAccesoVenoso) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.Observaciones) ? usuario.UsuarioId : default(int?))
                        };
                        exac.Insert(n);
                        examenClinicoId = n.ExamenClinicoId;
                    }
                    else
                    {
                        examenClinicoId = evaluacion.ExamenClinico.ExamenClinicoId;
                        var examenClinicoBD = exac.GetById(examenClinicoId);
                        examenClinicoBD.ExaminadorId = (examenClinicoBD.Peso != evaluacion.ExamenClinico.Peso ||
                                            examenClinicoBD.Talla != evaluacion.ExamenClinico.Talla ||
                                            examenClinicoBD.PAmmhg != evaluacion.ExamenClinico.PAmmhg ||
                                            examenClinicoBD.Pulso != evaluacion.ExamenClinico.Pulso ||
                                            examenClinicoBD.EstadoAccesoVenoso != evaluacion.ExamenClinico.EstadoAccesoVenoso ||
                                            examenClinicoBD.Observaciones != evaluacion.ExamenClinico.Observaciones) ? usuario.UsuarioId : examenClinicoBD.ExaminadorId;
                        examenClinicoBD.Peso = evaluacion.ExamenClinico.Peso;
                        examenClinicoBD.Talla = evaluacion.ExamenClinico.Talla;
                        examenClinicoBD.PAmmhg = evaluacion.ExamenClinico.PAmmhg;
                        examenClinicoBD.Pulso = evaluacion.ExamenClinico.Pulso;
                        examenClinicoBD.EstadoAccesoVenoso = evaluacion.ExamenClinico.EstadoAccesoVenoso;
                        examenClinicoBD.Observaciones = evaluacion.ExamenClinico.Observaciones;
                        examenClinicoBD.FechaModificacion = DateTime.Now;
                        examenClinicoBD.ModificadoPor = usuarioActual;
                        exac.Update(examenClinicoBD);
                    }
                    #endregion

                    #region Ecamen Clinico
                    if (evaluacion.ExamenComplementario.ExamenComplementarioId == 0)
                    {
                        var n = new ExamenComplementario()
                        {
                            Hematocrito = evaluacion.ExamenComplementario.Hematocrito,
                            VDRLRPR = evaluacion.ExamenComplementario.VDRLRPR,
                            AntiVIH = evaluacion.ExamenComplementario.AntiVIH,
                            HBsAg = evaluacion.ExamenComplementario.HBsAg,
                            AntiCoreVHB = evaluacion.ExamenComplementario.AntiCoreVHB,
                            AntiVHC = evaluacion.ExamenComplementario.AntiVHC,
                            AntiHTLV = evaluacion.ExamenComplementario.AntiHTLV,
                            AntiChagas = evaluacion.ExamenComplementario.AntiChagas,
                            OtrosMalariaBartonella = evaluacion.ExamenComplementario.OtrosMalariaBartonella,
                            GrupoSanguineo = evaluacion.ExamenComplementario.GrupoSanguineo,
                            FactorRh = evaluacion.ExamenComplementario.FactorRh,
                            VarianteDu = evaluacion.ExamenComplementario.VarianteDu,
                            FenotipoRh = evaluacion.ExamenComplementario.FenotipoRh,
                            ResponsableId = (!string.IsNullOrEmpty(evaluacion.ExamenComplementario.Hematocrito) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.VDRLRPR) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiVIH) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.HBsAg) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiCoreVHB) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiVHC) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiHTLV) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiChagas) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.OtrosMalariaBartonella) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.GrupoSanguineo) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.FactorRh) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.VarianteDu) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.FenotipoRh) ? usuario.UsuarioId : default(int?)),
                            FlagActivo = true,
                            FlagEliminado = false,
                            CreadoPor = usuarioActual,
                            FechaCreacion = DateTime.Now

                        };
                        exaco.Insert(n);
                        examenComplementarioId = n.ExamenComplementarioId;
                    }
                    else
                    {
                        examenComplementarioId = evaluacion.ExamenComplementario.ExamenComplementarioId;
                        var examenComplementarioBD = exaco.GetById(examenComplementarioId);
                        examenComplementarioBD.ResponsableId = (examenComplementarioBD.Hematocrito != evaluacion.ExamenComplementario.Hematocrito ||
                                             examenComplementarioBD.VDRLRPR != evaluacion.ExamenComplementario.VDRLRPR ||
                                             examenComplementarioBD.AntiVIH != evaluacion.ExamenComplementario.AntiVIH ||
                                             examenComplementarioBD.HBsAg != evaluacion.ExamenComplementario.HBsAg ||
                                             examenComplementarioBD.AntiCoreVHB != evaluacion.ExamenComplementario.AntiCoreVHB ||
                                             examenComplementarioBD.AntiVHC != evaluacion.ExamenComplementario.AntiVHC ||
                                             examenComplementarioBD.AntiHTLV != evaluacion.ExamenComplementario.AntiHTLV ||
                                             examenComplementarioBD.AntiChagas != evaluacion.ExamenComplementario.AntiChagas ||
                                             examenComplementarioBD.OtrosMalariaBartonella != evaluacion.ExamenComplementario.OtrosMalariaBartonella ||
                                             examenComplementarioBD.GrupoSanguineo != evaluacion.ExamenComplementario.GrupoSanguineo ||
                                             examenComplementarioBD.FactorRh != evaluacion.ExamenComplementario.FactorRh ||
                                             examenComplementarioBD.VarianteDu != evaluacion.ExamenComplementario.VarianteDu ||
                                             examenComplementarioBD.FenotipoRh != evaluacion.ExamenComplementario.FenotipoRh) ? usuario.UsuarioId : examenComplementarioBD.ResponsableId;

                        examenComplementarioBD.Hematocrito = evaluacion.ExamenComplementario.Hematocrito;
                        examenComplementarioBD.VDRLRPR = evaluacion.ExamenComplementario.VDRLRPR;
                        examenComplementarioBD.AntiVIH = evaluacion.ExamenComplementario.AntiVIH;
                        examenComplementarioBD.HBsAg = evaluacion.ExamenComplementario.HBsAg;
                        examenComplementarioBD.AntiCoreVHB = evaluacion.ExamenComplementario.AntiCoreVHB;
                        examenComplementarioBD.AntiVHC = evaluacion.ExamenComplementario.AntiVHC;
                        examenComplementarioBD.AntiHTLV = evaluacion.ExamenComplementario.AntiHTLV;
                        examenComplementarioBD.AntiChagas = evaluacion.ExamenComplementario.AntiChagas;
                        examenComplementarioBD.OtrosMalariaBartonella = evaluacion.ExamenComplementario.OtrosMalariaBartonella;
                        examenComplementarioBD.GrupoSanguineo = evaluacion.ExamenComplementario.GrupoSanguineo;
                        examenComplementarioBD.FactorRh = evaluacion.ExamenComplementario.FactorRh;
                        examenComplementarioBD.VarianteDu = evaluacion.ExamenComplementario.VarianteDu;
                        examenComplementarioBD.FenotipoRh = evaluacion.ExamenComplementario.FenotipoRh;
                        examenComplementarioBD.ModificadoPor = usuarioActual;
                        examenComplementarioBD.FechaModificacion = DateTime.Now;

                        exaco.Update(examenComplementarioBD);
                    }
                    #endregion

                    #region Evaluacion
                    if (evaluacion.ReceptorId != null)
                    {
                        var receptor = recep.GetById(evaluacion.ReceptorId);
                        if (receptor != null)
                            evaluacion.ReceptorConsultorioId = receptor.ReceptorConsultorioId;
                    }

                    if (evaluacion.EvaluacionId == 0)
                    {
                        var evaluacionBD = eva.Table.FirstOrDefault(o => o.PostulanteId == evaluacion.Postulante.PostulanteId);
                        if (evaluacionBD == null)
                            evaluacion.PrimeraDonacion = true;
                        else
                            evaluacion.PrimeraDonacion = false;

                        var count = eva.Table.Count(o => o.FechaCreacion.Year == DateTime.Now.Year && o.FechaCreacion.Month == DateTime.Now.Month &&
                                                         o.FechaCreacion.Day == DateTime.Now.Day);

                        var codigoEvaluacion = "";
                        evaluacion.TipoDonacionId = evaluacion.Postulante.TipoDonacionId;
                        evaluacion.TipoDonanteId = evaluacion.Postulante.TipoDonanteId;
                        evaluacion.FechaHastaCuandoNoPuedeDonar = evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar;
                        evaluacion.Observacion = evaluacion.Postulante.Observacion;
                        evaluacion.PuedeDonar = evaluacion.Postulante.PuedeDonar;
                        evaluacion.Postulante = null;
                        evaluacion.ExamenClinico = null;
                        evaluacion.ExamenComplementario = null;

                        evaluacion.CreadoPor = usuarioActual;
                        evaluacion.FlagActivo = true;
                        evaluacion.FechaCreacion = DateTime.Now;
                        evaluacion.PostulanteId = postulanteId;
                        evaluacion.ExamenClinicoId = examenClinicoId;
                        evaluacion.ExamenComplementarioId = examenComplementarioId;
                        evaluacion.CalificadorId = evaluacion.EstadoEvaluacionId == null ? default(int?) : usuario.UsuarioId;
                        evaluacion.FechaCalificacion = evaluacion.EstadoEvaluacionId == null ? default(DateTime?) : DateTime.Now;
                        evaluacion.NroPostulante = count + 1;


                        eva.Insert(evaluacion);
                        evaluacionId = evaluacion.EvaluacionId;
                        //codigoEvaluacion = string.Format("E{0}{1}", DateTime.Now.ToString("yyMMdd"), evaluacionId.ToString());

                        if (string.IsNullOrEmpty(codigoPostulante))
                        {
                            codigoEvaluacion = string.Format("{0}{1}", DateTime.Now.ToString("yyMMdd"), evaluacion.NroPostulante.ToString().PadLeft(3, '0'));
                            codigoPostulante = codigoEvaluacion;
                        }
                        else
                            codigoEvaluacion = string.Format("{0}{1}", DateTime.Now.ToString("yyMM"), codigoPostulante.ToString().PadLeft(3, '0'));

                        var obj = eva.GetById(evaluacionId);
                        obj.CodigoEvaluacion = codigoEvaluacion;
                        obj.NroLoteBolsa = codigoEvaluacion;
                        obj.CodigoPostulante = codigoPostulante;
                        eva.Update(obj);
                    }
                    else
                    {
                        evaluacionId = evaluacion.EvaluacionId;
                        var evaluacionBD1 = eva.GetById(evaluacionId);
                        
                        evaluacionBD1.TipoDonacionId = evaluacion.Postulante.TipoDonacionId;
                        evaluacionBD1.TipoDonanteId = evaluacion.Postulante.TipoDonanteId;
                        evaluacionBD1.CalificadorId = evaluacionBD1.EstadoEvaluacionId != evaluacion.EstadoEvaluacionId ? usuario.UsuarioId : evaluacionBD1.CalificadorId;
                        evaluacionBD1.FechaCalificacion = evaluacionBD1.EstadoEvaluacionId != evaluacion.EstadoEvaluacionId ? DateTime.Now : evaluacionBD1.FechaCalificacion;
                        evaluacionBD1.EstadoEvaluacionId = evaluacion.EstadoEvaluacionId;
                        evaluacionBD1.ReceptorId = evaluacion.ReceptorId;
                        evaluacionBD1.ReceptorConsultorioId = evaluacion.ReceptorConsultorioId;
                        evaluacionBD1.FechaHastaCuandoNoPuedeDonar = evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar;
                        evaluacionBD1.Observacion = evaluacion.Postulante.Observacion;
                        evaluacionBD1.PuedeDonar = evaluacion.Postulante.PuedeDonar;
                        evaluacionBD1.AceptaDonar = evaluacion.AceptaDonar;
                        evaluacionBD1.TipoExclusionId = evaluacion.TipoExclusionId;
                        evaluacionBD1.TipoParentescoId = evaluacion.TipoParentescoId;

                        if(CAMBIOPOSTULANTE)
                        {
                            var codigoEvaluacion = "";
                            codigoEvaluacion = string.Format("{0}{1}", DateTime.Now.ToString("yyyy"), evaluacion.Postulante.CodigoPostulanteManual.ToString().PadLeft(7, '0'));

                            evaluacionBD1.CodigoEvaluacion = codigoEvaluacion;
                            if (evaluacionBD1.BSAnalisisId == null)
                                evaluacionBD1.NroLoteBolsa = codigoEvaluacion;
                            evaluacionBD1.CodigoPostulante = evaluacion.Postulante.CodigoPostulanteManual;
                        }

                        evaluacionBD1.FechaModificacion = DateTime.Now;
                        evaluacionBD1.ModificadoPor = usuarioActual;
                        eva.Update(evaluacionBD1);
                    }
                    #endregion                    

                    #region Receptor

                    if (evaluacion.ReceptorId != null)
                    {
                        object[] parameters = { evaluacion.ReceptorId, evaluacion.GrupoRecepId, evaluacion.FactorRecepId };

                        ctx.Database.ExecuteSqlCommand("[sp_EvalucacionUpdReceptor] {0}, {1}, {2}", parameters);
                    }
                    #endregion

                    #region Protocolo
                    var listaProtocolo = (from a in pro.Table
                                          where a.EvaluacionId == evaluacionId
                                          && a.FlagActivo == true
                                          select a
                                          ).ToList();

                    foreach (var p in listaProtocolo)
                    {
                        var proto = pro.GetById(p.ProtocoloId);
                        proto.FechaModificacion = DateTime.Now;
                        proto.ModificadoPor = usuarioActual;
                        proto.FlagActivo = false;
                        proto.FlagEliminado = true;
                        pro.Update(proto);
                    }

                    foreach (var eval in protocolo)
                    {

                        var nuevoProtocolo = new Protocolo()
                        {
                            PreguntaId = eval.PreguntaId,
                            EvaluacionId = evaluacionId,
                            ValorRespuesta = eval.ValorRespuesta,
                            ValorRespuesta1 = eval.ValorRespuesta1,
                            ValorRespuesta2 = eval.ValorRespuesta2,
                            FlagActivo = true,
                            FlagEliminado = false,
                            CreadoPor = usuarioActual,
                            FechaCreacion = DateTime.Now
                        };
                        pro.Insert(nuevoProtocolo);

                    }
                    #endregion
                    
                    //if (ENTREVISTADOR_ID == null)
                    //{
                    var diferentesPotocolos = (from a in listaProtocolo
                                                   join b in protocolo on a.PreguntaId equals b.PreguntaId
                                                   select new
                                                   {
                                                       ValorRespuesta1 = a.ValorRespuesta,
                                                       ValorRespuesta2 = b.ValorRespuesta,
                                                       Diferentes = a.ValorRespuesta != b.ValorRespuesta
                                                   }).ToList();
                        var cantidadDiferentes = diferentesPotocolos.Count(p => p.Diferentes);
                        if (cantidadDiferentes > 0 || diferentesPotocolos.Count()==0)
                        {                           
                            ENTREVISTADOR_ID = usuario.UsuarioId;
                            CAMBIOENTREVISTA = true;
                        }
                            
                    //}
                    var evaluacionfinal = eva.GetById(evaluacion.EvaluacionId);
                    evaluacionfinal.EntrevistaDorId = ENTREVISTADOR_ID;
                    evaluacionfinal.FechaEntrevista = (CAMBIOENTREVISTA) ? DateTime.Now : evaluacionfinal.FechaEntrevista;
                    eva.Update(evaluacionfinal);

                    return new Evaluacion()
                    {
                        EvaluacionId = evaluacion.EvaluacionId,
                        PostulanteId = evaluacion.Postulante.PostulanteId,
                        ExamenClinicoId = examenClinicoId,
                        ExamenComplementarioId = examenComplementarioId,
                        
                    };
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarPostulante."
                          , new object[] { null });
                }
            }
        }
        public override Evaluacion RegistrarPostulanteNo(Evaluacion evaluacion, List<Protocolo> protocolo, string usuarioActual)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> rep = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> recep = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Evaluacion> eva = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Protocolo> pro = new EfRepositorio<Protocolo>(ctx);
                    IRepositorio<ExamenClinico> exac = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> exaco = new EfRepositorio<ExamenComplementario>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);


                    var usuario = (from a in repUsuario.Table
                                   where a.Username == usuarioActual
                                   select a).FirstOrDefault();


                    //var puedeDonar = (evaluacion.EstadoEvaluacionId != (int)EstadoEvaluacion.NoAptoPermanente);
                    var ENTREVISTADOR_ID = default(int?);
                    var CAMBIOENTREVISTA = false;
                    var CAMBIOPOSTULANTE = false; 
                    var postulanteId = default(int?);
                    var evaluacionId = default(int?);
                    var examenClinicoId = default(int?);
                    var examenComplementarioId = default(int?);
                    var codigoPostulante = "";
                    #region Postulante
                    if (evaluacion.Postulante.PostulanteId == 0)
                    {
                        evaluacion.Postulante.CreadoPor = usuarioActual;
                        evaluacion.Postulante.FechaCreacion = DateTime.Now;
                        evaluacion.Postulante.FlagActivo = true;
                        if (evaluacion.Postulante.PuedeDonar == false && evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar != null)
                            evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar = evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar.Value.AddHours(23).AddMinutes(59);

                        rep.Insert(evaluacion.Postulante);
                        postulanteId = evaluacion.Postulante.PostulanteId;

                        codigoPostulante = string.Format("{0}{1}", DateTime.Now.ToString("yymm"), postulanteId.ToString());
                        var obj = rep.GetById(postulanteId);
                        obj.CodigoPostulante = codigoPostulante;
                        rep.Update(obj);

                        if (!string.IsNullOrEmpty(evaluacion.Postulante.CodigoPostulanteManual))
                            codigoPostulante = evaluacion.Postulante.CodigoPostulanteManual;
                    }
                    else
                    {
                        postulanteId = evaluacion.Postulante.PostulanteId;
                        var postulanteBD = rep.GetById(postulanteId);
                        var evaluacionBD = eva.GetById(evaluacion.EvaluacionId);

                        CAMBIOENTREVISTA = (postulanteBD.GrupoId != evaluacion.Postulante.GrupoId ||
                        postulanteBD.FactorId != evaluacion.Postulante.FactorId ||
                        postulanteBD.TipoDonacionId != evaluacion.Postulante.TipoDonacionId ||
                        postulanteBD.Nombres != evaluacion.Postulante.Nombres ||
                        postulanteBD.ApellidoPaterno != evaluacion.Postulante.ApellidoPaterno ||
                        postulanteBD.ApellidoMaterno != evaluacion.Postulante.ApellidoMaterno ||
                        postulanteBD.FechaNacimiento != evaluacion.Postulante.FechaNacimiento ||
                        postulanteBD.Sexo != evaluacion.Postulante.Sexo ||
                        postulanteBD.LugarNacimiento != evaluacion.Postulante.LugarNacimiento ||
                        postulanteBD.LugarProcedencia != evaluacion.Postulante.LugarProcedencia ||
                        postulanteBD.CentroTrabajo != evaluacion.Postulante.CentroTrabajo ||
                        postulanteBD.EstadoCivilId != evaluacion.Postulante.EstadoCivilId ||
                        postulanteBD.Domicilio != evaluacion.Postulante.Domicilio ||
                        postulanteBD.Telefono != evaluacion.Postulante.Telefono ||
                        postulanteBD.Celular != evaluacion.Postulante.Celular ||
                        postulanteBD.Ocupacion != evaluacion.Postulante.Ocupacion ||
                        postulanteBD.NumeroDocumento != evaluacion.Postulante.NumeroDocumento ||
                        postulanteBD.TipoDocumentoId != evaluacion.Postulante.TipoDocumentoId ||
                        postulanteBD.Correo != evaluacion.Postulante.Correo ||
                        postulanteBD.LugarNacimientoStr != evaluacion.Postulante.LugarNacimientoStr ||
                        postulanteBD.LugarProcedenciaStr != evaluacion.Postulante.LugarProcedenciaStr ||
                        postulanteBD.PuedeDonar != evaluacion.Postulante.PuedeDonar ||
                        postulanteBD.FechaHastaCuandoNoPuedeDonar != evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar ||
                        postulanteBD.Observacion != evaluacion.Postulante.Observacion);

                        ENTREVISTADOR_ID = (CAMBIOENTREVISTA) ? usuario.UsuarioId: evaluacion.EntrevistaDorId;

                        postulanteBD.GrupoId = evaluacion.Postulante.GrupoId;
                        postulanteBD.FactorId = evaluacion.Postulante.FactorId;
                        postulanteBD.TipoDonacionId = evaluacion.Postulante.TipoDonacionId;
                        postulanteBD.Nombres = evaluacion.Postulante.Nombres;
                        postulanteBD.ApellidoPaterno = evaluacion.Postulante.ApellidoPaterno;
                        postulanteBD.ApellidoMaterno = evaluacion.Postulante.ApellidoMaterno;
                        postulanteBD.FechaNacimiento = evaluacion.Postulante.FechaNacimiento;
                        postulanteBD.Sexo = evaluacion.Postulante.Sexo;
                        postulanteBD.LugarNacimiento = evaluacion.Postulante.LugarNacimiento;
                        postulanteBD.LugarProcedencia = evaluacion.Postulante.LugarProcedencia;
                        postulanteBD.CentroTrabajo = evaluacion.Postulante.CentroTrabajo;
                        postulanteBD.EstadoCivilId = evaluacion.Postulante.EstadoCivilId;
                        postulanteBD.Domicilio = evaluacion.Postulante.Domicilio;
                        postulanteBD.Telefono = evaluacion.Postulante.Telefono;
                        postulanteBD.Celular = evaluacion.Postulante.Celular;
                        postulanteBD.ModificadoPor = usuarioActual;
                        postulanteBD.FechaModificacion = DateTime.Now;
                        postulanteBD.Ocupacion = evaluacion.Postulante.Ocupacion;
                        postulanteBD.NumeroDocumento = evaluacion.Postulante.NumeroDocumento;
                        postulanteBD.TipoDocumentoId = evaluacion.Postulante.TipoDocumentoId;
                        postulanteBD.Correo = evaluacion.Postulante.Correo;
                        postulanteBD.LugarNacimientoStr = evaluacion.Postulante.LugarNacimientoStr;
                        postulanteBD.LugarProcedenciaStr = evaluacion.Postulante.LugarProcedenciaStr;
                        postulanteBD.PuedeDonar = evaluacion.Postulante.PuedeDonar;

                        postulanteBD.LugarDomicilio = evaluacion.Postulante.LugarDomicilio;
                        postulanteBD.LugarDomicilioStr = evaluacion.Postulante.LugarDomicilioStr;
                        postulanteBD.Viaje = evaluacion.Postulante.Viaje;
                        postulanteBD.Permanencia = evaluacion.Postulante.Permanencia;
                        postulanteBD.FechaViaje = evaluacion.Postulante.FechaViaje;
                        postulanteBD.LugarDireccion = evaluacion.Postulante.LugarDireccion;
                        postulanteBD.LugarDireccionStr = evaluacion.Postulante.ObservacionViaje;
                        postulanteBD.ObservacionViaje = evaluacion.Postulante.ObservacionViaje;

                        if (evaluacionBD != null)
                        {
                            if (evaluacionBD.CodigoPostulante != evaluacion.Postulante.CodigoPostulanteManual)
                            {
                                codigoPostulante = evaluacion.Postulante.CodigoPostulanteManual;
                                CAMBIOPOSTULANTE = true;
                            }
                        }
                        else
                           if (!string.IsNullOrEmpty(evaluacion.Postulante.CodigoPostulanteManual))
                            codigoPostulante = evaluacion.Postulante.CodigoPostulanteManual;

                        if (postulanteBD.PuedeDonar == true)
                        {
                            postulanteBD.FechaHastaCuandoNoPuedeDonar = null;
                            postulanteBD.Observacion = null;
                        }
                        else
                        {
                            postulanteBD.FechaHastaCuandoNoPuedeDonar = evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar;
                            postulanteBD.Observacion = evaluacion.Postulante.Observacion;
                        }
                        rep.Update(evaluacion.Postulante);
                    }

                    #endregion

                    #region Ecamen Clinico
                    if (evaluacion.ExamenClinico.ExamenClinicoId == 0)
                    {
                        var n = new ExamenClinico()
                        {
                            Peso = evaluacion.ExamenClinico.Peso,
                            Talla = evaluacion.ExamenClinico.Talla,
                            PAmmhg = evaluacion.ExamenClinico.PAmmhg,
                            Pulso = evaluacion.ExamenClinico.Pulso,
                            EstadoAccesoVenoso = evaluacion.ExamenClinico.EstadoAccesoVenoso,
                            Observaciones = evaluacion.ExamenClinico.Observaciones,
                            FechaCreacion = DateTime.Now,
                            CreadoPor = usuarioActual,
                            FlagActivo = true,
                            ExaminadorId = (!string.IsNullOrEmpty(evaluacion.ExamenClinico.Peso) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.Talla) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.PAmmhg) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.Pulso) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.EstadoAccesoVenoso) ||
                                            !string.IsNullOrEmpty(evaluacion.ExamenClinico.Observaciones) ? usuario.UsuarioId : default(int?))
                        };
                        exac.Insert(n);
                        examenClinicoId = n.ExamenClinicoId;
                    }
                    else
                    {
                        examenClinicoId = evaluacion.ExamenClinico.ExamenClinicoId;
                        var examenClinicoBD = exac.GetById(examenClinicoId);
                        examenClinicoBD.ExaminadorId = (examenClinicoBD.Peso != evaluacion.ExamenClinico.Peso ||
                                           examenClinicoBD.Talla != evaluacion.ExamenClinico.Talla ||
                                           examenClinicoBD.PAmmhg != evaluacion.ExamenClinico.PAmmhg ||
                                           examenClinicoBD.Pulso != evaluacion.ExamenClinico.Pulso ||
                                           examenClinicoBD.EstadoAccesoVenoso != evaluacion.ExamenClinico.EstadoAccesoVenoso ||
                                           examenClinicoBD.Observaciones != evaluacion.ExamenClinico.Observaciones) ? usuario.UsuarioId : examenClinicoBD.ExaminadorId;
                        examenClinicoBD.Peso = evaluacion.ExamenClinico.Peso;
                        examenClinicoBD.Talla = evaluacion.ExamenClinico.Talla;
                        examenClinicoBD.PAmmhg = evaluacion.ExamenClinico.PAmmhg;
                        examenClinicoBD.Pulso = evaluacion.ExamenClinico.Pulso;
                        examenClinicoBD.EstadoAccesoVenoso = evaluacion.ExamenClinico.EstadoAccesoVenoso;
                        examenClinicoBD.Observaciones = evaluacion.ExamenClinico.Observaciones;
                        examenClinicoBD.FechaModificacion = DateTime.Now;
                        examenClinicoBD.ModificadoPor = usuarioActual;
                        exac.Update(examenClinicoBD);
                    }
                    #endregion

                    #region Examen Complementario
                    if (evaluacion.ExamenComplementario.ExamenComplementarioId == 0)
                    {
                        var n = new ExamenComplementario()
                        {
                            Hematocrito = evaluacion.ExamenComplementario.Hematocrito,
                            VDRLRPR = evaluacion.ExamenComplementario.VDRLRPR,
                            AntiVIH = evaluacion.ExamenComplementario.AntiVIH,
                            HBsAg = evaluacion.ExamenComplementario.HBsAg,
                            AntiCoreVHB = evaluacion.ExamenComplementario.AntiCoreVHB,
                            AntiVHC = evaluacion.ExamenComplementario.AntiVHC,
                            AntiHTLV = evaluacion.ExamenComplementario.AntiHTLV,
                            AntiChagas = evaluacion.ExamenComplementario.AntiChagas,
                            OtrosMalariaBartonella = evaluacion.ExamenComplementario.OtrosMalariaBartonella,
                            GrupoSanguineo = evaluacion.ExamenComplementario.GrupoSanguineo,
                            FactorRh = evaluacion.ExamenComplementario.FactorRh,
                            VarianteDu = evaluacion.ExamenComplementario.VarianteDu,
                            FenotipoRh = evaluacion.ExamenComplementario.FenotipoRh,
                            ResponsableId = (!string.IsNullOrEmpty(evaluacion.ExamenComplementario.Hematocrito) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.VDRLRPR) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiVIH) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.HBsAg) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiCoreVHB) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiVHC) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiHTLV) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.AntiChagas) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.OtrosMalariaBartonella) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.GrupoSanguineo) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.FactorRh) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.VarianteDu) ||
                                             !string.IsNullOrEmpty(evaluacion.ExamenComplementario.FenotipoRh) ? usuario.UsuarioId : default(int?)),
                            FlagActivo = true,
                            FlagEliminado = false,
                            CreadoPor = usuarioActual,
                            FechaCreacion = DateTime.Now

                        };
                        exaco.Insert(n);
                        examenComplementarioId = n.ExamenComplementarioId;
                    }
                    else
                    {
                        examenComplementarioId = evaluacion.ExamenComplementario.ExamenComplementarioId;
                        var examenComplementarioBD = exaco.GetById(examenComplementarioId);
                        examenComplementarioBD.ResponsableId = (examenComplementarioBD.Hematocrito != evaluacion.ExamenComplementario.Hematocrito ||
                                            examenComplementarioBD.VDRLRPR != evaluacion.ExamenComplementario.VDRLRPR ||
                                            examenComplementarioBD.AntiVIH != evaluacion.ExamenComplementario.AntiVIH ||
                                            examenComplementarioBD.HBsAg != evaluacion.ExamenComplementario.HBsAg ||
                                            examenComplementarioBD.AntiCoreVHB != evaluacion.ExamenComplementario.AntiCoreVHB ||
                                            examenComplementarioBD.AntiVHC != evaluacion.ExamenComplementario.AntiVHC ||
                                            examenComplementarioBD.AntiHTLV != evaluacion.ExamenComplementario.AntiHTLV ||
                                            examenComplementarioBD.AntiChagas != evaluacion.ExamenComplementario.AntiChagas ||
                                            examenComplementarioBD.OtrosMalariaBartonella != evaluacion.ExamenComplementario.OtrosMalariaBartonella ||
                                            examenComplementarioBD.GrupoSanguineo != evaluacion.ExamenComplementario.GrupoSanguineo ||
                                            examenComplementarioBD.FactorRh != evaluacion.ExamenComplementario.FactorRh ||
                                            examenComplementarioBD.VarianteDu != evaluacion.ExamenComplementario.VarianteDu ||
                                            examenComplementarioBD.FenotipoRh != evaluacion.ExamenComplementario.FenotipoRh) ? usuario.UsuarioId : examenComplementarioBD.ResponsableId;

                        examenComplementarioBD.Hematocrito = evaluacion.ExamenComplementario.Hematocrito;
                        examenComplementarioBD.VDRLRPR = evaluacion.ExamenComplementario.VDRLRPR;
                        examenComplementarioBD.AntiVIH = evaluacion.ExamenComplementario.AntiVIH;
                        examenComplementarioBD.HBsAg = evaluacion.ExamenComplementario.HBsAg;
                        examenComplementarioBD.AntiCoreVHB = evaluacion.ExamenComplementario.AntiCoreVHB;
                        examenComplementarioBD.AntiVHC = evaluacion.ExamenComplementario.AntiVHC;
                        examenComplementarioBD.AntiHTLV = evaluacion.ExamenComplementario.AntiHTLV;
                        examenComplementarioBD.AntiChagas = evaluacion.ExamenComplementario.AntiChagas;
                        examenComplementarioBD.OtrosMalariaBartonella = evaluacion.ExamenComplementario.OtrosMalariaBartonella;
                        examenComplementarioBD.GrupoSanguineo = evaluacion.ExamenComplementario.GrupoSanguineo;
                        examenComplementarioBD.FactorRh = evaluacion.ExamenComplementario.FactorRh;
                        examenComplementarioBD.VarianteDu = evaluacion.ExamenComplementario.VarianteDu;
                        examenComplementarioBD.FenotipoRh = evaluacion.ExamenComplementario.FenotipoRh;
                        examenComplementarioBD.ModificadoPor = usuarioActual;
                        examenComplementarioBD.FechaModificacion = DateTime.Now;
                        exaco.Update(examenComplementarioBD);
                    }
                    #endregion

                    #region Evaluacion
                    if (evaluacion.ReceptorId != null)
                    {
                        var receptor = recep.GetById(evaluacion.ReceptorId);
                        if (receptor != null)
                            evaluacion.ReceptorConsultorioId = receptor.ReceptorConsultorioId;
                    }
                    if (evaluacion.EvaluacionId == 0)
                    {   
                        var evaluacionBD = eva.Table.FirstOrDefault(o => o.PostulanteId == evaluacion.PostulanteId);
                        if (evaluacionBD == null)
                            evaluacion.PrimeraDonacion = true;
                        else
                            evaluacion.PrimeraDonacion = false;

                        var count = eva.Table.Count(o => o.FechaCreacion.Year == DateTime.Now.Year && o.FechaCreacion.Month == DateTime.Now.Month &&
                                                         o.FechaCreacion.Day == DateTime.Now.Day);

                        var codigoEvaluacion = "";
                        evaluacion.TipoDonacionId = evaluacion.Postulante.TipoDonacionId;
                        evaluacion.TipoDonanteId = evaluacion.Postulante.TipoDonanteId;
                        evaluacion.FechaHastaCuandoNoPuedeDonar = evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar;
                        evaluacion.Observacion = evaluacion.Postulante.Observacion;
                        evaluacion.PuedeDonar = evaluacion.Postulante.PuedeDonar;
                        evaluacion.Postulante = null;
                        evaluacion.ExamenClinico = null;
                        evaluacion.ExamenComplementario = null;
                        evaluacion.CreadoPor = usuarioActual;
                        evaluacion.FlagActivo = true;
                        evaluacion.FechaCreacion = DateTime.Now;
                        evaluacion.PostulanteId = postulanteId;
                        evaluacion.ExamenClinicoId = examenClinicoId;                        
                        evaluacion.ExamenComplementarioId = examenComplementarioId;
                        evaluacion.CalificadorId = evaluacion.EstadoEvaluacionId == null ? default(int?) : usuario.UsuarioId;
                        evaluacion.FechaCalificacion = evaluacion.EstadoEvaluacionId == null ? default(DateTime?) : DateTime.Now;
                        evaluacion.NroPostulante = count + 1;

                        eva.Insert(evaluacion);
                        evaluacionId = evaluacion.EvaluacionId;
                        evaluacion.MostrarExtraccion = false;
                        evaluacion.MostrarTamizaje = false;


                        //evaluacion.EstadoEvaluacionId = (int)EstadoEvaluacion.NoDona;
                        //codigoEvaluacion = string.Format("E{0}{1}", DateTime.Now.ToString("yyMMdd"), evaluacionId.ToString());
                        if (string.IsNullOrEmpty(codigoPostulante))
                        {
                            codigoEvaluacion = string.Format("{0}{1}", DateTime.Now.ToString("yyMMdd"), evaluacion.NroPostulante.ToString().PadLeft(3, '0'));
                            codigoPostulante = codigoEvaluacion;
                        }
                        else
                            codigoEvaluacion = string.Format("{0}{1}", DateTime.Now.ToString("yyMM"), codigoPostulante.ToString().PadLeft(3, '0'));

                        var obj = eva.GetById(evaluacionId);
                        obj.CodigoEvaluacion = codigoEvaluacion;
                        obj.NroLoteBolsa = codigoEvaluacion;
                        obj.CodigoPostulante = codigoPostulante;
                        eva.Update(obj);

                    }
                    else
                    {
                        evaluacionId = evaluacion.EvaluacionId;
                        var evaluacionBD1 = eva.GetById(evaluacionId);

                        evaluacionBD1.EstadoEvaluacionId = evaluacion.EstadoEvaluacionId;
                        evaluacionBD1.TipoDonacionId = evaluacion.Postulante.TipoDonacionId;
                        evaluacionBD1.TipoDonanteId = evaluacion.Postulante.TipoDonanteId;
                        evaluacionBD1.CalificadorId = evaluacion.EstadoEvaluacionId != evaluacion.EstadoEvaluacionId ? usuario.UsuarioId : evaluacionBD1.CalificadorId;
                        evaluacionBD1.FechaCalificacion = evaluacionBD1.EstadoEvaluacionId != evaluacion.EstadoEvaluacionId ? DateTime.Now : evaluacionBD1.FechaCalificacion;
                        evaluacionBD1.ReceptorId = evaluacion.ReceptorId;
                        evaluacionBD1.ReceptorConsultorioId = evaluacion.ReceptorConsultorioId;
                        evaluacionBD1.FechaHastaCuandoNoPuedeDonar = evaluacion.Postulante.FechaHastaCuandoNoPuedeDonar;
                        evaluacionBD1.Observacion = evaluacion.Postulante.Observacion;
                        evaluacionBD1.PuedeDonar = evaluacion.Postulante.PuedeDonar;
                        evaluacionBD1.AceptaDonar = evaluacion.AceptaDonar;
                        evaluacionBD1.FechaModificacion = DateTime.Now;
                        evaluacionBD1.TipoParentescoId = evaluacion.TipoParentescoId;
                        evaluacionBD1.ModificadoPor = usuarioActual;

                        if (CAMBIOPOSTULANTE)
                        {
                            var codigoEvaluacion = "";
                            codigoEvaluacion = string.Format("{0}{1}", DateTime.Now.ToString("yyyy"), evaluacion.Postulante.CodigoPostulanteManual.ToString().PadLeft(7, '0'));

                            evaluacionBD1.CodigoEvaluacion = codigoEvaluacion;
                            evaluacionBD1.NroLoteBolsa = codigoEvaluacion;
                            evaluacionBD1.CodigoPostulante = evaluacion.Postulante.CodigoPostulanteManual;
                        }

                        eva.Update(evaluacionBD1);
                    }
                    #endregion

                    #region Receptor

                    if (evaluacion.ReceptorId != null)
                    {
                        object[] parameters = { evaluacion.ReceptorId, evaluacion.GrupoRecepId, evaluacion.FactorRecepId };

                        ctx.Database.ExecuteSqlCommand("[sp_EvalucacionUpdReceptor] {0}, {1}, {2}", parameters);
                    }
                    #endregion

                    #region Protocolo
                    var listaProtocolo = (from a in pro.Table
                                          where a.EvaluacionId == evaluacionId
                                          select a
                                          ).ToList();

                    foreach (var p in listaProtocolo)
                    {
                        var proto = pro.GetById(p.ProtocoloId);
                        proto.FechaModificacion = DateTime.Now;
                        proto.ModificadoPor = usuarioActual;
                        proto.FlagActivo = false;
                        proto.FlagEliminado = true;
                        pro.Update(proto);
                    }

                    foreach (var eval in protocolo)
                    {

                        var nuevoProtocolo = new Protocolo()
                        {
                            PreguntaId = eval.PreguntaId,
                            EvaluacionId = evaluacionId,
                            ValorRespuesta = eval.ValorRespuesta,
                            FlagActivo = true,
                            FlagEliminado = false,
                            CreadoPor = usuarioActual,
                            FechaCreacion = DateTime.Now
                        };
                        pro.Insert(nuevoProtocolo);

                    }
                    #endregion

                    if (ENTREVISTADOR_ID == null)
                    {
                        var diferentesPotocolos = (from a in listaProtocolo
                                                   join b in protocolo on a.PreguntaId equals b.PreguntaId
                                                   select new
                                                   {
                                                       ValorRespuesta1 = a.ValorRespuesta,
                                                       ValorRespuesta2 = b.ValorRespuesta,
                                                       Diferentes = a.ValorRespuesta != b.ValorRespuesta
                                                   }).ToList();
                        var cantidadDiferentes = diferentesPotocolos.Count(p => p.Diferentes);
                        if (cantidadDiferentes > 0)
                        {
                            ENTREVISTADOR_ID = usuario.UsuarioId;
                            CAMBIOENTREVISTA = true;
                        }

                    }
                    var evaluacionfinal = eva.GetById(evaluacion.EvaluacionId);
                    evaluacionfinal.EntrevistaDorId = ENTREVISTADOR_ID;
                    evaluacionfinal.FechaEntrevista = (CAMBIOENTREVISTA) ? DateTime.Now : evaluacionfinal.FechaEntrevista;
                    eva.Update(evaluacionfinal);
                    
                    return new Evaluacion()
                    {
                        EvaluacionId = evaluacion.EvaluacionId,
                        PostulanteId = evaluacion.Postulante.PostulanteId,
                        ExamenClinicoId = examenClinicoId,
                        ExamenComplementarioId = examenComplementarioId
                    };
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarPostulanteNo."
                          , new object[] { null });
                }
            }
        }
        public override Postulante ObtenerPostulante(int postulanteId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { postulanteId };

                    var data = ctx.Database.SqlQuery<FindPostulante>("[ObtenerDatosPostulantexID] {0}", parameters).ToList().FirstOrDefault();

                    return new Postulante()
                            {
                                PuedeDonar = data.PuedeDonar,
                                PostulanteId = data.PostulanteId,
                                GrupoId = data.GrupoId,
                                FactorId = data.FactorId,
                                TipoDonacionId = data.TipoDonacionId,
                                CodigoPostulante = data.CodigoPostulante,
                                Nombres = data.Nombres,
                                ApellidoPaterno = data.ApellidoPaterno,
                                ApellidoMaterno = data.ApellidoMaterno,
                                FechaNacimiento = data.FechaNacimiento,
                                Sexo = data.Sexo,
                                LugarNacimiento = data.LugarNacimiento,
                                LugarProcedencia = data.LugarProcedencia,
                                CentroTrabajo = data.CentroTrabajo,
                                EstadoCivilId = data.EstadoCivilId,
                                Domicilio = data.Domicilio,
                                Telefono = data.Telefono,
                                Celular = data.Celular,
                                FlagActivo = data.FlagActivo,
                                FlagEliminado = data.FlagEliminado,
                                CreadoPor = data.CreadoPor,
                                FechaCreacion = data.FechaCreacion,
                                ModificadoPor = data.ModificadoPor,
                                FechaModificacion = data.FechaModificacion,
                                Ocupacion = data.Ocupacion,
                                NumeroDocumento = data.NumeroDocumento,
                                TipoDocumentoId = data.TipoDocumentoId,
                                LugarNacimientoStr = data.LugarNacimientoStr,
                                LugarProcedenciaStr = data.LugarProcedenciaStr,
                                LugarDireccion = data.LugarDireccion,
                                LugarDireccionStr = data.LugarDireccionStr,
                                Viaje = data.Viaje,
                                FechaViaje = data.FechaViaje,
                                Permanencia = data.Permanencia,
                                ObservacionViaje = data.ObservacionViaje,
                                Correo = data.Correo
                    };

                    //IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    //IRepositorio<Ubigeo> repUbigeo = new EfRepositorio<Ubigeo>(ctx);


                    //var objPostulante = (from a in repPostulante.Table
                    //                     join b in repUbigeo.Table on a.LugarNacimiento equals b.Codigo into p1
                    //                     from q1 in p1.DefaultIfEmpty()
                    //                     join c in repUbigeo.Table on a.LugarProcedencia equals c.Codigo into p2
                    //                     from q2 in p2.DefaultIfEmpty()
                    //                     join d in repUbigeo.Table on a.LugarDireccion equals d.Codigo into p3
                    //                     from q3 in p2.DefaultIfEmpty()
                    //                     where a.PostulanteId == postulanteId
                    //                     select new
                    //                     {
                    //                         a.PuedeDonar,
                    //                         a.PostulanteId,
                    //                         a.GrupoId,
                    //                         a.FactorId,
                    //                         a.TipoDonacionId,
                    //                         a.CodigoPostulante,
                    //                         a.Nombres,
                    //                         a.ApellidoPaterno,
                    //                         a.ApellidoMaterno,
                    //                         a.FechaNacimiento,
                    //                         a.Sexo,
                    //                         a.LugarNacimiento,
                    //                         a.LugarProcedencia,
                    //                         a.CentroTrabajo,
                    //                         a.EstadoCivilId,
                    //                         a.Domicilio,
                    //                         a.Telefono,
                    //                         a.Celular,
                    //                         a.FlagActivo,
                    //                         a.FlagEliminado,
                    //                         a.CreadoPor,
                    //                         a.FechaCreacion,
                    //                         a.ModificadoPor,
                    //                         a.FechaModificacion,
                    //                         a.Ocupacion,
                    //                         a.NumeroDocumento,
                    //                         a.TipoDocumentoId,
                    //                         DepartamentoNacimiento = q1 == null ? "" : q1.Departamento,
                    //                         ProvinciaNacimiento = q1 == null ? "" : q1.Provincia,
                    //                         DistritoNacimiento = q1 == null ? "" : q1.Distrito,
                    //                         DepartamentoProcedencia = q2 == null ? "" : q2.Departamento,
                    //                         ProvinciaProcedencia = q2 == null ? "" : q2.Provincia,
                    //                         DistritoProcedencia = q2 == null ? "" : q2.Distrito,

                    //                         DepartamentoDireccion = q3 == null ? "" : q3.Departamento,
                    //                         ProvinciaDireccion = q3 == null ? "" : q3.Provincia,
                    //                         DistritoDireccion = q3 == null ? "" : q3.Distrito,

                    //                         a.Correo,
                    //                         a.LugarNacimientoStr,
                    //                         a.LugarProcedenciaStr,
                    //                         a.LugarDireccion,
                    //                         a.LugarDireccionStr,
                    //                         a.Viaje,
                    //                         a.FechaViaje,
                    //                         a.Permanencia,
                    //                         a.ObservacionViaje
                    //                     }
                    //                     ).ToList().Select(a => new Postulante()
                    //                     {
                    //                         PuedeDonar = a.PuedeDonar,
                    //                         PostulanteId = a.PostulanteId,
                    //                         GrupoId = a.GrupoId,
                    //                         FactorId = a.FactorId,
                    //                         TipoDonacionId = a.TipoDonacionId,
                    //                         CodigoPostulante = a.CodigoPostulante,
                    //                         Nombres = a.Nombres,
                    //                         ApellidoPaterno = a.ApellidoPaterno,
                    //                         ApellidoMaterno = a.ApellidoMaterno,
                    //                         FechaNacimiento = a.FechaNacimiento,
                    //                         Sexo = a.Sexo,
                    //                         LugarNacimiento = a.LugarNacimiento,
                    //                         LugarProcedencia = a.LugarProcedencia,
                    //                         CentroTrabajo = a.CentroTrabajo,
                    //                         EstadoCivilId = a.EstadoCivilId,
                    //                         Domicilio = a.Domicilio,
                    //                         Telefono = a.Telefono,
                    //                         Celular = a.Celular,
                    //                         FlagActivo = a.FlagActivo,
                    //                         FlagEliminado = a.FlagEliminado,
                    //                         CreadoPor = a.CreadoPor,
                    //                         FechaCreacion = a.FechaCreacion,
                    //                         ModificadoPor = a.ModificadoPor,
                    //                         FechaModificacion = a.FechaModificacion,
                    //                         Ocupacion = a.Ocupacion,
                    //                         NumeroDocumento = a.NumeroDocumento,
                    //                         TipoDocumentoId = a.TipoDocumentoId,
                    //                         LugarNacimientoStr = a.LugarNacimientoStr,
                    //                         LugarProcedenciaStr = a.LugarProcedenciaStr,
                    //                         LugarDireccion = a.LugarDireccion,
                    //                         LugarDireccionStr = a.LugarDireccionStr,
                    //                         Viaje = a.Viaje,
                    //                         FechaViaje = a.FechaViaje,
                    //                         Permanencia = a.Permanencia,
                    //                         ObservacionViaje = a.ObservacionViaje,
                    //                         Correo = a.Correo
                    //                     }).FirstOrDefault();

                    //return objPostulante;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerPostulante."
                          , new object[] { null });
                }
            }
        }
        public override List<Postulante> FiltrarPostulante(string query, int? tipoDocumento)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> rep = new EfRepositorio<Postulante>(ctx);
                    var lista = (from a in rep.Table
                                 where (a.NumeroDocumento + a.Nombres + " " + a.ApellidoPaterno + " " + a.ApellidoMaterno).Contains(query.Trim().ToUpper()) &&
                                 (tipoDocumento == null || a.TipoDocumentoId == tipoDocumento)
                                 orderby (a.Nombres + a.ApellidoPaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     a.GrupoId,
                                     a.FactorId,
                                     a.TipoDonacionId,
                                     a.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.Sexo,
                                     a.LugarNacimiento,
                                     a.LugarProcedencia,
                                     a.CentroTrabajo,
                                     a.EstadoCivilId,
                                     a.Domicilio,
                                     a.Telefono,
                                     a.Celular,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     a.CreadoPor,
                                     a.FechaCreacion,
                                     a.ModificadoPor,
                                     a.FechaModificacion,
                                     a.Ocupacion,
                                     a.NumeroDocumento,
                                     a.TipoDocumentoId,
                                     a.EntrevistadorId,
                                     a.PuedeDonar,
                                     a.FechaHastaCuandoNoPuedeDonar,
                                     a.Observacion

                                 }).ToList().Select(m => new Postulante()
                                 {
                                     PostulanteId = m.PostulanteId,
                                     GrupoId = m.GrupoId,
                                     FactorId = m.FactorId,
                                     TipoDonacionId = m.TipoDonacionId,
                                     CodigoPostulante = m.CodigoPostulante,
                                     Nombres = m.Nombres,
                                     ApellidoPaterno = m.ApellidoPaterno,
                                     ApellidoMaterno = m.ApellidoMaterno,
                                     FechaNacimiento = m.FechaNacimiento,
                                     Sexo = m.Sexo,
                                     LugarNacimiento = m.LugarNacimiento,
                                     LugarProcedencia = m.LugarProcedencia,
                                     CentroTrabajo = m.CentroTrabajo,
                                     EstadoCivilId = m.EstadoCivilId,
                                     Domicilio = m.Domicilio,
                                     Telefono = m.Telefono,
                                     Celular = m.Celular,
                                     FlagActivo = m.FlagActivo,
                                     FlagEliminado = m.FlagEliminado,
                                     CreadoPor = m.CreadoPor,
                                     FechaCreacion = m.FechaCreacion,
                                     ModificadoPor = m.ModificadoPor,
                                     FechaModificacion = m.FechaModificacion,
                                     Ocupacion = m.Ocupacion,
                                     NumeroDocumento = m.NumeroDocumento,
                                     TipoDocumentoId = m.TipoDocumentoId,
                                     EntrevistadorId = m.EntrevistadorId,
                                     PuedeDonar = m.FechaHastaCuandoNoPuedeDonar == default(DateTime?) ? m.PuedeDonar : (m.FechaHastaCuandoNoPuedeDonar < DateTime.Now ? true : m.PuedeDonar),
                                     FechaHastaCuandoNoPuedeDonar = m.FechaHastaCuandoNoPuedeDonar == default(DateTime?) ? default(DateTime?) : (m.FechaHastaCuandoNoPuedeDonar < DateTime.Now ? default(DateTime?) : m.FechaHastaCuandoNoPuedeDonar),
                                     Observacion = m.Observacion
                                 }).ToList();



                    return lista;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:FiltrarPostulante."
                          , new object[] { null });
                }
            }
        }
        public override FindPostulante DatosPostulante(int tipoDocumento, string nroDoc)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    object[] parameters = { tipoDocumento, nroDoc };

                    var data = ctx.Database.SqlQuery<FindPostulante>("[ObtenerDatosPostulantexDNI] {0}, {1}", parameters).ToList();

                    if (data.Count != 0)
                        return data.FirstOrDefault();
                    else
                        return null;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:FiltrarPostulante."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarEvaluacionPostulante(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var terminosBusqueda = ObtenerTerminosBusquedaPostulante(busquedaGeneral, nombreCompleto);
                    page = page < 1 ? 1 : page;
                    rows = rows < 1 ? 10 : rows;
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<ExamenClinico> repExaClinico = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> repExaComp = new EfRepositorio<ExamenComplementario>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);

                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 //join c in repExaClinico.Table on b.ExamenClinicoId equals c.ExamenClinicoId
                                 //join d in repExaComp.Table on b.ExamenComplementarioId equals d.ExamenComplementarioId
                                 join e in repAnalisis.Table on b.BSAnalisisId equals e.BSAnalisisId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join f in repGrupo.Table on a.GrupoId equals f.GrupoId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join g in repFactor.Table on a.FactorId equals g.FactorId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 where b.PeriodoFicha == periodo &&
                                 (estadoEvaluacionId == null || b.EstadoEvaluacionId == estadoEvaluacionId) && b.FlagEliminado == false &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (numeroLote == null || b.NumeroLoteCandidato == numeroLote || b.NumeroLoteDonante == numeroLote || b.NroLoteBolsa == numeroLote) &&
                                 b.EstadoEvaluacionId != (int)EstadoEvaluacion.Eliminado
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.FechaModificacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     b.NroLoteBolsa,
                                     //b.NumeroLoteTemporal,
                                     b.TipoEvaluacionId,
                                     b.TipoExclusionId,
                                     b.TipoDonanteId,
                                     b.DescarteDonacionNivelId,
                                     b.DescarteDonacionObservacion,
                                     b.DescarteDonacionFecha,
                                     b.DescarteDonacionUsuario,
                                     a.PostulanteId,
                                     a.GrupoId,
                                     a.FactorId,
                                     a.TipoDonacionId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.Sexo,
                                     a.LugarNacimiento,
                                     a.LugarProcedencia,
                                     a.CentroTrabajo,
                                     a.EstadoCivilId,
                                     a.Domicilio,
                                     a.Telefono,
                                     a.Celular,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     a.Ocupacion,
                                     a.NumeroDocumento,
                                     a.TipoDocumentoId,
                                     b.BSAnalisisId,
                                     NroBolsa = q1 == null ? null : q1.NroBolsa,
                                     CodigoFabBolsa = q1 == null ? null : q1.CodigoFabBolsa,
                                     TamizajeApto = q1 == null ? null : q1.TamizajeApto,
                                     GrupoSanguineo = q2 == null ? null : q2.Nombre,
                                     Factor = q2 == null ? null : q3.Nombre,
                                     b.FechaNumeroLoteCandidato                                     
                                 });

                    foreach (var terminoBusqueda in terminosBusqueda)
                    {
                        var termino = terminoBusqueda;
                        lista = lista.Where(x =>
                            (x.Nombres ?? "").ToUpper().Contains(termino) ||
                            (x.ApellidoPaterno ?? "").ToUpper().Contains(termino) ||
                            (x.ApellidoMaterno ?? "").ToUpper().Contains(termino) ||
                            (x.NumeroDocumento ?? "").ToUpper().Contains(termino) ||
                            (x.CodigoPostulante ?? "").ToUpper().Contains(termino) ||
                            (x.CodigoEvaluacion ?? "").ToUpper().Contains(termino) ||
                            (x.NumeroLoteCandidato ?? "").ToUpper().Contains(termino) ||
                            (x.NumeroLoteDonante ?? "").ToUpper().Contains(termino) ||
                            (x.NroLoteBolsa ?? "").ToUpper().Contains(termino) ||
                            (x.NroBolsa ?? "").ToUpper().Contains(termino) ||
                            (x.CodigoFabBolsa ?? "").ToUpper().Contains(termino));
                    }

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = lista.ToList().Select(m => new Evaluacion()
                    {
                        EvaluacionId = m.EvaluacionId,
                        FechaCreacion = m.FechaCreacion,
                        FechaModificacion = m.FechaModificacion,
                        EstadoEvaluacionId = m.EstadoEvaluacionId,
                        ExamenClinicoId = m.ExamenClinicoId,
                        ExamenComplementarioId = m.ExamenComplementarioId,
                        PostulanteId = m.PostulanteId,
                        FlagActivo = m.FlagActivo,
                        CodigoEvaluacion = m.CodigoEvaluacion,
                        BSAnalisisId = m.BSAnalisisId,
                        NumeroLoteCandidato = m.NumeroLoteCandidato,
                        NumeroLoteDonante = m.NumeroLoteDonante,
                        NroLoteBolsa = m.NroLoteBolsa,
                        //NumeroLoteTemporal = m.NumeroLoteTemporal,
                        TipoEvaluacionId = m.TipoEvaluacionId,
                        TipoExclusionId = m.TipoExclusionId,
                        TipoDonanteId = m.TipoDonanteId,
                        DescarteDonacionNivelId = m.DescarteDonacionNivelId,
                        DescarteDonacionObservacion = m.DescarteDonacionObservacion,
                        DescarteDonacionFecha = m.DescarteDonacionFecha,
                        DescarteDonacionUsuario = m.DescarteDonacionUsuario,
                        TamizajeApto = m.TamizajeApto,
                        NombreGrupo = m.GrupoSanguineo,
                        NombreFactor = m.Factor,
                        FechaNumeroLoteCandidato = m.FechaNumeroLoteCandidato,
                        NombreCompleto = m.ApellidoPaterno.ToUpper() + " " + m.ApellidoMaterno.ToUpper() + " " + m.Nombres.ToUpper(),
                        BSAnalisis = new BSAnalisis()
                        {
                            TamizajeApto = m.TamizajeApto
                        },
                        Postulante = new Postulante()
                        {
                            PostulanteId = m.PostulanteId,
                            GrupoId = m.GrupoId,
                            FactorId = m.FactorId,
                            TipoDonacionId = m.TipoDonacionId,
                            CodigoPostulante = m.CodigoPostulante,
                            Nombres = m.Nombres,
                            ApellidoPaterno = m.ApellidoPaterno,
                            ApellidoMaterno = m.ApellidoMaterno,
                            FechaNacimiento = m.FechaNacimiento,
                            Sexo = m.Sexo,
                            LugarNacimiento = m.LugarNacimiento,
                            LugarProcedencia = m.LugarProcedencia,
                            CentroTrabajo = m.CentroTrabajo,
                            EstadoCivilId = m.EstadoCivilId,
                            Domicilio = m.Domicilio,
                            Telefono = m.Telefono,
                            Celular = m.Celular,
                            FlagActivo = m.PostulanteFlagActivo,
                            FlagEliminado = m.FlagEliminado,
                            Ocupacion = m.Ocupacion,
                            NumeroDocumento = m.NumeroDocumento,
                            TipoDocumentoId = m.TipoDocumentoId,
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarEvaluacionPostulante."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarEvaluacionPostulanteADM(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var terminosBusqueda = ObtenerTerminosBusquedaPostulante(busquedaGeneral, nombreCompleto);
                    page = page < 1 ? 1 : page;
                    rows = rows < 1 ? 10 : rows;
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<ExamenClinico> repExaClinico = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> repExaComp = new EfRepositorio<ExamenComplementario>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);

                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 //join c in repExaClinico.Table on b.ExamenClinicoId equals c.ExamenClinicoId
                                 //join d in repExaComp.Table on b.ExamenComplementarioId equals d.ExamenComplementarioId
                                 join e in repAnalisis.Table on b.BSAnalisisId equals e.BSAnalisisId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join f in repGrupo.Table on a.GrupoId equals f.GrupoId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join g in repFactor.Table on a.FactorId equals g.FactorId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 where b.PeriodoFicha == periodo &&
                                 (estadoEvaluacionId == null || b.EstadoEvaluacionId == estadoEvaluacionId) && b.FlagEliminado == false &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (numeroLote == null || b.NumeroLoteCandidato == numeroLote || b.NumeroLoteDonante == numeroLote || b.NroLoteBolsa == numeroLote)
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.FechaModificacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     b.NroLoteBolsa,
                                     //b.NumeroLoteTemporal,
                                     b.TipoEvaluacionId,
                                     b.TipoExclusionId,
                                     b.TipoDonanteId,
                                     b.DescarteDonacionNivelId,
                                     b.DescarteDonacionObservacion,
                                     b.DescarteDonacionFecha,
                                     b.DescarteDonacionUsuario,
                                     a.PostulanteId,
                                     a.GrupoId,
                                     a.FactorId,
                                     a.TipoDonacionId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.Sexo,
                                     a.LugarNacimiento,
                                     a.LugarProcedencia,
                                     a.CentroTrabajo,
                                     a.EstadoCivilId,
                                     a.Domicilio,
                                     a.Telefono,
                                     a.Celular,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     a.Ocupacion,
                                     a.NumeroDocumento,
                                     a.TipoDocumentoId,
                                     b.BSAnalisisId,
                                     NroBolsa = q1 == null ? null : q1.NroBolsa,
                                     CodigoFabBolsa = q1 == null ? null : q1.CodigoFabBolsa,
                                     TamizajeApto = q1 == null ? null : q1.TamizajeApto,
                                     GrupoSanguineo = q2 == null ? null : q2.Nombre,
                                     Factor = q2 == null ? null : q3.Nombre,
                                     b.FechaNumeroLoteCandidato
                                 });

                    foreach (var terminoBusqueda in terminosBusqueda)
                    {
                        var termino = terminoBusqueda;
                        lista = lista.Where(x =>
                            (x.Nombres ?? "").ToUpper().Contains(termino) ||
                            (x.ApellidoPaterno ?? "").ToUpper().Contains(termino) ||
                            (x.ApellidoMaterno ?? "").ToUpper().Contains(termino) ||
                            (x.NumeroDocumento ?? "").ToUpper().Contains(termino) ||
                            (x.CodigoPostulante ?? "").ToUpper().Contains(termino) ||
                            (x.CodigoEvaluacion ?? "").ToUpper().Contains(termino) ||
                            (x.NumeroLoteCandidato ?? "").ToUpper().Contains(termino) ||
                            (x.NumeroLoteDonante ?? "").ToUpper().Contains(termino) ||
                            (x.NroLoteBolsa ?? "").ToUpper().Contains(termino) ||
                            (x.NroBolsa ?? "").ToUpper().Contains(termino) ||
                            (x.CodigoFabBolsa ?? "").ToUpper().Contains(termino));
                    }

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = lista.ToList().Select(m => new Evaluacion()
                    {
                        EvaluacionId = m.EvaluacionId,
                        FechaCreacion = m.FechaCreacion,
                        FechaModificacion = m.FechaModificacion,
                        EstadoEvaluacionId = m.EstadoEvaluacionId,
                        ExamenClinicoId = m.ExamenClinicoId,
                        ExamenComplementarioId = m.ExamenComplementarioId,
                        PostulanteId = m.PostulanteId,
                        FlagActivo = m.FlagActivo,
                        CodigoEvaluacion = m.CodigoEvaluacion,
                        BSAnalisisId = m.BSAnalisisId,
                        NumeroLoteCandidato = m.NumeroLoteCandidato,
                        NumeroLoteDonante = m.NumeroLoteDonante,
                        NroLoteBolsa = m.NroLoteBolsa,
                        //NumeroLoteTemporal = m.NumeroLoteTemporal,
                        TipoEvaluacionId = m.TipoEvaluacionId,
                        TipoExclusionId = m.TipoExclusionId,
                        TipoDonanteId = m.TipoDonanteId,
                        DescarteDonacionNivelId = m.DescarteDonacionNivelId,
                        DescarteDonacionObservacion = m.DescarteDonacionObservacion,
                        DescarteDonacionFecha = m.DescarteDonacionFecha,
                        DescarteDonacionUsuario = m.DescarteDonacionUsuario,
                        TamizajeApto = m.TamizajeApto,
                        NombreGrupo = m.GrupoSanguineo,
                        NombreFactor = m.Factor,
                        FechaNumeroLoteCandidato = m.FechaNumeroLoteCandidato,
                        NombreCompleto = m.ApellidoPaterno.ToUpper() + " " + m.ApellidoMaterno.ToUpper() + " " + m.Nombres.ToUpper(),
                        BSAnalisis = new BSAnalisis()
                        {
                            TamizajeApto = m.TamizajeApto
                        },
                        Postulante = new Postulante()
                        {
                            PostulanteId = m.PostulanteId,
                            GrupoId = m.GrupoId,
                            FactorId = m.FactorId,
                            TipoDonacionId = m.TipoDonacionId,
                            CodigoPostulante = m.CodigoPostulante,
                            Nombres = m.Nombres,
                            ApellidoPaterno = m.ApellidoPaterno,
                            ApellidoMaterno = m.ApellidoMaterno,
                            FechaNacimiento = m.FechaNacimiento,
                            Sexo = m.Sexo,
                            LugarNacimiento = m.LugarNacimiento,
                            LugarProcedencia = m.LugarProcedencia,
                            CentroTrabajo = m.CentroTrabajo,
                            EstadoCivilId = m.EstadoCivilId,
                            Domicilio = m.Domicilio,
                            Telefono = m.Telefono,
                            Celular = m.Celular,
                            FlagActivo = m.PostulanteFlagActivo,
                            FlagEliminado = m.FlagEliminado,
                            Ocupacion = m.Ocupacion,
                            NumeroDocumento = m.NumeroDocumento,
                            TipoDocumentoId = m.TipoDocumentoId,
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarEvaluacionPostulante."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarDonantes(string donante, int? anio, int? mes, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<BSAnalisis> repBSAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<ExamenClinico> repExaClinico = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> repExaComplementario = new EfRepositorio<ExamenComplementario>(ctx);

                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<EstadoCivil> repEstadoCivil = new EfRepositorio<EstadoCivil>(ctx);
                    IRepositorio<TipoDocumento> repTipoDocumento = new EfRepositorio<TipoDocumento>(ctx);



                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repExaClinico.Table on b.ExamenClinicoId equals c.ExamenClinicoId
                                 join d in repExaComplementario.Table on b.ExamenComplementarioId equals d.ExamenComplementarioId
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join g in repTipoDonacion.Table on a.TipoDonacionId equals g.TipoDonacionId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join h in repEstadoCivil.Table on a.EstadoCivilId equals h.EstadoCivilId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 join i in repTipoDocumento.Table on a.TipoDocumentoId equals i.TipoDocumentoId into p5
                                 from q5 in p5.DefaultIfEmpty()
                                 join j in repReceptor.Table on b.ReceptorId equals j.ReceptorId into p6
                                 from q6 in p6.DefaultIfEmpty()
                                 join K in repBSAnalisis.Table on b.BSAnalisisId equals K.BSAnalisisId into p7
                                 from q7 in p7.DefaultIfEmpty()
                                 where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                 b.FlagEliminado == false &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (mes == null || b.FechaCreacion.Month == mes) &&
                                 (donante == null || (a.Nombres + " " + a.ApellidoPaterno + " " + a.ApellidoMaterno + a.NumeroDocumento).Contains(donante.ToUpper()))
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     a.PostulanteId,
                                     a.GrupoId,
                                     Grupo = q1 == null ? "" : q1.Nombre,
                                     a.FactorId,
                                     Factor = q2 == null ? "" : q2.Nombre,
                                     a.TipoDonacionId,
                                     TipoDonacion = q3 == null ? "" : q3.Nombre,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.Sexo,
                                     a.LugarNacimiento,
                                     a.LugarProcedencia,
                                     a.CentroTrabajo,
                                     a.EstadoCivilId,
                                     EstadoCivil = q4 == null ? "" : q4.Nombre,
                                     a.Domicilio,
                                     a.Telefono,
                                     a.Celular,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     a.Ocupacion,
                                     a.NumeroDocumento,
                                     a.TipoDocumentoId,
                                     TipoDocumento = q5 == null ? "" : q5.Nombre,
                                     b.BSAnalisisId,


                                     RReceptorId = q6 == null ? 0 : q6.ReceptorId,
                                     RGrupoId = q6 == null ? null : q6.GrupoId,
                                     RFactorId = q6 == null ? null : q6.FactorId,
                                     RCodigoReceptor = q6 == null ? null : q6.CodigoReceptor,
                                     RNombres = q6 == null ? null : q6.Nombres,
                                     RApellidoPaterno = q6 == null ? null : q6.ApellidoPaterno,
                                     RApellidoMaterno = q6 == null ? null : q6.ApellidoMaterno,
                                     RFechaNacimiento = q6 == null ? null : q6.FechaNacimiento,
                                     RTipoDocumentoId = q6 == null ? null : q6.TipoDocumentoId,
                                     RNroDocumento = q6 == null ? null : q6.NroDocumento,
                                     RNroHistoriaClinica = q6 == null ? null : q6.NroHistoriaClinica,
                                     RCodigoInterno = q6 == null ? null : q6.CodigoInterno,
                                     //NroLote = q7 == null ? null : q7.NroLote
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     //b.NumeroLoteTemporal
                                 });

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = lista.ToList().Select(m => new Evaluacion()
                    {
                        EvaluacionId = m.EvaluacionId,
                        FechaCreacion = m.FechaCreacion,
                        EstadoEvaluacionId = m.EstadoEvaluacionId,
                        ExamenClinicoId = m.ExamenClinicoId,
                        ExamenComplementarioId = m.ExamenComplementarioId,
                        PostulanteId = m.PostulanteId,
                        FlagActivo = m.FlagActivo,
                        CodigoEvaluacion = m.CodigoEvaluacion,
                        BSAnalisisId = m.BSAnalisisId,
                        //NroLote = m.NroLote,

                        NumeroLoteDonante = m.NumeroLoteDonante,
                        NumeroLoteCandidato = m.NumeroLoteCandidato,
                        //NumeroLoteTemporal = m.NumeroLoteTemporal,
                        Postulante = new Postulante()
                        {
                            PostulanteId = m.PostulanteId,
                            GrupoId = m.GrupoId,
                            Grupo = new Grupo()
                            {
                                Nombre = m.Grupo
                            },
                            FactorId = m.FactorId,
                            Factor = new Factor()
                            {
                                Nombre = m.Factor
                            },
                            TipoDonacionId = m.TipoDonacionId,
                            TipoDonacion = new TipoDonacion()
                            {
                                Nombre = m.TipoDonacion
                            },
                            CodigoPostulante = m.CodigoPostulante,
                            Nombres = m.Nombres,
                            ApellidoPaterno = m.ApellidoPaterno,
                            ApellidoMaterno = m.ApellidoMaterno,
                            FechaNacimiento = m.FechaNacimiento,
                            Sexo = m.Sexo,
                            LugarNacimiento = m.LugarNacimiento,
                            LugarProcedencia = m.LugarProcedencia,
                            CentroTrabajo = m.CentroTrabajo,
                            EstadoCivilId = m.EstadoCivilId,
                            EstadoCivil = new EstadoCivil()
                            {
                                Nombre = m.EstadoCivil
                            },
                            Domicilio = m.Domicilio,
                            Telefono = m.Telefono,
                            Celular = m.Celular,
                            FlagActivo = m.PostulanteFlagActivo,
                            FlagEliminado = m.FlagEliminado,
                            Ocupacion = m.Ocupacion,
                            NumeroDocumento = m.NumeroDocumento,
                            TipoDocumentoId = m.TipoDocumentoId,
                            TipoDocumento = new TipoDocumento()
                            {
                                Nombre = m.TipoDocumento
                            }
                        },
                        Receptor = new Receptor()
                        {
                            ReceptorId = m.RReceptorId,
                            GrupoId = m.RGrupoId,
                            FactorId = m.RFactorId,
                            CodigoReceptor = m.RCodigoReceptor,
                            Nombres = m.RNombres,
                            ApellidoPaterno = m.RApellidoPaterno,
                            ApellidoMaterno = m.RApellidoMaterno,
                            FechaNacimiento = m.RFechaNacimiento,
                            TipoDocumentoId = m.RTipoDocumentoId,
                            NroDocumento = m.RNroDocumento,
                            NroHistoriaClinica = m.RNroHistoriaClinica,
                            CodigoInterno = m.RCodigoInterno,
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarDonantes."
                          , new object[] { null });
                }
            }
        }
        public override List<QryConsultaDonates> ConsultaDonantes(string donante, int? anio, int? mes, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { donante, anio, mes };

                    // El procedimiento devuelve una fila por donación/receptor. Esta
                    // pantalla es el padrón de donantes: se consolida por documento
                    // para que un mismo donante aparezca una sola vez. El detalle de
                    // trazabilidad conserva las donaciones y receptores asociados.
                    var data = ctx.Database.SqlQuery<QryConsultaDonates>("[SP_ConsultaDonantes] {0}, {1}, {2}", parameters).ToList();
                    Func<QryConsultaDonates, DateTime> fechaEvaluacion = registro =>
                    {
                        DateTime fecha;
                        return DateTime.TryParse(registro.FechaEvaluacion, out fecha) ? fecha : DateTime.MinValue;
                    };
                    var donantes = data
                        .GroupBy(x => !string.IsNullOrWhiteSpace(x.NumeroDocumento)
                            ? x.NumeroDocumento.Trim().ToUpper()
                            : (x.Donante ?? string.Empty).Trim().ToUpper())
                        .Select(x => x.OrderByDescending(fechaEvaluacion).First())
                        .ToList();

                    nroTotalRegistros = donantes.Count;
                    var pagina = Math.Max(page, 1);
                    var tamanoPagina = Math.Max(rows, 1);
                    var listaFinal = donantes.Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ConsultaDonantes."
                          , new object[] { null });
                }
            }
        }
        public override List<HistorialClinicoDonante> ListarHistorialClinicoDonante(string numeroDocumento, int page, int rows, out int nroTotalRegistros)
        {
            numeroDocumento = string.IsNullOrWhiteSpace(numeroDocumento) ? null : numeroDocumento.Trim();
            nroTotalRegistros = 0;

            if (numeroDocumento == null)
                return new List<HistorialClinicoDonante>();

            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<TipoDonante> repTipoDonante = new EfRepositorio<TipoDonante>(ctx);
                    IRepositorio<TipoExclusion> repTipoExclusion = new EfRepositorio<TipoExclusion>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<ExamenComplementario> repExamenComplementario = new EfRepositorio<ExamenComplementario>(ctx);
                    IRepositorio<TipoDocumento> repTipoDocumento = new EfRepositorio<TipoDocumento>(ctx);
                    var parentescos = ctx.Database.SqlQuery<ListaParentesco>("[sp_ParentescoListaCmb]").ToList();

                    var historial = from postulante in repPostulante.Table
                                    join evaluacion in repEvaluacion.Table on postulante.PostulanteId equals evaluacion.PostulanteId
                                    join receptor in repReceptor.Table on evaluacion.ReceptorId equals receptor.ReceptorId into receptores
                                    from receptor in receptores.DefaultIfEmpty()
                                    join analisis in repAnalisis.Table on evaluacion.BSAnalisisId equals analisis.BSAnalisisId into analisisLista
                                    from analisis in analisisLista.DefaultIfEmpty()
                                    join examenComplementario in repExamenComplementario.Table on evaluacion.ExamenComplementarioId equals examenComplementario.ExamenComplementarioId into examenesComplementarios
                                    from examenComplementario in examenesComplementarios.DefaultIfEmpty()
                                    join tipoDonacion in repTipoDonacion.Table on evaluacion.TipoDonacionId equals tipoDonacion.TipoDonacionId into tiposDonacion
                                    from tipoDonacion in tiposDonacion.DefaultIfEmpty()
                                    join tipoDonante in repTipoDonante.Table on evaluacion.TipoDonanteId equals tipoDonante.TipoDonanteId into tiposDonante
                                    from tipoDonante in tiposDonante.DefaultIfEmpty()
                                    join tipoExclusion in repTipoExclusion.Table on evaluacion.TipoExclusionId equals tipoExclusion.TipoExclusionId into tiposExclusion
                                    from tipoExclusion in tiposExclusion.DefaultIfEmpty()
                                    join grupoReceptor in repGrupo.Table on receptor.GrupoId equals grupoReceptor.GrupoId into gruposReceptor
                                    from grupoReceptor in gruposReceptor.DefaultIfEmpty()
                                    join factorReceptor in repFactor.Table on receptor.FactorId equals factorReceptor.FactorId into factoresReceptor
                                    from factorReceptor in factoresReceptor.DefaultIfEmpty()
                                    join grupoDonante in repGrupo.Table on postulante.GrupoId equals grupoDonante.GrupoId into gruposDonante
                                    from grupoDonante in gruposDonante.DefaultIfEmpty()
                                    join factorDonante in repFactor.Table on postulante.FactorId equals factorDonante.FactorId into factoresDonante
                                    from factorDonante in factoresDonante.DefaultIfEmpty()
                                    join tipoDocumentoReceptor in repTipoDocumento.Table on receptor.TipoDocumentoId equals tipoDocumentoReceptor.TipoDocumentoId into documentosReceptor
                                    from tipoDocumentoReceptor in documentosReceptor.DefaultIfEmpty()
                                    where postulante.FlagActivo && !postulante.FlagEliminado &&
                                          evaluacion.FlagActivo && !evaluacion.FlagEliminado &&
                                          postulante.NumeroDocumento == numeroDocumento
                                    orderby evaluacion.FechaCreacion descending, evaluacion.EvaluacionId descending
                                    select new
                                    {
                                        evaluacion.EvaluacionId,
                                        evaluacion.CodigoEvaluacion,
                                        evaluacion.FechaCreacion,
                                        evaluacion.NumeroLoteDonante,
                                        evaluacion.NumeroLoteCandidato,
                                        evaluacion.NroLoteBolsa,
                                        evaluacion.TipoParentescoId,
                                        evaluacion.EstadoEvaluacionId,
                                        evaluacion.FechaHastaCuandoNoPuedeDonar,
                                        evaluacion.Observacion,
                                        evaluacion.DescarteDonacionNivelId,
                                        evaluacion.DescarteDonacionObservacion,
                                        evaluacion.DescarteDonacionFecha,
                                        evaluacion.AceptaDonar,
                                        ReceptorId = evaluacion.ReceptorId,
                                        NombreReceptor = receptor == null ? null : receptor.Nombres,
                                        ApellidoPaternoReceptor = receptor == null ? null : receptor.ApellidoPaterno,
                                        ApellidoMaternoReceptor = receptor == null ? null : receptor.ApellidoMaterno,
                                        HistoriaClinica = receptor == null ? null : receptor.NroHistoriaClinica,
                                        CodigoReceptor = receptor == null ? null : receptor.CodigoReceptor,
                                        CodigoInternoReceptor = receptor == null ? null : receptor.CodigoInterno,
                                        DocumentoReceptor = receptor == null ? null : receptor.NroDocumento,
                                        SexoReceptor = receptor == null ? null : receptor.Sexo,
                                        FechaNacimientoReceptor = receptor == null ? (DateTime?)null : receptor.FechaNacimiento,
                                        GrupoReceptor = grupoReceptor == null ? null : grupoReceptor.Nombre,
                                        FactorReceptor = factorReceptor == null ? null : factorReceptor.Nombre,
                                        GrupoDonante = grupoDonante == null ? null : grupoDonante.Nombre,
                                        FactorDonante = factorDonante == null ? null : factorDonante.Nombre,
                                        FenotipoRH = examenComplementario == null ? null : examenComplementario.FenotipoRh,
                                        TipoDocumentoReceptor = tipoDocumentoReceptor == null ? null : tipoDocumentoReceptor.Nombre,
                                        ClaseDonante = tipoDonante == null ? null : tipoDonante.Nombre,
                                        TipoDonacion = tipoDonacion == null ? null : tipoDonacion.Nombre,
                                        TipoExclusion = tipoExclusion == null ? null : tipoExclusion.Nombre,
                                        TamizajeApto = analisis == null ? (bool?)null : analisis.TamizajeApto
                                    };

                    nroTotalRegistros = historial.Count();
                    var pagina = Math.Max(page, 1);
                    var tamanoPagina = Math.Max(rows, 1);
                    var evaluaciones = historial.Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina).ToList();

                    return evaluaciones.Select(m =>
                    {
                        var parentesco = "No registrado";
                        if (m.TipoParentescoId.HasValue)
                        {
                            var tipoParentesco = parentescos.FirstOrDefault(x => x.TipoParentescoId == m.TipoParentescoId.Value);
                            parentesco = tipoParentesco == null ? "No registrado" : tipoParentesco.Nombre;
                        }

                        var lote = !string.IsNullOrWhiteSpace(m.NumeroLoteDonante)
                            ? m.NumeroLoteDonante
                            : (!string.IsNullOrWhiteSpace(m.NumeroLoteCandidato) ? m.NumeroLoteCandidato : m.NroLoteBolsa);
                        var receptorNombre = m.ReceptorId.HasValue
                            ? string.Format("{0} {1} {2}", m.ApellidoPaternoReceptor, m.ApellidoMaternoReceptor, m.NombreReceptor).Trim()
                            : string.Empty;
                        var grupoFactorReceptor = string.Format("{0} {1}", m.GrupoReceptor, m.FactorReceptor).Trim();
                        var grupoFactorDonante = string.Format("{0} {1}", m.GrupoDonante, m.FactorDonante).Trim();
                        var sexoReceptor = m.SexoReceptor == "M"
                            ? "Masculino"
                            : (m.SexoReceptor == "F" ? "Femenino" : "No registrado");
                        var edadReceptor = string.Empty;
                        if (m.FechaNacimientoReceptor.HasValue)
                        {
                            var hoy = DateTime.Today;
                            var edad = hoy.Year - m.FechaNacimientoReceptor.Value.Year;
                            if (m.FechaNacimientoReceptor.Value.Date > hoy.AddYears(-edad)) edad--;
                            edadReceptor = edad >= 0 ? edad.ToString() + " años" : string.Empty;
                        }

                        return new HistorialClinicoDonante
                        {
                            EvaluacionId = m.EvaluacionId,
                            CodigoEvaluacion = m.CodigoEvaluacion,
                            FechaEvaluacion = m.FechaCreacion.ToString("dd/MM/yyyy HH:mm"),
                            Lote = string.IsNullOrWhiteSpace(lote) ? "No registrado" : lote,
                            NombreReceptor = receptorNombre,
                            HistoriaClinica = m.HistoriaClinica,
                            CodigoReceptor = m.CodigoReceptor,
                            TipoDocumentoReceptor = m.TipoDocumentoReceptor,
                            DocumentoReceptor = m.DocumentoReceptor,
                            CodigoInternoReceptor = m.CodigoInternoReceptor,
                            GrupoFactorReceptor = grupoFactorReceptor,
                            GrupoFactorDonante = grupoFactorDonante,
                            FenotipoRH = m.FenotipoRH,
                            SexoEdadReceptor = string.IsNullOrWhiteSpace(edadReceptor) ? sexoReceptor : sexoReceptor + " / " + edadReceptor,
                            ClaseDonante = m.ClaseDonante,
                            TipoDonacion = m.TipoDonacion,
                            Parentesco = parentesco,
                            EstadoEvaluacion = m.EstadoEvaluacionId.HasValue
                                ? Util.GetEnumDescription((EstadoEvaluacion)m.EstadoEvaluacionId.Value)
                                : "Pendiente",
                            AceptaDonar = m.AceptaDonar.HasValue ? (m.AceptaDonar.Value ? "Sí" : "No") : "No registrado",
                            TipoExclusion = m.TipoExclusion,
                            FechaRestriccion = m.FechaHastaCuandoNoPuedeDonar.HasValue
                                ? m.FechaHastaCuandoNoPuedeDonar.Value.ToString("dd/MM/yyyy")
                                : string.Empty,
                            Observacion = m.Observacion,
                            ResultadoTamizaje = m.TamizajeApto.HasValue
                                ? (m.TamizajeApto.Value ? "APTO" : "NO APTO")
                                : string.Empty,
                            NivelReaccionId = m.DescarteDonacionNivelId,
                            ReaccionVasovagal = m.DescarteDonacionNivelId.HasValue
                                ? Util.GetEnumDescription((NivelDescarteDonacion)m.DescarteDonacionNivelId.Value)
                                : string.Empty,
                            ObservacionReaccion = m.DescarteDonacionObservacion,
                            FechaReaccion = m.DescarteDonacionFecha.HasValue
                                ? m.DescarteDonacionFecha.Value.ToString("dd/MM/yyyy HH:mm")
                                : string.Empty
                        };
                    }).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarHistorialClinicoDonante."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarDonantesPoReceptor(string receptor, int? anio, int? mes, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<BSAnalisis> repBSAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<ExamenClinico> rep3 = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> rep4 = new EfRepositorio<ExamenComplementario>(ctx);

                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<EstadoCivil> repEstadoCivil = new EfRepositorio<EstadoCivil>(ctx);
                    IRepositorio<TipoDocumento> repTipoDocumento = new EfRepositorio<TipoDocumento>(ctx);

                    var ReceptorId = receptor == null ? 0 : int.Parse(receptor);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in rep3.Table on b.ExamenClinicoId equals c.ExamenClinicoId
                                 join d in rep4.Table on b.ExamenComplementarioId equals d.ExamenComplementarioId
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join g in repTipoDonacion.Table on a.TipoDonacionId equals g.TipoDonacionId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join h in repEstadoCivil.Table on a.EstadoCivilId equals h.EstadoCivilId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 join i in repTipoDocumento.Table on a.TipoDocumentoId equals i.TipoDocumentoId into p5
                                 from q5 in p5.DefaultIfEmpty()
                                 join j in repReceptor.Table on b.ReceptorId equals j.ReceptorId into p6
                                 from q6 in p6.DefaultIfEmpty()
                                 join K in repBSAnalisis.Table on b.BSAnalisisId equals K.BSAnalisisId into p7
                                 from q7 in p7.DefaultIfEmpty()
                                 where b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (mes == null || b.FechaCreacion.Month == mes) &&
                                 (receptor == null || q6.ReceptorId == ReceptorId) // || q6.Nombres.Contains(receptor) || q6.ApellidoPaterno.Contains(receptor) || q6.ApellidoMaterno.Contains(receptor))
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     a.PostulanteId,
                                     a.GrupoId,
                                     Grupo = q1 == null ? "" : q1.Nombre,
                                     a.FactorId,
                                     Factor = q2 == null ? "" : q2.Nombre,
                                     a.TipoDonacionId,
                                     TipoDonacion = q3 == null ? "" : q3.Nombre,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.Sexo,
                                     a.LugarNacimiento,
                                     a.LugarProcedencia,
                                     a.CentroTrabajo,
                                     a.EstadoCivilId,
                                     EstadoCivil = q4 == null ? "" : q4.Nombre,
                                     a.Domicilio,
                                     a.Telefono,
                                     a.Celular,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     a.Ocupacion,
                                     a.NumeroDocumento,
                                     a.TipoDocumentoId,
                                     TipoDocumento = q5 == null ? "" : q5.Nombre,
                                     b.BSAnalisisId,


                                     RReceptorId = q6 == null ? 0 : q6.ReceptorId,
                                     RGrupoId = q6 == null ? null : q6.GrupoId,
                                     RFactorId = q6 == null ? null : q6.FactorId,
                                     RCodigoReceptor = q6 == null ? null : q6.CodigoReceptor,
                                     RNombres = q6 == null ? null : q6.Nombres,
                                     RApellidoPaterno = q6 == null ? null : q6.ApellidoPaterno,
                                     RApellidoMaterno = q6 == null ? null : q6.ApellidoMaterno,
                                     RFechaNacimiento = q6 == null ? null : q6.FechaNacimiento,
                                     RTipoDocumentoId = q6 == null ? null : q6.TipoDocumentoId,
                                     RNroDocumento = q6 == null ? null : q6.NroDocumento,
                                     RNroHistoriaClinica = q6 == null ? null : q6.NroHistoriaClinica,
                                     RCodigoInterno = q6 == null ? null : q6.CodigoInterno,
                                     //NroLote = q7 == null ? null : q7.NroLote
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante
                                 });

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = lista.ToList().Select(m => new Evaluacion()
                    {
                        EvaluacionId = m.EvaluacionId,
                        FechaCreacion = m.FechaCreacion,
                        EstadoEvaluacionId = m.EstadoEvaluacionId,
                        ExamenClinicoId = m.ExamenClinicoId,
                        ExamenComplementarioId = m.ExamenComplementarioId,
                        PostulanteId = m.PostulanteId,
                        FlagActivo = m.FlagActivo,
                        CodigoEvaluacion = m.CodigoEvaluacion,
                        BSAnalisisId = m.BSAnalisisId,
                        //NroLote = m.NroLote,
                        NumeroLoteDonante = m.NumeroLoteDonante,
                        NumeroLoteCandidato = m.NumeroLoteCandidato,
                        Postulante = new Postulante()
                        {
                            PostulanteId = m.PostulanteId,
                            GrupoId = m.GrupoId,
                            Grupo = new Grupo()
                            {
                                Nombre = m.Grupo
                            },
                            FactorId = m.FactorId,
                            Factor = new Factor()
                            {
                                Nombre = m.Factor
                            },
                            TipoDonacionId = m.TipoDonacionId,
                            TipoDonacion = new TipoDonacion()
                            {
                                Nombre = m.TipoDonacion
                            },
                            CodigoPostulante = m.CodigoPostulante,
                            Nombres = m.Nombres,
                            ApellidoPaterno = m.ApellidoPaterno,
                            ApellidoMaterno = m.ApellidoMaterno,
                            FechaNacimiento = m.FechaNacimiento,
                            Sexo = m.Sexo,
                            LugarNacimiento = m.LugarNacimiento,
                            LugarProcedencia = m.LugarProcedencia,
                            CentroTrabajo = m.CentroTrabajo,
                            EstadoCivilId = m.EstadoCivilId,
                            EstadoCivil = new EstadoCivil()
                            {
                                Nombre = m.EstadoCivil
                            },
                            Domicilio = m.Domicilio,
                            Telefono = m.Telefono,
                            Celular = m.Celular,
                            FlagActivo = m.PostulanteFlagActivo,
                            FlagEliminado = m.FlagEliminado,
                            Ocupacion = m.Ocupacion,
                            NumeroDocumento = m.NumeroDocumento,
                            TipoDocumentoId = m.TipoDocumentoId,
                            TipoDocumento = new TipoDocumento()
                            {
                                Nombre = m.TipoDocumento
                            }
                        },
                        Receptor = new Receptor()
                        {
                            ReceptorId = m.RReceptorId,
                            GrupoId = m.RGrupoId,
                            FactorId = m.RFactorId,
                            CodigoReceptor = m.RCodigoReceptor,
                            Nombres = m.RNombres,
                            ApellidoPaterno = m.RApellidoPaterno,
                            ApellidoMaterno = m.RApellidoMaterno,
                            FechaNacimiento = m.RFechaNacimiento,
                            TipoDocumentoId = m.RTipoDocumentoId,
                            NroDocumento = m.RNroDocumento,
                            NroHistoriaClinica = m.RNroHistoriaClinica,
                            CodigoInterno = m.RCodigoInterno,
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarDonantesPoReceptor."
                          , new object[] { null });
                }
            }
        }
        public override List<int> ListarAniosEvaluacionesAptas()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> rep = new EfRepositorio<Evaluacion>(ctx);
                    return rep.Table
                        .Where(p => p.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto)
                        .Select(p => p.FechaCreacion.Year)
                        .Distinct()
                        .OrderByDescending(anio => anio)
                        .ToList();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante,
                        "Error en el metodo:ListarAniosEvaluacionesAptas.",
                        new object[] { null });
                }
            }
        }

        public override List<int> ListarMesesEvaluacionesAptas(int? anio)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> rep = new EfRepositorio<Evaluacion>(ctx);
                    return rep.Table
                        .Where(p => p.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                    (anio == null || p.FechaCreacion.Year == anio.Value))
                        .Select(p => p.FechaCreacion.Month)
                        .Distinct()
                        .OrderBy(mes => mes)
                        .ToList();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante,
                        "Error en el metodo:ListarMesesEvaluacionesAptas.",
                        new object[] { null });
                }
            }
        }

        public override List<Evaluacion> ListarEvaluaciones()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> rep2 = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    var lista = (from a in rep2.Table
                                 join b in repReceptor.Table on a.ReceptorId equals b.ReceptorId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 select new
                                 {
                                     EvaluacionId = a.EvaluacionId,
                                     PostulanteId = a.PostulanteId,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     FechaCreacion = a.FechaCreacion,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion,
                                     EstadoEvaluacionId = a.EstadoEvaluacionId,
                                     ExamenClinicoId = a.ExamenClinicoId,
                                     ExamenComplementarioId = a.ExamenComplementarioId,
                                     BSAnalisisId = a.BSAnalisisId,
                                     CodigoEvaluacion = a.CodigoEvaluacion,
                                     //ReceptorId = a.ReceptorId,
                                     ReceptorId = q1 == null ? 0 : q1.ReceptorId,
                                     GrupoId = q1 == null ? null : q1.GrupoId,
                                     FactorId = q1 == null ? null : q1.FactorId,
                                     CodigoReceptor = q1 == null ? null : q1.CodigoReceptor,
                                     Nombres = q1 == null ? null : q1.Nombres,
                                     ApellidoPaterno = q1 == null ? null : q1.ApellidoPaterno,
                                     ApellidoMaterno = q1 == null ? null : q1.ApellidoMaterno,
                                     FechaNacimiento = q1 == null ? null : q1.FechaNacimiento,
                                     TipoDocumentoId = q1 == null ? null : q1.TipoDocumentoId,
                                     NroDocumento = q1 == null ? null : q1.NroDocumento,
                                     NroHistoriaClinica = q1 == null ? null : q1.NroHistoriaClinica,
                                     CodigoInterno = q1 == null ? null : q1.CodigoInterno
                                 });

                    var listaFinal = lista.ToList().Select(a => new Evaluacion()
                    {
                        EvaluacionId = a.EvaluacionId,
                        PostulanteId = a.PostulanteId,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        CreadoPor = a.CreadoPor,
                        FechaCreacion = a.FechaCreacion,
                        ModificadoPor = a.ModificadoPor,
                        FechaModificacion = a.FechaModificacion,
                        EstadoEvaluacionId = a.EstadoEvaluacionId,
                        ExamenClinicoId = a.ExamenClinicoId,
                        ExamenComplementarioId = a.ExamenComplementarioId,
                        BSAnalisisId = a.BSAnalisisId,
                        CodigoEvaluacion = a.CodigoEvaluacion,
                        ReceptorId = a.ReceptorId,
                        Receptor = new Receptor()
                        {
                            ReceptorId = a.ReceptorId,
                            GrupoId = a.GrupoId,
                            FactorId = a.FactorId,
                            CodigoReceptor = a.CodigoReceptor,
                            Nombres = a.Nombres,
                            ApellidoPaterno = a.ApellidoPaterno,
                            ApellidoMaterno = a.ApellidoMaterno,
                            FechaNacimiento = a.FechaNacimiento,
                            TipoDocumentoId = a.TipoDocumentoId,
                            NroDocumento = a.NroDocumento,
                            NroHistoriaClinica = a.NroHistoriaClinica,
                            FlagActivo = a.FlagActivo,
                            FlagEliminado = a.FlagEliminado,
                            CreadoPor = a.CreadoPor,
                            FechaCreacion = a.FechaCreacion,
                            ModificadoPor = a.ModificadoPor,
                            FechaModificacion = a.FechaModificacion,
                            CodigoInterno = a.CodigoInterno,

                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarEvaluaciones."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarCondicionPostulante(int? anio, int? mes, int? dia, int? tipoDonacionId, int? estadoEvalId, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<BSAnalisis> repBSAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<ExamenClinico> repExaClinico = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> repExaComplementario = new EfRepositorio<ExamenComplementario>(ctx);

                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<EstadoCivil> repEstadoCivil = new EfRepositorio<EstadoCivil>(ctx);
                    IRepositorio<TipoDocumento> repTipoDocumento = new EfRepositorio<TipoDocumento>(ctx);
                    

                    if (estadoEvalId == (int)EstadoEvaluacion.Apto)
                    {
                        var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repExaClinico.Table on b.ExamenClinicoId equals c.ExamenClinicoId
                                 join d in repExaComplementario.Table on b.ExamenComplementarioId equals d.ExamenComplementarioId
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join g in repTipoDonacion.Table on b.TipoDonacionId equals g.TipoDonacionId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join h in repEstadoCivil.Table on a.EstadoCivilId equals h.EstadoCivilId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 join i in repTipoDocumento.Table on a.TipoDocumentoId equals i.TipoDocumentoId into p5
                                 from q5 in p5.DefaultIfEmpty()
                                 join j in repReceptor.Table on b.ReceptorId equals j.ReceptorId into p6
                                 from q6 in p6.DefaultIfEmpty()
                                 join K in repBSAnalisis.Table on b.BSAnalisisId equals K.BSAnalisisId into p7
                                 from q7 in p7.DefaultIfEmpty()
                                 where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                 b.FlagEliminado == false &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (mes == null || b.FechaCreacion.Month == mes) &&
                                 (dia == null || b.FechaCreacion.Day == dia) &&
                                 (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                 (b.EstadoEvaluacionId == estadoEvalId || b.EstadoEvaluacionId == (int)EstadoEvaluacion.NoDona)
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     a.PostulanteId,
                                     a.GrupoId,
                                     Grupo = q1 == null ? "" : q1.Nombre,
                                     a.FactorId,
                                     Factor = q2 == null ? "" : q2.Nombre,
                                     a.TipoDonacionId,
                                     TipoDonacion = q3 == null ? "" : q3.Nombre,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.Sexo,
                                     a.LugarNacimiento,
                                     a.LugarProcedencia,
                                     a.CentroTrabajo,
                                     a.EstadoCivilId,
                                     EstadoCivil = q4 == null ? "" : q4.Nombre,
                                     a.Domicilio,
                                     a.Telefono,
                                     a.Celular,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     a.Ocupacion,
                                     a.NumeroDocumento,
                                     a.TipoDocumentoId,
                                     TipoDocumento = q5 == null ? "" : q5.Nombre,
                                     b.BSAnalisisId,


                                     RReceptorId = q6 == null ? 0 : q6.ReceptorId,
                                     RGrupoId = q6 == null ? null : q6.GrupoId,
                                     RFactorId = q6 == null ? null : q6.FactorId,
                                     RCodigoReceptor = q6 == null ? null : q6.CodigoReceptor,
                                     RNombres = q6 == null ? null : q6.Nombres,
                                     RApellidoPaterno = q6 == null ? null : q6.ApellidoPaterno,
                                     RApellidoMaterno = q6 == null ? null : q6.ApellidoMaterno,
                                     RFechaNacimiento = q6 == null ? null : q6.FechaNacimiento,
                                     RTipoDocumentoId = q6 == null ? null : q6.TipoDocumentoId,
                                     RNroDocumento = q6 == null ? null : q6.NroDocumento,
                                     RNroHistoriaClinica = q6 == null ? null : q6.NroHistoriaClinica,
                                     RCodigoInterno = q6 == null ? null : q6.CodigoInterno,
                                     FechaExtra = q7 == null ? default(DateTime?) : q7.FechaExtraccion,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     //b.NumeroLoteTemporal
                                 });

                        nroTotalRegistros = (from a in lista
                                             select a).Count();

                        lista = lista.Skip((page - 1) * rows).Take(rows);

                        var listaFinal = lista.ToList().Select(m => new Evaluacion()
                        {
                            EvaluacionId = m.EvaluacionId,
                            FechaCreacion = m.FechaExtra == default(DateTime?) ? m.FechaCreacion : (DateTime)m.FechaExtra,
                            EstadoEvaluacionId = m.EstadoEvaluacionId,
                            ExamenClinicoId = m.ExamenClinicoId,
                            ExamenComplementarioId = m.ExamenComplementarioId,
                            PostulanteId = m.PostulanteId,
                            FlagActivo = m.FlagActivo,
                            CodigoEvaluacion = m.CodigoEvaluacion,
                            BSAnalisisId = m.BSAnalisisId,
                            //NroLote = m.NroLote,

                            NumeroLoteDonante = m.NumeroLoteDonante,
                            NumeroLoteCandidato = m.NumeroLoteCandidato,
                            //NumeroLoteTemporal = m.NumeroLoteTemporal,
                            Postulante = new Postulante()
                            {
                                PostulanteId = m.PostulanteId,
                                GrupoId = m.GrupoId,
                                Grupo = new Grupo()
                                {
                                    Nombre = m.Grupo
                                },
                                FactorId = m.FactorId,
                                Factor = new Factor()
                                {
                                    Nombre = m.Factor
                                },
                                TipoDonacionId = m.TipoDonacionId,
                                TipoDonacion = new TipoDonacion()
                                {
                                    Nombre = m.TipoDonacion
                                },
                                CodigoPostulante = m.CodigoPostulante,
                                Nombres = m.Nombres,
                                ApellidoPaterno = m.ApellidoPaterno,
                                ApellidoMaterno = m.ApellidoMaterno,
                                FechaNacimiento = m.FechaNacimiento,
                                Sexo = m.Sexo,
                                LugarNacimiento = m.LugarNacimiento,
                                LugarProcedencia = m.LugarProcedencia,
                                CentroTrabajo = m.CentroTrabajo,
                                EstadoCivilId = m.EstadoCivilId,
                                EstadoCivil = new EstadoCivil()
                                {
                                    Nombre = m.EstadoCivil
                                },
                                Domicilio = m.Domicilio,
                                Telefono = m.Telefono,
                                Celular = m.Celular,
                                FlagActivo = m.PostulanteFlagActivo,
                                FlagEliminado = m.FlagEliminado,
                                Ocupacion = m.Ocupacion,
                                NumeroDocumento = m.NumeroDocumento,
                                TipoDocumentoId = m.TipoDocumentoId,
                                TipoDocumento = new TipoDocumento()
                                {
                                    Nombre = m.TipoDocumento
                                }
                            },
                            Receptor = new Receptor()
                            {
                                ReceptorId = m.RReceptorId,
                                GrupoId = m.RGrupoId,
                                FactorId = m.RFactorId,
                                CodigoReceptor = m.RCodigoReceptor,
                                Nombres = m.RNombres,
                                ApellidoPaterno = m.RApellidoPaterno,
                                ApellidoMaterno = m.RApellidoMaterno,
                                FechaNacimiento = m.RFechaNacimiento,
                                TipoDocumentoId = m.RTipoDocumentoId,
                                NroDocumento = m.RNroDocumento,
                                NroHistoriaClinica = m.RNroHistoriaClinica,
                                CodigoInterno = m.RCodigoInterno,
                            }
                        }).ToList();

                        return listaFinal;
                    }
                    else
                    {
                        var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repExaClinico.Table on b.ExamenClinicoId equals c.ExamenClinicoId
                                 join d in repExaComplementario.Table on b.ExamenComplementarioId equals d.ExamenComplementarioId
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join g in repTipoDonacion.Table on b.TipoDonacionId equals g.TipoDonacionId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join h in repEstadoCivil.Table on a.EstadoCivilId equals h.EstadoCivilId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 join i in repTipoDocumento.Table on a.TipoDocumentoId equals i.TipoDocumentoId into p5
                                 from q5 in p5.DefaultIfEmpty()
                                 join j in repReceptor.Table on b.ReceptorId equals j.ReceptorId into p6
                                 from q6 in p6.DefaultIfEmpty()
                                 join K in repBSAnalisis.Table on b.BSAnalisisId equals K.BSAnalisisId into p7
                                 from q7 in p7.DefaultIfEmpty()
                                 where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                 b.FlagEliminado == false &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (mes == null || b.FechaCreacion.Month == mes) &&
                                 (dia == null || b.FechaCreacion.Day == dia) &&
                                 (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                 (estadoEvalId == null || b.EstadoEvaluacionId == estadoEvalId) && (b.EstadoEvaluacionId != 0 && b.EstadoEvaluacionId != null)
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     a.PostulanteId,
                                     a.GrupoId,
                                     Grupo = q1 == null ? "" : q1.Nombre,
                                     a.FactorId,
                                     Factor = q2 == null ? "" : q2.Nombre,
                                     a.TipoDonacionId,
                                     TipoDonacion = q3 == null ? "" : q3.Nombre,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.Sexo,
                                     a.LugarNacimiento,
                                     a.LugarProcedencia,
                                     a.CentroTrabajo,
                                     a.EstadoCivilId,
                                     EstadoCivil = q4 == null ? "" : q4.Nombre,
                                     a.Domicilio,
                                     a.Telefono,
                                     a.Celular,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     a.Ocupacion,
                                     a.NumeroDocumento,
                                     a.TipoDocumentoId,
                                     TipoDocumento = q5 == null ? "" : q5.Nombre,
                                     b.BSAnalisisId,


                                     RReceptorId = q6 == null ? 0 : q6.ReceptorId,
                                     RGrupoId = q6 == null ? null : q6.GrupoId,
                                     RFactorId = q6 == null ? null : q6.FactorId,
                                     RCodigoReceptor = q6 == null ? null : q6.CodigoReceptor,
                                     RNombres = q6 == null ? null : q6.Nombres,
                                     RApellidoPaterno = q6 == null ? null : q6.ApellidoPaterno,
                                     RApellidoMaterno = q6 == null ? null : q6.ApellidoMaterno,
                                     RFechaNacimiento = q6 == null ? null : q6.FechaNacimiento,
                                     RTipoDocumentoId = q6 == null ? null : q6.TipoDocumentoId,
                                     RNroDocumento = q6 == null ? null : q6.NroDocumento,
                                     RNroHistoriaClinica = q6 == null ? null : q6.NroHistoriaClinica,
                                     RCodigoInterno = q6 == null ? null : q6.CodigoInterno,
                                     FechaExtra = q7 == null ? default(DateTime?) : q7.FechaExtraccion,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     //b.NumeroLoteTemporal
                                 });

                        nroTotalRegistros = (from a in lista
                                             select a).Count();

                        lista = lista.Skip((page - 1) * rows).Take(rows);

                        var listaFinal = lista.ToList().Select(m => new Evaluacion()
                        {
                            EvaluacionId = m.EvaluacionId,
                            FechaCreacion = m.FechaExtra == default(DateTime?) ? m.FechaCreacion : (DateTime)m.FechaExtra,
                            EstadoEvaluacionId = m.EstadoEvaluacionId,
                            ExamenClinicoId = m.ExamenClinicoId,
                            ExamenComplementarioId = m.ExamenComplementarioId,
                            PostulanteId = m.PostulanteId,
                            FlagActivo = m.FlagActivo,
                            CodigoEvaluacion = m.CodigoEvaluacion,
                            BSAnalisisId = m.BSAnalisisId,
                            //NroLote = m.NroLote,

                            NumeroLoteDonante = m.NumeroLoteDonante,
                            NumeroLoteCandidato = m.NumeroLoteCandidato,
                            //NumeroLoteTemporal = m.NumeroLoteTemporal,
                            Postulante = new Postulante()
                            {
                                PostulanteId = m.PostulanteId,
                                GrupoId = m.GrupoId,
                                Grupo = new Grupo()
                                {
                                    Nombre = m.Grupo
                                },
                                FactorId = m.FactorId,
                                Factor = new Factor()
                                {
                                    Nombre = m.Factor
                                },
                                TipoDonacionId = m.TipoDonacionId,
                                TipoDonacion = new TipoDonacion()
                                {
                                    Nombre = m.TipoDonacion
                                },
                                CodigoPostulante = m.CodigoPostulante,
                                Nombres = m.Nombres,
                                ApellidoPaterno = m.ApellidoPaterno,
                                ApellidoMaterno = m.ApellidoMaterno,
                                FechaNacimiento = m.FechaNacimiento,
                                Sexo = m.Sexo,
                                LugarNacimiento = m.LugarNacimiento,
                                LugarProcedencia = m.LugarProcedencia,
                                CentroTrabajo = m.CentroTrabajo,
                                EstadoCivilId = m.EstadoCivilId,
                                EstadoCivil = new EstadoCivil()
                                {
                                    Nombre = m.EstadoCivil
                                },
                                Domicilio = m.Domicilio,
                                Telefono = m.Telefono,
                                Celular = m.Celular,
                                FlagActivo = m.PostulanteFlagActivo,
                                FlagEliminado = m.FlagEliminado,
                                Ocupacion = m.Ocupacion,
                                NumeroDocumento = m.NumeroDocumento,
                                TipoDocumentoId = m.TipoDocumentoId,
                                TipoDocumento = new TipoDocumento()
                                {
                                    Nombre = m.TipoDocumento
                                }
                            },
                            Receptor = new Receptor()
                            {
                                ReceptorId = m.RReceptorId,
                                GrupoId = m.RGrupoId,
                                FactorId = m.RFactorId,
                                CodigoReceptor = m.RCodigoReceptor,
                                Nombres = m.RNombres,
                                ApellidoPaterno = m.RApellidoPaterno,
                                ApellidoMaterno = m.RApellidoMaterno,
                                FechaNacimiento = m.RFechaNacimiento,
                                TipoDocumentoId = m.RTipoDocumentoId,
                                NroDocumento = m.RNroDocumento,
                                NroHistoriaClinica = m.RNroHistoriaClinica,
                                CodigoInterno = m.RCodigoInterno,
                            }
                        }).ToList();

                        return listaFinal;
                    }

                   

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarCodicionPostulante."
                          , new object[] { null });
                }
            }
        }        
        public override List<Evaluacion> ListarMuestrasEvaluadas(int? anio, int? mes, int? dia, int? tipoDonacionId, bool? bMuestra, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<BSAnalisis> repBSAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<ExamenClinico> repExaClinico = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> repExaComplementario = new EfRepositorio<ExamenComplementario>(ctx);

                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<EstadoCivil> repEstadoCivil = new EfRepositorio<EstadoCivil>(ctx);
                    IRepositorio<TipoDocumento> repTipoDocumento = new EfRepositorio<TipoDocumento>(ctx);
                                        
                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repExaClinico.Table on b.ExamenClinicoId equals c.ExamenClinicoId
                                 join d in repExaComplementario.Table on b.ExamenComplementarioId equals d.ExamenComplementarioId
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join g in repTipoDonacion.Table on b.TipoDonacionId equals g.TipoDonacionId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join h in repEstadoCivil.Table on a.EstadoCivilId equals h.EstadoCivilId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 join i in repTipoDocumento.Table on a.TipoDocumentoId equals i.TipoDocumentoId into p5
                                 from q5 in p5.DefaultIfEmpty()
                                 join j in repReceptor.Table on b.ReceptorId equals j.ReceptorId into p6
                                 from q6 in p6.DefaultIfEmpty()
                                 join k in repBSAnalisis.Table on b.BSAnalisisId equals k.BSAnalisisId
                                 where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                 b.FlagEliminado == false && k.FlagEliminado == false &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (mes == null || b.FechaCreacion.Month == mes) &&
                                 (dia == null || b.FechaCreacion.Day == dia) &&
                                 (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                 (bMuestra == null || k.TamizajeApto == bMuestra) && (k.TamizajeApto != null)
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     a.PostulanteId,
                                     a.GrupoId,
                                     Grupo = q1 == null ? "" : q1.Nombre,
                                     a.FactorId,
                                     Factor = q2 == null ? "" : q2.Nombre,
                                     a.TipoDonacionId,
                                     TipoDonacion = q3 == null ? "" : q3.Nombre,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.Sexo,
                                     a.LugarNacimiento,
                                     a.LugarProcedencia,
                                     a.CentroTrabajo,
                                     a.EstadoCivilId,
                                     EstadoCivil = q4 == null ? "" : q4.Nombre,
                                     a.Domicilio,
                                     a.Telefono,
                                     a.Celular,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     a.Ocupacion,
                                     a.NumeroDocumento,
                                     a.TipoDocumentoId,
                                     TipoDocumento = q5 == null ? "" : q5.Nombre,
                                     b.BSAnalisisId,
                                     RReceptorId = q6 == null ? 0 : q6.ReceptorId,
                                     RGrupoId = q6 == null ? null : q6.GrupoId,
                                     RFactorId = q6 == null ? null : q6.FactorId,
                                     RCodigoReceptor = q6 == null ? null : q6.CodigoReceptor,
                                     RNombres = q6 == null ? null : q6.Nombres,
                                     RApellidoPaterno = q6 == null ? null : q6.ApellidoPaterno,
                                     RApellidoMaterno = q6 == null ? null : q6.ApellidoMaterno,
                                     RFechaNacimiento = q6 == null ? null : q6.FechaNacimiento,
                                     RTipoDocumentoId = q6 == null ? null : q6.TipoDocumentoId,
                                     RNroDocumento = q6 == null ? null : q6.NroDocumento,
                                     RNroHistoriaClinica = q6 == null ? null : q6.NroHistoriaClinica,
                                     RCodigoInterno = q6 == null ? null : q6.CodigoInterno,
                                     k.TamizajeApto,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     //b.NumeroLoteTemporal
                                 });
                    
                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = lista.ToList().Select(m => new Evaluacion()
                    {
                        EvaluacionId = m.EvaluacionId,
                        FechaCreacion = m.FechaCreacion,
                        EstadoEvaluacionId = m.EstadoEvaluacionId,
                        ExamenClinicoId = m.ExamenClinicoId,
                        ExamenComplementarioId = m.ExamenComplementarioId,
                        PostulanteId = m.PostulanteId,
                        FlagActivo = m.FlagActivo,
                        CodigoEvaluacion = m.CodigoEvaluacion,
                        BSAnalisisId = m.BSAnalisisId,
                        //NroLote = m.NroLote,
                        TamizajeApto = m.TamizajeApto,
                        NumeroLoteDonante = m.NumeroLoteDonante,
                        NumeroLoteCandidato = m.NumeroLoteCandidato,
                        //NumeroLoteTemporal = m.NumeroLoteTemporal,
                        Postulante = new Postulante()
                        {
                            PostulanteId = m.PostulanteId,
                            GrupoId = m.GrupoId,
                            Grupo = new Grupo()
                            {
                                Nombre = m.Grupo
                            },
                            FactorId = m.FactorId,
                            Factor = new Factor()
                            {
                                Nombre = m.Factor
                            },
                            TipoDonacionId = m.TipoDonacionId,
                            TipoDonacion = new TipoDonacion()
                            {
                                Nombre = m.TipoDonacion
                            },
                            CodigoPostulante = m.CodigoPostulante,
                            Nombres = m.Nombres,
                            ApellidoPaterno = m.ApellidoPaterno,
                            ApellidoMaterno = m.ApellidoMaterno,
                            FechaNacimiento = m.FechaNacimiento,
                            Sexo = m.Sexo,
                            LugarNacimiento = m.LugarNacimiento,
                            LugarProcedencia = m.LugarProcedencia,
                            CentroTrabajo = m.CentroTrabajo,
                            EstadoCivilId = m.EstadoCivilId,
                            EstadoCivil = new EstadoCivil()
                            {
                                Nombre = m.EstadoCivil
                            },
                            Domicilio = m.Domicilio,
                            Telefono = m.Telefono,
                            Celular = m.Celular,
                            FlagActivo = m.PostulanteFlagActivo,
                            FlagEliminado = m.FlagEliminado,
                            Ocupacion = m.Ocupacion,
                            NumeroDocumento = m.NumeroDocumento,
                            TipoDocumentoId = m.TipoDocumentoId,
                            TipoDocumento = new TipoDocumento()
                            {
                                Nombre = m.TipoDocumento
                            }
                        },
                        Receptor = new Receptor()
                        {
                            ReceptorId = m.RReceptorId,
                            GrupoId = m.RGrupoId,
                            FactorId = m.RFactorId,
                            CodigoReceptor = m.RCodigoReceptor,
                            Nombres = m.RNombres,
                            ApellidoPaterno = m.RApellidoPaterno,
                            ApellidoMaterno = m.RApellidoMaterno,
                            FechaNacimiento = m.RFechaNacimiento,
                            TipoDocumentoId = m.RTipoDocumentoId,
                            NroDocumento = m.RNroDocumento,
                            NroHistoriaClinica = m.RNroHistoriaClinica,
                            CodigoInterno = m.RCodigoInterno,
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarMuestrasEvaluadas."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarHistoricoDonacion(int id, int page, int rows, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    
                    

                    var lista = (from a in repEvaluacion.Table
                                 join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join c in repReceptor.Table on a.ReceptorId equals c.ReceptorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join postulante in repPostulante.Table on a.PostulanteId equals postulante.PostulanteId into postulantes
                                 from postulante in postulantes.DefaultIfEmpty()
                                 orderby a.FechaCreacion descending                                 
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       a.PostulanteId == id 
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     a.EvaluacionId,
                                     a.CodigoEvaluacion,
                                     a.NumeroLoteDonante,
                                     a.NumeroLoteCandidato,
                                     //a.NumeroLoteTemporal,
                                     a.PostulanteId,
                                     a.ReceptorId,
                                     a.EstadoEvaluacionId,
                                     a.FechaCreacion,
                                     q1.TamizajeApto,
                                     q1.FechaExtraccion,
                                     q2.Nombres,
                                     q2.ApellidoPaterno,
                                     q2.ApellidoMaterno,
                                     NumeroDocumentoPostulante = postulante == null ? "" : postulante.NumeroDocumento
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Evaluacion()
                                      {
                                          EvaluacionId = a.EvaluacionId,
                                          NumeroLoteCandidato = a.NumeroLoteCandidato,
                                          NumeroLoteDonante = a.NumeroLoteDonante,
                                          //NumeroLoteTemporal = a.NumeroLoteTemporal,
                                          TamizajeApto = a.TamizajeApto,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          FechaCreacion = a.FechaCreacion,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisis = new BSAnalisis { FechaExtraccion = a.FechaExtraccion },
                                          Receptor = new Receptor { Nombres = a.Nombres,
                                                                    ApellidoPaterno = a.ApellidoPaterno,
                                                                    ApellidoMaterno = a.ApellidoMaterno},
                                          Postulante = new Postulante { NumeroDocumento = a.NumeroDocumentoPostulante }
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarHistoricoDonacion."
                          , new object[] { null });
                }
            }
        }
        public override List<ListaEvaluacionHistorico> ListarHistoricoDonacionDet(int tipoDocId, string nroDoc, int page, int rows, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { tipoDocId, nroDoc };

                    var data = ctx.Database.SqlQuery<ListaEvaluacionHistorico>("[sp_EvaluacionHistoricoDet] {0}, {1}", parameters).ToList();

                    nroTotalRegistros = data.Count();

                    return data;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarHistoricoDonacion."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarUnidadesAptas(int? anio, int? mes, int? dia, int? tipoDonacionId, bool? bPrimeraDonacion, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<BSAnalisis> repBSAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<ExamenClinico> repExaClinico = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> repExaComplementario = new EfRepositorio<ExamenComplementario>(ctx);

                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<EstadoCivil> repEstadoCivil = new EfRepositorio<EstadoCivil>(ctx);
                    IRepositorio<TipoDocumento> repTipoDocumento = new EfRepositorio<TipoDocumento>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repExaClinico.Table on b.ExamenClinicoId equals c.ExamenClinicoId
                                 join d in repExaComplementario.Table on b.ExamenComplementarioId equals d.ExamenComplementarioId
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join g in repTipoDonacion.Table on b.TipoDonacionId equals g.TipoDonacionId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join h in repEstadoCivil.Table on a.EstadoCivilId equals h.EstadoCivilId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 join i in repTipoDocumento.Table on a.TipoDocumentoId equals i.TipoDocumentoId into p5
                                 from q5 in p5.DefaultIfEmpty()
                                 join j in repReceptor.Table on b.ReceptorId equals j.ReceptorId into p6
                                 from q6 in p6.DefaultIfEmpty()
                                 join k in repBSAnalisis.Table on b.BSAnalisisId equals k.BSAnalisisId
                                 where b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                 b.FlagEliminado == false && k.FlagEliminado == false &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (mes == null || b.FechaCreacion.Month == mes) &&
                                 (dia == null || b.FechaCreacion.Day == dia) &&
                                 (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                 (bPrimeraDonacion == null || b.PrimeraDonacion == bPrimeraDonacion) 
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     a.PostulanteId,
                                     a.GrupoId,
                                     Grupo = q1 == null ? "" : q1.Nombre,
                                     a.FactorId,
                                     Factor = q2 == null ? "" : q2.Nombre,
                                     a.TipoDonacionId,
                                     TipoDonacion = q3 == null ? "" : q3.Nombre,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.Sexo,
                                     a.LugarNacimiento,
                                     a.LugarProcedencia,
                                     a.CentroTrabajo,
                                     a.EstadoCivilId,
                                     EstadoCivil = q4 == null ? "" : q4.Nombre,
                                     a.Domicilio,
                                     a.Telefono,
                                     a.Celular,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     a.Ocupacion,
                                     a.NumeroDocumento,
                                     a.TipoDocumentoId,
                                     TipoDocumento = q5 == null ? "" : q5.Nombre,
                                     b.BSAnalisisId,
                                     RReceptorId = q6 == null ? 0 : q6.ReceptorId,
                                     RGrupoId = q6 == null ? null : q6.GrupoId,
                                     RFactorId = q6 == null ? null : q6.FactorId,
                                     RCodigoReceptor = q6 == null ? null : q6.CodigoReceptor,
                                     RNombres = q6 == null ? null : q6.Nombres,
                                     RApellidoPaterno = q6 == null ? null : q6.ApellidoPaterno,
                                     RApellidoMaterno = q6 == null ? null : q6.ApellidoMaterno,
                                     RFechaNacimiento = q6 == null ? null : q6.FechaNacimiento,
                                     RTipoDocumentoId = q6 == null ? null : q6.TipoDocumentoId,
                                     RNroDocumento = q6 == null ? null : q6.NroDocumento,
                                     RNroHistoriaClinica = q6 == null ? null : q6.NroHistoriaClinica,
                                     RCodigoInterno = q6 == null ? null : q6.CodigoInterno,
                                     k.TamizajeApto,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     //b.NumeroLoteTemporal,
                                     b.PrimeraDonacion
                                 });

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = lista.ToList().Select(m => new Evaluacion()
                    {
                        EvaluacionId = m.EvaluacionId,
                        FechaCreacion = m.FechaCreacion,
                        EstadoEvaluacionId = m.EstadoEvaluacionId,
                        ExamenClinicoId = m.ExamenClinicoId,
                        ExamenComplementarioId = m.ExamenComplementarioId,
                        PostulanteId = m.PostulanteId,
                        FlagActivo = m.FlagActivo,
                        CodigoEvaluacion = m.CodigoEvaluacion,
                        BSAnalisisId = m.BSAnalisisId,
                        //NroLote = m.NroLote,
                        TamizajeApto = m.TamizajeApto,
                        NumeroLoteDonante = m.NumeroLoteDonante,
                        NumeroLoteCandidato = m.NumeroLoteCandidato,
                        //NumeroLoteTemporal = m.NumeroLoteTemporal,
                        PrimeraDonacion = m.PrimeraDonacion,
                        Postulante = new Postulante()
                        {
                            PostulanteId = m.PostulanteId,
                            GrupoId = m.GrupoId,
                            Grupo = new Grupo()
                            {
                                Nombre = m.Grupo
                            },
                            FactorId = m.FactorId,
                            Factor = new Factor()
                            {
                                Nombre = m.Factor
                            },
                            TipoDonacionId = m.TipoDonacionId,
                            TipoDonacion = new TipoDonacion()
                            {
                                Nombre = m.TipoDonacion
                            },
                            CodigoPostulante = m.CodigoPostulante,
                            Nombres = m.Nombres,
                            ApellidoPaterno = m.ApellidoPaterno,
                            ApellidoMaterno = m.ApellidoMaterno,
                            FechaNacimiento = m.FechaNacimiento,
                            Sexo = m.Sexo,
                            LugarNacimiento = m.LugarNacimiento,
                            LugarProcedencia = m.LugarProcedencia,
                            CentroTrabajo = m.CentroTrabajo,
                            EstadoCivilId = m.EstadoCivilId,
                            EstadoCivil = new EstadoCivil()
                            {
                                Nombre = m.EstadoCivil
                            },
                            Domicilio = m.Domicilio,
                            Telefono = m.Telefono,
                            Celular = m.Celular,
                            FlagActivo = m.PostulanteFlagActivo,
                            FlagEliminado = m.FlagEliminado,
                            Ocupacion = m.Ocupacion,
                            NumeroDocumento = m.NumeroDocumento,
                            TipoDocumentoId = m.TipoDocumentoId,
                            TipoDocumento = new TipoDocumento()
                            {
                                Nombre = m.TipoDocumento
                            }
                        },
                        Receptor = new Receptor()
                        {
                            ReceptorId = m.RReceptorId,
                            GrupoId = m.RGrupoId,
                            FactorId = m.RFactorId,
                            CodigoReceptor = m.RCodigoReceptor,
                            Nombres = m.RNombres,
                            ApellidoPaterno = m.RApellidoPaterno,
                            ApellidoMaterno = m.RApellidoMaterno,
                            FechaNacimiento = m.RFechaNacimiento,
                            TipoDocumentoId = m.RTipoDocumentoId,
                            NroDocumento = m.RNroDocumento,
                            NroHistoriaClinica = m.RNroHistoriaClinica,
                            CodigoInterno = m.RCodigoInterno,
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarUnidadesActas."
                          , new object[] { null });
                }
            }
        }
        public override List<ReportePostulantesxEdad> ReporteCodicionPostulante(int? anio, int? mes, int? dia)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    if (anio == null && mes == null)
                    {
                        anio = DateTime.Now.Year;
                        mes = DateTime.Now.Month;
                    }

                    object[] parameters = { anio, mes, dia };

                    var postEdad = ctx.Database.SqlQuery<ReportePostulantesxEdad>("[sp_ReportePostulantexEdad] {0}, {1}, {2}", parameters).ToList();

                    return postEdad;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ReporteCodicionPostulante."
                          , new object[] { null });
                }
            }
        }
        public override ReporteEstadisticaPronH ReporteEstadisticaPronH(int? anio, int? mes, int? dia)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    anio = anio ?? DateTime.Now.Year;

                    // Los procedimientos existentes interpretan @Day = 0 como "todos los días".
                    // Enviar NULL en este parámetro hacía que DAY(Fecha) = NULL no encontrara filas.
                    var diaConsulta = dia ?? 0;

                    // Cuando no se selecciona un mes, se consulta cada mes y se consolida el resultado.
                    // Así se conserva la lógica oficial de los procedimientos sin modificar la base de datos.
                    if (!mes.HasValue)
                    {
                        var anual = CrearReportePronH("Todo el año " + anio.Value);
                        for (var mesAnual = 1; mesAnual <= 12; mesAnual++)
                        {
                            var reporteMensual = ObtenerReportePronHMensual(ctx, anio.Value, mesAnual, diaConsulta);
                            AcumularReportePronH(anual, reporteMensual);
                        }
                        anual.TendenciaMensual = ObtenerTendenciaOperativaAnual(ctx, anio.Value);
                        anual.ResumenProceso = CrearResumenProceso(anual.TendenciaMensual);
                        return anual;
                    }

                    var reporte = ObtenerReportePronHMensual(ctx, anio.Value, mes.Value, diaConsulta);
                    var desde = new DateTime(anio.Value, mes.Value, dia ?? 1);
                    var hasta = dia.HasValue ? desde.AddDays(1) : desde.AddMonths(1);
                    reporte.ResumenProceso = ObtenerResumenProcesoOperativo(ctx, desde, hasta);
                    return reporte;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ReportePronHDonacionSangre."
                          , new object[] { null });
                }
            }
        }

        public override List<ReporteTendenciaPronH> ObtenerTendenciaPronahebas(int anio, int? mes, int? dia)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    if (!mes.HasValue)
                    {
                        return ObtenerTendenciaOperativaAnual(ctx, anio);
                    }

                    if (dia.HasValue)
                    {
                        var desde = new DateTime(anio, mes.Value, dia.Value);
                        var resumen = ObtenerResumenProcesoOperativo(ctx, desde, desde.AddDays(1));
                        return new List<ReporteTendenciaPronH>
                        {
                            new ReporteTendenciaPronH
                            {
                                Orden = 1,
                                Etiqueta = "Día " + dia.Value.ToString("00"),
                                Detalle = "Corte diario",
                                PostulantesEvaluados = resumen.PostulantesEvaluados,
                                DonacionesCompletas = resumen.DonacionesCompletas
                            }
                        };
                    }

                    return ObtenerTendenciaOperativaSemanal(ctx, anio, mes.Value);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerTendenciaPronahebas."
                          , new object[] { null });
                }
            }
        }

        private List<ReporteTendenciaPronH> ObtenerTendenciaOperativaAnual(ModelBD ctx, int anio)
        {
            var desde = new DateTime(anio, 1, 1);
            var hasta = desde.AddYears(1);
            var postulantes = ObtenerConteoOperativo(ctx, desde, hasta, true, false).ToDictionary(x => x.Orden, x => x.Total);
            var donaciones = ObtenerConteoOperativo(ctx, desde, hasta, true, true).ToDictionary(x => x.Orden, x => x.Total);
            var tendencia = new List<ReporteTendenciaPronH>();

            for (var mes = 1; mes <= 12; mes++)
            {
                tendencia.Add(new ReporteTendenciaPronH
                {
                    Orden = mes,
                    Etiqueta = mes.ToString(),
                    Detalle = "Todos los días del mes",
                    PostulantesEvaluados = postulantes.ContainsKey(mes) ? postulantes[mes] : 0,
                    DonacionesCompletas = donaciones.ContainsKey(mes) ? donaciones[mes] : 0
                });
            }
            return tendencia;
        }

        private List<ReporteTendenciaPronH> ObtenerTendenciaOperativaSemanal(ModelBD ctx, int anio, int mes)
        {
            var desde = new DateTime(anio, mes, 1);
            var hasta = desde.AddMonths(1);
            var postulantes = ObtenerConteoOperativo(ctx, desde, hasta, false, false).ToDictionary(x => x.Orden, x => x.Total);
            var donaciones = ObtenerConteoOperativo(ctx, desde, hasta, false, true).ToDictionary(x => x.Orden, x => x.Total);
            var tendencia = new List<ReporteTendenciaPronH>();
            var diasMes = DateTime.DaysInMonth(anio, mes);
            var semana = 1;

            for (var inicio = 1; inicio <= diasMes; inicio += 7)
            {
                var fin = Math.Min(inicio + 6, diasMes);
                tendencia.Add(new ReporteTendenciaPronH
                {
                    Orden = semana,
                    Etiqueta = "Semana " + semana,
                    Detalle = inicio.ToString("00") + " - " + fin.ToString("00"),
                    PostulantesEvaluados = Enumerable.Range(inicio, fin - inicio + 1).Sum(dia => postulantes.ContainsKey(dia) ? postulantes[dia] : 0),
                    DonacionesCompletas = Enumerable.Range(inicio, fin - inicio + 1).Sum(dia => donaciones.ContainsKey(dia) ? donaciones[dia] : 0)
                });
                semana++;
            }
            return tendencia;
        }

        private ReporteResumenProcesoPronH ObtenerResumenProcesoOperativo(ModelBD ctx, DateTime desde, DateTime hasta)
        {
            return new ReporteResumenProcesoPronH
            {
                PostulantesEvaluados = ObtenerConteoOperativo(ctx, desde, hasta, false, false).Sum(x => x.Total),
                DonacionesCompletas = ObtenerConteoOperativo(ctx, desde, hasta, false, true).Sum(x => x.Total)
            };
        }

        private List<ConteoProcesoPronH> ObtenerConteoOperativo(ModelBD ctx, DateTime desde, DateTime hasta, bool agruparPorMes, bool donaciones)
        {
            var agrupacion = agruparPorMes ? "MONTH(" : "DAY(";
            var fecha = donaciones ? "FechaExtraccion" : "FechaCreacion";
            var tabla = donaciones ? "BSAnalisis" : "Evaluacion";
            var filtro = donaciones
                ? "EvaluacionId IS NOT NULL AND FechaExtraccion IS NOT NULL"
                : "PostulanteId IS NOT NULL AND InstitucionId IS NULL";
            var conteo = donaciones ? "COUNT(DISTINCT EvaluacionId)" : "COUNT(1)";
            var sql = string.Format(@"SELECT {0}{1}) AS Orden, {2} AS Total
                                      FROM {3}
                                      WHERE FlagActivo = 1 AND FlagEliminado = 0
                                        AND {4}
                                        AND {1} >= {{0}} AND {1} < {{1}}
                                      GROUP BY {0}{1})", agrupacion, fecha, conteo, tabla, filtro);
            return ctx.Database.SqlQuery<ConteoProcesoPronH>(sql, desde, hasta).ToList();
        }

        private ReporteResumenProcesoPronH CrearResumenProceso(IEnumerable<ReporteTendenciaPronH> tendencia)
        {
            return new ReporteResumenProcesoPronH
            {
                PostulantesEvaluados = tendencia.Sum(x => x.PostulantesEvaluados),
                DonacionesCompletas = tendencia.Sum(x => x.DonacionesCompletas)
            };
        }

        public sealed class ConteoProcesoPronH
        {
            public int Orden { get; set; }
            public int Total { get; set; }
        }

        private ReporteEstadisticaPronH ObtenerReportePronHMensual(ModelBD ctx, int anio, int mes, int dia)
        {
            object[] parameters = { anio, mes, dia };
            var reporte = CrearReportePronH("01/" + mes.ToString().PadLeft(2, '0') + "/" + anio);

            reporte.ReporteCuadro_I = ctx.Database.SqlQuery<ReporteCuadro_I>("[sp_ReporteCuadro_I_Donacion] {0}, {1}, {2}", parameters).ToList();
            reporte.ReporteCuadro_II = ctx.Database.SqlQuery<ReporteCuadro_II>("[sp_ReporteCuadro_II_TotalDonantes] {0}, {1}, {2}", parameters).ToList().FirstOrDefault() ?? new ReporteCuadro_II();
            reporte.ReporteCuadro_III = ctx.Database.SqlQuery<ReporteCuadro_III>("[sp_ReporteCuadro_III_Excluidos] {0}, {1}, {2}", parameters).ToList().FirstOrDefault() ?? new ReporteCuadro_III();
            reporte.ReporteCuadro_IV = ctx.Database.SqlQuery<ReporteCuadro_IV>("[sp_ReporteCuadro_IV_Genero] {0}, {1}, {2}", parameters).ToList().FirstOrDefault() ?? new ReporteCuadro_IV();
            reporte.ReporteCuadro_V = ctx.Database.SqlQuery<ReporteCuadro_V>("[sp_ReporteCuadro_V_DonacionEdad] {0}, {1}, {2}", parameters).ToList().FirstOrDefault() ?? new ReporteCuadro_V();
            reporte.ReporteCuadro_VI = ctx.Database.SqlQuery<ReporteCuadro_VI>("[sp_ReporteCuadro_VI_DonacionST] {0}, {1}, {2}", parameters).ToList().FirstOrDefault() ?? new ReporteCuadro_VI();
            reporte.ReporteCuadro_VII = ctx.Database.SqlQuery<ReporteCuadro_VII>("[sp_ReporteCuadro_VII_DonacionAFE] {0}, {1}, {2}", parameters).ToList().FirstOrDefault() ?? new ReporteCuadro_VII();
            reporte.ReporteCuadro_VIII = ctx.Database.SqlQuery<ReporteCuadro_VIII>("[sp_ReporteCuadro_VIII_IX_Tamizaje] {0}, {1}, {2}", parameters).ToList();
            reporte.ReporteCuadro_XI = ctx.Database.SqlQuery<ReporteCuadro_XI>("[sp_ReporteCuadro_XI_ProduccionHemo] {0}, {1}, {2}", parameters).ToList().FirstOrDefault() ?? new ReporteCuadro_XI();
            reporte.ReporteCuadro_XII = ctx.Database.SqlQuery<ReporteCuadro_XII>("[sp_ReporteCuadro_XII_XIII_UsoHemo] {0}, {1}, {2}", parameters).ToList();
            reporte.ReporteCuadro_XIV = ctx.Database.SqlQuery<ReporteCuadro_XIV>("[sp_ReporteCuadro_XIV_TransferInst] {0}, {1}, {2}", parameters).ToList();

            return reporte;
        }

        private ReporteEstadisticaPronH CrearReportePronH(string fechaProceso)
        {
            return new ReporteEstadisticaPronH
            {
                FechaProceso = fechaProceso,
                ReporteCuadro_I = new List<ReporteCuadro_I>(),
                ReporteCuadro_II = new ReporteCuadro_II(),
                ReporteCuadro_III = new ReporteCuadro_III(),
                ReporteCuadro_IV = new ReporteCuadro_IV(),
                ReporteCuadro_V = new ReporteCuadro_V(),
                ReporteCuadro_VI = new ReporteCuadro_VI(),
                ReporteCuadro_VII = new ReporteCuadro_VII(),
                ReporteCuadro_VIII = new List<ReporteCuadro_VIII>(),
                ReporteCuadro_XI = new ReporteCuadro_XI(),
                ReporteCuadro_XII = new List<ReporteCuadro_XII>(),
                ReporteCuadro_XIV = new List<ReporteCuadro_XIV>(),
                TendenciaMensual = new List<ReporteTendenciaPronH>(),
                ResumenProceso = new ReporteResumenProcesoPronH()
            };
        }

        private void AcumularReportePronH(ReporteEstadisticaPronH acumulado, ReporteEstadisticaPronH mensual)
        {
            foreach (var fila in mensual.ReporteCuadro_I)
            {
                var destino = acumulado.ReporteCuadro_I.FirstOrDefault(x => x.CuadroId == fila.CuadroId);
                if (destino == null)
                {
                    acumulado.ReporteCuadro_I.Add(new ReporteCuadro_I
                    {
                        CuadroId = fila.CuadroId,
                        Descripcion = fila.Descripcion,
                        FilaTotal = fila.FilaTotal,
                        PExcluidos = fila.PExcluidos,
                        PDiferidos = fila.PDiferidos,
                        DIncompleta = fila.DIncompleta,
                        DCompleta = fila.DCompleta,
                        PTotales = fila.PTotales
                    });
                }
                else
                {
                    destino.PExcluidos += fila.PExcluidos;
                    destino.PDiferidos += fila.PDiferidos;
                    destino.DIncompleta += fila.DIncompleta;
                    destino.DCompleta += fila.DCompleta;
                    destino.PTotales += fila.PTotales;
                }
            }

            acumulado.ReporteCuadro_II.Voluntaria += mensual.ReporteCuadro_II.Voluntaria;
            acumulado.ReporteCuadro_II.Reposicion += mensual.ReporteCuadro_II.Reposicion;
            acumulado.ReporteCuadro_II.Remunerado += mensual.ReporteCuadro_II.Remunerado;
            acumulado.ReporteCuadro_II.Total += mensual.ReporteCuadro_II.Total;

            acumulado.ReporteCuadro_III.PesoBajo += mensual.ReporteCuadro_III.PesoBajo;
            acumulado.ReporteCuadro_III.HemoBaja += mensual.ReporteCuadro_III.HemoBaja;
            acumulado.ReporteCuadro_III.AfeccMedica += mensual.ReporteCuadro_III.AfeccMedica;
            acumulado.ReporteCuadro_III.AltoRiesgo += mensual.ReporteCuadro_III.AltoRiesgo;
            acumulado.ReporteCuadro_III.HistViajes += mensual.ReporteCuadro_III.HistViajes;
            acumulado.ReporteCuadro_III.Otros += mensual.ReporteCuadro_III.Otros;
            acumulado.ReporteCuadro_III.Total += mensual.ReporteCuadro_III.Total;

            acumulado.ReporteCuadro_IV.Hombres += mensual.ReporteCuadro_IV.Hombres;
            acumulado.ReporteCuadro_IV.Mujeres += mensual.ReporteCuadro_IV.Mujeres;
            acumulado.ReporteCuadro_IV.Total += mensual.ReporteCuadro_IV.Total;

            acumulado.ReporteCuadro_V.EdadMenor18 += mensual.ReporteCuadro_V.EdadMenor18;
            acumulado.ReporteCuadro_V.EdadEntre18y24 += mensual.ReporteCuadro_V.EdadEntre18y24;
            acumulado.ReporteCuadro_V.EdadEntre25y44 += mensual.ReporteCuadro_V.EdadEntre25y44;
            acumulado.ReporteCuadro_V.EdadEntre45y64 += mensual.ReporteCuadro_V.EdadEntre45y64;
            acumulado.ReporteCuadro_V.EdadMayor65 += mensual.ReporteCuadro_V.EdadMayor65;

            acumulado.ReporteCuadro_VI.VoluntariaPriDon += mensual.ReporteCuadro_VI.VoluntariaPriDon;
            acumulado.ReporteCuadro_VI.VoluntariaRep += mensual.ReporteCuadro_VI.VoluntariaRep;
            acumulado.ReporteCuadro_VI.Reposicion += mensual.ReporteCuadro_VI.Reposicion;
            acumulado.ReporteCuadro_VI.Remunerado += mensual.ReporteCuadro_VI.Remunerado;
            acumulado.ReporteCuadro_VI.Total += mensual.ReporteCuadro_VI.Total;

            acumulado.ReporteCuadro_VII.VoluntariaPriDon += mensual.ReporteCuadro_VII.VoluntariaPriDon;
            acumulado.ReporteCuadro_VII.VoluntariaRep += mensual.ReporteCuadro_VII.VoluntariaRep;
            acumulado.ReporteCuadro_VII.Reposicion += mensual.ReporteCuadro_VII.Reposicion;
            acumulado.ReporteCuadro_VII.Remunerado += mensual.ReporteCuadro_VII.Remunerado;
            acumulado.ReporteCuadro_VII.Total += mensual.ReporteCuadro_VII.Total;

            AcumularCuadroVIII(acumulado.ReporteCuadro_VIII, mensual.ReporteCuadro_VIII);
            acumulado.ReporteCuadro_XI.UnidColectadas += mensual.ReporteCuadro_XI.UnidColectadas;
            acumulado.ReporteCuadro_XI.NOAptas += mensual.ReporteCuadro_XI.NOAptas;
            acumulado.ReporteCuadro_XI.NOFracc += mensual.ReporteCuadro_XI.NOFracc;
            acumulado.ReporteCuadro_XI.Fraccionadas += mensual.ReporteCuadro_XI.Fraccionadas;
            acumulado.ReporteCuadro_XI.GlobulosRojos += mensual.ReporteCuadro_XI.GlobulosRojos;
            acumulado.ReporteCuadro_XI.PlasmaFresco += mensual.ReporteCuadro_XI.PlasmaFresco;
            acumulado.ReporteCuadro_XI.CrioPrecipitado += mensual.ReporteCuadro_XI.CrioPrecipitado;
            acumulado.ReporteCuadro_XI.Plaquetas += mensual.ReporteCuadro_XI.Plaquetas;
            acumulado.ReporteCuadro_XI.PlaquetaAferesis += mensual.ReporteCuadro_XI.PlaquetaAferesis;
            acumulado.ReporteCuadro_XI.GlobRojAferesis += mensual.ReporteCuadro_XI.GlobRojAferesis;
            acumulado.ReporteCuadro_XI.PlasmaAferesis += mensual.ReporteCuadro_XI.PlasmaAferesis;
            acumulado.ReporteCuadro_XI.TotalHemo += mensual.ReporteCuadro_XI.TotalHemo;

            AcumularCuadroXII(acumulado.ReporteCuadro_XII, mensual.ReporteCuadro_XII);
            AcumularCuadroXIV(acumulado.ReporteCuadro_XIV, mensual.ReporteCuadro_XIV);
        }

        private void AcumularCuadroVIII(List<ReporteCuadro_VIII> acumulado, List<ReporteCuadro_VIII> mensual)
        {
            for (var i = 0; i < mensual.Count; i++)
            {
                while (acumulado.Count <= i) acumulado.Add(new ReporteCuadro_VIII());
                var destino = acumulado[i];
                var fila = mensual[i];
                destino.VIHTAMI += fila.VIHTAMI; destino.VIHREAC += fila.VIHREAC; destino.VIHGRIS += fila.VIHGRIS;
                destino.HBSAGTAMI += fila.HBSAGTAMI; destino.HBSAGREAC += fila.HBSAGREAC; destino.HBSAGGRIS += fila.HBSAGGRIS;
                destino.HEPCTAMI += fila.HEPCTAMI; destino.HEPCREAC += fila.HEPCREAC; destino.HEPCGRIS += fila.HEPCGRIS;
                destino.ANTIHBCTAMI += fila.ANTIHBCTAMI; destino.ANTIHBCREAC += fila.ANTIHBCREAC; destino.ANTIHBCGRIS += fila.ANTIHBCGRIS;
                destino.HTLVTAMI += fila.HTLVTAMI; destino.HTLVREAC += fila.HTLVREAC; destino.HTLVGRIS += fila.HTLVGRIS;
                destino.SIFTAMI += fila.SIFTAMI; destino.SIFREAC += fila.SIFREAC; destino.SIFGRIS += fila.SIFGRIS;
                destino.CHAGASTAMI += fila.CHAGASTAMI; destino.CHAGASREAC += fila.CHAGASREAC; destino.CHAGASGRIS += fila.CHAGASGRIS;
                destino.OTROSTAMI += fila.OTROSTAMI; destino.OTROSREAC += fila.OTROSREAC; destino.OTROSGRIS += fila.OTROSGRIS;
                destino.UNIDNOREAC += fila.UNIDNOREAC; destino.UNIDREAC += fila.UNIDREAC; destino.FilaTotal = destino.FilaTotal || fila.FilaTotal;
            }
        }

        private void AcumularCuadroXII(List<ReporteCuadro_XII> acumulado, List<ReporteCuadro_XII> mensual)
        {
            for (var i = 0; i < mensual.Count; i++)
            {
                while (acumulado.Count <= i) acumulado.Add(new ReporteCuadro_XII());
                var destino = acumulado[i];
                var fila = mensual[i];
                destino.NroPaciente += fila.NroPaciente; destino.SangreTotal += fila.SangreTotal; destino.GR += fila.GR;
                destino.PLASMA += fila.PLASMA; destino.CRIO += fila.CRIO; destino.PLQ += fila.PLQ; destino.AFEPLQ += fila.AFEPLQ; destino.AFEGR += fila.AFEGR; destino.Total += fila.Total;
                destino.FilaTotal = destino.FilaTotal || fila.FilaTotal;
            }
        }

        private void AcumularCuadroXIV(List<ReporteCuadro_XIV> acumulado, List<ReporteCuadro_XIV> mensual)
        {
            for (var i = 0; i < mensual.Count; i++)
            {
                while (acumulado.Count <= i) acumulado.Add(new ReporteCuadro_XIV());
                var destino = acumulado[i];
                var fila = mensual[i];
                destino.SangreTotal += fila.SangreTotal; destino.GR += fila.GR; destino.PLASMA += fila.PLASMA; destino.CRIO += fila.CRIO;
                destino.PLQ += fila.PLQ; destino.AFEPLQ += fila.AFEPLQ; destino.AFEGR += fila.AFEGR; destino.Total += fila.Total;
            }
        }
        public override List<ListaParentesco> ListarTipoParentesco()
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    var data = ctx.Database.SqlQuery<ListaParentesco>("[sp_ParentescoListaCmb]").ToList();

                    return data;


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:ListarTipoParentesco."
                          , new object[] { null });
                }
            }
        }
    }
}
