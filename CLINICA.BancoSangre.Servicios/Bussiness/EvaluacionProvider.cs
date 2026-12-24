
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
    public class EvaluacionProvider : EvaluacionSvc
    {
        public override void ActualizarTipoEvaluacion(int evaluacionId, string usuarioActual, int? tipoEvaluacionId, DateTime? fechaTipoEvaluacion, string numeroLoteCandidato, string numeroLoteDonante, bool cambioLote)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var analisis = new BSAnalisis()
                    {
                        FechaCreacion = DateTime.Now,
                        CreadoPor = usuarioActual,
                        FlagActivo = true,
                        FlagEliminado = false
                    };
                    var evaluacion = (from a in ctx.Set<Evaluacion>()
                                      where a.EvaluacionId == evaluacionId
                                      select a).FirstOrDefault();

                    evaluacion.FechaModificacion = DateTime.Now;
                    evaluacion.ModificadoPor = usuarioActual;
                    evaluacion.TipoEvaluacionId = tipoEvaluacionId;
                    evaluacion.FechaNumeroLoteCandidato = fechaTipoEvaluacion;
                    evaluacion.NumeroLoteCandidato = numeroLoteCandidato;
                    evaluacion.NumeroLoteDonante = numeroLoteDonante;
                    if (tipoEvaluacionId == (int)TipoEvaluacion.Donante)
                    {
                        evaluacion.MostrarExtraccion = true;
                        evaluacion.MostrarTamizaje = false;
                    }
                    else
                    {
                        evaluacion.MostrarExtraccion = false;
                        evaluacion.MostrarTamizaje = true;

                        evaluacion.BSAnalisis = analisis;

                        //if (cambioLote)
                        if(tipoEvaluacionId == (int)TipoEvaluacion.Candidato)
                        {
                            var nroLoteBolsa = DateTime.Now.ToString("yy") + DateTime.Now.ToString("MM").PadLeft(2, '0') +
                                               numeroLoteCandidato.PadLeft(7, '0'); // evaluacion.NroLoteBolsa;
                            evaluacion.NroLoteBolsa = nroLoteBolsa;
                        }
                    }

                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ActualizarTipoEvaluacion."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarTipoEvaluacionEGB(int evaluacionId, string usuarioActual, int? tipoEvaluacionId, DateTime? fechaTipoEvaluacion, string numeroLoteCandidato, string numeroLoteDonante, bool cambioLote)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var analisis = new BSAnalisis()
                    {
                        FechaCreacion = DateTime.Now,
                        CreadoPor = usuarioActual,
                        FlagActivo = true,
                        FlagEliminado = false
                    };
                    var evaluacion = (from a in ctx.Set<Evaluacion>()
                                      where a.EvaluacionId == evaluacionId
                                      select a).FirstOrDefault();

                    evaluacion.FechaModificacion = DateTime.Now;
                    evaluacion.ModificadoPor = usuarioActual;
                    evaluacion.TipoEvaluacionId = tipoEvaluacionId;
                    evaluacion.FechaNumeroLoteCandidato = fechaTipoEvaluacion;
                    evaluacion.NumeroLoteCandidato = numeroLoteCandidato;
                    evaluacion.NumeroLoteDonante = numeroLoteDonante;
                    if (tipoEvaluacionId == (int)TipoEvaluacion.Donante)
                    {
                        evaluacion.MostrarExtraccion = true;
                        evaluacion.MostrarTamizaje = false;

                        //if (cambioLote)
                        //{
                        var nroLoteBolsa = evaluacion.NroLoteBolsa;
                        nroLoteBolsa = nroLoteBolsa.Substring(0, 4) + numeroLoteDonante.PadLeft(7, '0');
                        evaluacion.NroLoteBolsa = nroLoteBolsa;
                        //}
                    }
                    else
                    {
                        evaluacion.MostrarExtraccion = false;
                        evaluacion.MostrarTamizaje = true;

                        evaluacion.BSAnalisis = analisis;

                        //if (cambioLote)
                        //{
                            var nroLoteBolsa = evaluacion.NroLoteBolsa;
                            nroLoteBolsa = nroLoteBolsa.Substring(0, 4) + numeroLoteCandidato.PadLeft(7, '0');
                            evaluacion.NroLoteBolsa = nroLoteBolsa;
                        //}
                    }
                   
                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ActualizarTipoEvaluacion."
                          , new object[] { null });
                }
            }
        }
        //public override void ActualizarNumeroLoteDonante(int evaluacionId, string usuarioActual, string numeroLoteDonante)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {

        //            var evaluacion = (from a in ctx.Set<Evaluacion>()
        //                              where a.EvaluacionId == evaluacionId
        //                              select a).FirstOrDefault();

        //            evaluacion.FechaModificacion = DateTime.Now;
        //            evaluacion.ModificadoPor = usuarioActual;
        //            evaluacion.NumeroLoteDonante = numeroLoteDonante;
        //            ctx.SaveChanges();
        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new ClinicaException(ExceptionIds.ErrorPostulante
        //                  , "Error en el metodo:ActualizarNumeroLoteDonante."
        //                  , new object[] { null });
        //        }
        //    }
        //}
        public override void EliminarEvaluacion(int evaluacionId, string usuarioActual)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> rep = new EfRepositorio<Evaluacion>(ctx);

                    var evaluacion = rep.GetById(evaluacionId);
                    evaluacion.EstadoEvaluacionId = 0;
                    evaluacion.FechaModificacion = DateTime.Now;
                    evaluacion.ModificadoPor = usuarioActual;
                    rep.Update(evaluacion);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:EliminarEvaluacion."
                          , new object[] { null });
                }
            }
        }

        public override DescarteDonacionInfo ObtenerDescarteDonacion(int evaluacionId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    return (from evaluacion in ctx.Set<Evaluacion>()
                            where evaluacion.EvaluacionId == evaluacionId
                            select new DescarteDonacionInfo
                            {
                                EvaluacionId = evaluacion.EvaluacionId,
                                NivelId = evaluacion.DescarteDonacionNivelId,
                                Observacion = evaluacion.DescarteDonacionObservacion,
                                Fecha = evaluacion.DescarteDonacionFecha,
                                Usuario = evaluacion.DescarteDonacionUsuario
                            }).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerDescarteDonacion."
                          , new object[] { null });
                }
            }
        }

        public override DescarteDonacionInfo ObtenerAlertaDescarteDonacion(int tipoDocumentoId, string numeroDocumento)
        {
            if (tipoDocumentoId <= 0 || string.IsNullOrWhiteSpace(numeroDocumento))
                return null;

            using (var ctx = new ModelBD())
            {
                try
                {
                    var documento = numeroDocumento.Trim();

                    return (from evaluacion in ctx.Set<Evaluacion>()
                            join postulante in ctx.Set<Postulante>() on evaluacion.PostulanteId equals postulante.PostulanteId
                            where postulante.TipoDocumentoId == tipoDocumentoId &&
                                  postulante.NumeroDocumento == documento &&
                                  (evaluacion.DescarteDonacionNivelId == (int)NivelDescarteDonacion.Moderado ||
                                   evaluacion.DescarteDonacionNivelId == (int)NivelDescarteDonacion.Severo) &&
                                  evaluacion.FlagEliminado == false
                            orderby evaluacion.DescarteDonacionFecha descending, evaluacion.EvaluacionId descending
                            select new DescarteDonacionInfo
                            {
                                EvaluacionId = evaluacion.EvaluacionId,
                                NivelId = evaluacion.DescarteDonacionNivelId,
                                Observacion = evaluacion.DescarteDonacionObservacion,
                                Fecha = evaluacion.DescarteDonacionFecha,
                                Usuario = evaluacion.DescarteDonacionUsuario
                            }).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerAlertaDescarteDonacion."
                          , new object[] { null });
                }
            }
        }

        public override void RegistrarDescarteDonacion(int evaluacionId, int nivelId, string observacion, string usuarioActual)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    if (nivelId < (int)NivelDescarteDonacion.Leve || nivelId > (int)NivelDescarteDonacion.Otro)
                        throw new ArgumentOutOfRangeException("nivelId");

                    var evaluacion = ctx.Set<Evaluacion>().FirstOrDefault(x => x.EvaluacionId == evaluacionId);
                    if (evaluacion == null)
                        throw new ClinicaException(ExceptionIds.ErrorPostulante
                              , "No se encontró la evaluación seleccionada."
                              , new object[] { null });

                    var exclusionReaccionVasovagal = ctx.Set<TipoExclusion>()
                        .FirstOrDefault(x => x.FlagActivo && !x.FlagEliminado && x.Nombre == "Reacción Vasovagal");
                    if (exclusionReaccionVasovagal == null)
                        throw new ClinicaException(ExceptionIds.ErrorPostulante
                              , "No se encontró la exclusión activa 'Reacción Vasovagal'."
                              , new object[] { null });

                    var ahora = DateTime.Now;
                    var diferimientoMinimo = ahora.Date.AddDays(1);
                    evaluacion.DescarteDonacionNivelId = nivelId;
                    evaluacion.DescarteDonacionObservacion = string.IsNullOrWhiteSpace(observacion)
                        ? null
                        : observacion.Trim();
                    evaluacion.DescarteDonacionFecha = ahora;
                    evaluacion.DescarteDonacionUsuario = usuarioActual;
                    evaluacion.EstadoEvaluacionId = (int)EstadoEvaluacion.NoAptoTemporal;
                    evaluacion.TipoExclusionId = exclusionReaccionVasovagal.TipoExclusionId;
                    evaluacion.PuedeDonar = false;
                    if (!evaluacion.FechaHastaCuandoNoPuedeDonar.HasValue || evaluacion.FechaHastaCuandoNoPuedeDonar.Value.Date < diferimientoMinimo)
                        evaluacion.FechaHastaCuandoNoPuedeDonar = diferimientoMinimo;
                    evaluacion.FechaModificacion = ahora;
                    evaluacion.ModificadoPor = usuarioActual;

                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:RegistrarDescarteDonacion."
                          , new object[] { null });
                }
            }
        }

        public override QryMensajeExclusion ObtenerMensajeExclusion(int posId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    object[] parameters = { posId };

                    var data = ctx.Database.SqlQuery<QryMensajeExclusion>("[Sp_DataExclusion] {0}", parameters).ToList().FirstOrDefault();

                    return data;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerMensajeExclusion."
                          , new object[] { null });
                }
            }
        }
        public override QryInfoExclusion ObtenerInfoExclusion(int tipoDoc, string nroDoc)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    object[] parameters = { tipoDoc, nroDoc };

                    var data = ctx.Database.SqlQuery<QryInfoExclusion>("[Sp_DataExclusionXDNI] {0}, {1}", parameters).ToList().FirstOrDefault();

                    return data;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerInfoExclusion."
                          , new object[] { null });
                }
            }
        }
        public override Evaluacion ObtenerEvaluacion(int evaluacionId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);


                    var objPostulante = (from a in repEvaluacion.Table
                                         join b in repPostulante.Table on a.PostulanteId equals b.PostulanteId into p1
                                         from q1 in p1.DefaultIfEmpty()
                                         join c in repReceptor.Table on a.ReceptorId equals c.ReceptorId into p2
                                         from q2 in p2.DefaultIfEmpty()
                                         where a.EvaluacionId == evaluacionId
                                         select new
                                         {
                                             a.FechaCreacion,
                                             a.EvaluacionId,
                                             a.EstadoEvaluacionId,
                                             a.ExamenClinicoId,
                                             a.ExamenComplementarioId,
                                             a.BSAnalisisId,
                                             a.CodigoEvaluacion,
                                             a.PostulanteId,
                                             a.ReceptorId,
                                             GrupoId = q1 == null ? null : q1.GrupoId,
                                             FactorId = q1 == null ? null : q1.FactorId,
                                             TipoDonacionId = q1 == null ? null : q1.TipoDonacionId,
                                             CodigoPostulante = a.CodigoPostulante == null ? (q1 == null ? null : q1.CodigoPostulante) : a.CodigoPostulante,
                                             Nombres = q1 == null ? null : q1.Nombres,
                                             ApellidoPaterno = q1 == null ? null : q1.ApellidoPaterno,
                                             ApellidoMaterno = q1 == null ? null : q1.ApellidoMaterno,
                                             FechaNacimiento = q1 == null ? default(DateTime) : q1.FechaNacimiento,
                                             Sexo = q1 == null ? null : q1.Sexo,
                                             LugarNacimiento = q1 == null ? null : q1.LugarNacimiento,
                                             LugarProcedencia = q1 == null ? null : q1.LugarProcedencia,
                                             CentroTrabajo = q1 == null ? null : q1.CentroTrabajo,
                                             EstadoCivilId = q1 == null ? null : q1.EstadoCivilId,
                                             Domicilio = q1 == null ? null : q1.Domicilio,
                                             Telefono = q1 == null ? null : q1.Telefono,
                                             Celular = q1 == null ? null : q1.Celular,
                                             Ocupacion = q1 == null ? null : q1.Ocupacion,
                                             NumeroDocumento = q1 == null ? null : q1.NumeroDocumento,
                                             TipoDocumentoId = q1 == null ? null : q1.TipoDocumentoId,
                                             EntrevistadorId = q1 == null ? default(int) : q1.EntrevistadorId,
                                             PuedeDonar = q1 == null ? false : q1.PuedeDonar,
                                             FechaHastaCuandoNoPuedeDonar = q1 == null ? default(DateTime?) : q1.FechaHastaCuandoNoPuedeDonar,
                                             Observacion = q1 == null ? null : q1.Observacion,
                                             FechaModificacion = q1 == null ? null : q1.FechaModificacion,

                                             RGrupoId = q2 == null ? default(int?) : q2.GrupoId,
                                             RFactorId = q2 == null ? default(int?) : q2.FactorId,
                                             CodigoReceptor = q2 == null ? null : q2.CodigoReceptor,
                                             RNombres = q2 == null ? null : q2.Nombres,
                                             RApellidoPaterno = q2 == null ? null : q2.ApellidoPaterno,
                                             RApellidoMaterno = q2 == null ? null : q2.ApellidoMaterno,
                                             RFechaNacimiento = q2 == null ? null : q2.FechaNacimiento,
                                             RTipoDocumentoId = q2 == null ? null : q2.TipoDocumentoId,
                                             NroDocumento = q2 == null ? null : q2.NroDocumento,
                                             NroHistoriaClinica = q2 == null ? null : q2.NroHistoriaClinica,
                                             CodigoInterno = q2 == null ? null : q2.CodigoInterno,
                                             RFechaModificacion = q2 == null ? null : q2.FechaModificacion,
                                             a.NumeroLoteDonante,
                                             a.NumeroLoteCandidato,
                                             //a.NumeroLoteTemporal,
                                             a.TipoEvaluacionId,
                                             a.NroPostulante,
                                             a.TipoDonanteId,
                                             a.TipoParentescoId
                                         }
                                         ).ToList().Select(a => new Evaluacion()
                                         {
                                             FechaCreacion = a.FechaCreacion,
                                             EvaluacionId = a.EvaluacionId,
                                             EstadoEvaluacionId = a.EstadoEvaluacionId,
                                             ExamenClinicoId = a.ExamenClinicoId,
                                             ExamenComplementarioId = a.ExamenComplementarioId,
                                             BSAnalisisId = a.BSAnalisisId,
                                             CodigoEvaluacion = a.CodigoEvaluacion,
                                             ReceptorId = a.ReceptorId,
                                             PostulanteId = a.PostulanteId,
                                             NumeroLoteDonante = a.NumeroLoteDonante,
                                             //NumeroLoteTemporal = a.NumeroLoteTemporal,
                                             NumeroLoteCandidato = a.NumeroLoteCandidato,
                                             TipoEvaluacionId = a.TipoEvaluacionId,
                                             NroPostulante = a.NroPostulante,
                                             TipoDonanteId = a.TipoDonanteId,
                                             CodigoPostulante = a.CodigoPostulante,
                                             TipoParentescoId = a.TipoParentescoId,
                                             Receptor = new Receptor()
                                             {
                                                 ReceptorId = a.ReceptorId == null ? 0 : a.ReceptorId.Value,
                                                 GrupoId = a.RGrupoId,
                                                 FactorId = a.RFactorId,
                                                 CodigoReceptor = a.CodigoReceptor,
                                                 Nombres = a.RNombres,
                                                 ApellidoPaterno = a.RApellidoPaterno,
                                                 ApellidoMaterno = a.RApellidoMaterno,
                                                 FechaNacimiento = a.RFechaNacimiento,
                                                 TipoDocumentoId = a.RTipoDocumentoId,
                                                 NroDocumento = a.NroDocumento,
                                                 NroHistoriaClinica = a.NroHistoriaClinica,
                                                 CodigoInterno = a.CodigoInterno,
                                                 FechaModificacion = a.RFechaModificacion
                                             },
                                             Postulante = new Postulante()
                                             {
                                                 PostulanteId = a.PostulanteId == null ? 0 : a.PostulanteId.Value,
                                                 GrupoId = a.GrupoId,
                                                 FactorId = a.FactorId,
                                                 TipoDonacionId = a.TipoDonacionId,
                                                 CodigoPostulante = a.CodigoPostulante,
                                                 Nombres = a.Nombres,
                                                 ApellidoPaterno = a.ApellidoPaterno,
                                                 ApellidoMaterno = a.ApellidoMaterno,
                                                 FechaNacimiento = a.FechaNacimiento,
                                                 Sexo = a.Sexo,
                                                 LugarNacimiento = a.LugarNacimiento,
                                                 LugarProcedencia = a.LugarProcedencia,
                                                 CentroTrabajo = a.CentroTrabajo,
                                                 EstadoCivilId = a.EstadoCivilId,
                                                 Domicilio = a.Domicilio,
                                                 Telefono = a.Telefono,
                                                 Celular = a.Celular,
                                                 Ocupacion = a.Ocupacion,
                                                 NumeroDocumento = a.NumeroDocumento,
                                                 TipoDocumentoId = a.TipoDocumentoId,
                                                 EntrevistadorId = a.EntrevistadorId,
                                                 PuedeDonar = a.PuedeDonar,
                                                 FechaModificacion = a.FechaModificacion,
                                                 FechaHastaCuandoNoPuedeDonar = a.FechaHastaCuandoNoPuedeDonar,
                                                 Observacion = a.Observacion
                                             }
                                         }).FirstOrDefault();

                    return objPostulante;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerEvaluacion."
                          , new object[] { null });
                }
            }
        }
        //public override Evaluacion ObtenerUltimaEvaluacion()
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);


        //            var objPostulante = (from a in repEvaluacion.Table
        //                                 where a.NumeroLoteDonante != null && a.FlagEliminado == false
        //                                 orderby a.EvaluacionId descending
        //                                 select a
        //                                 ).FirstOrDefault();

        //            return objPostulante;

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new ClinicaException(ExceptionIds.ErrorPostulante
        //                  , "Error en el metodo:ObtenerUltimaEvaluacion."
        //                  , new object[] { null });
        //        }
        //    }
        //}
        public override Evaluacion ObtenerEvaluacion_x_Bolsa(string numeroBolsa)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<BSAnalisis> repBSAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

                    IRepositorio<CentroSalud> repCentroSalud = new EfRepositorio<CentroSalud>(ctx);

                    var centroSalud = (from a in repCentroSalud.Table
                                       where a.FlagActivo == true &&
                                             a.FlagEliminado == false
                                       select a).FirstOrDefault();


                    var objPostulante = (from a in repEvaluacion.Table
                                         join b in repPostulante.Table on a.PostulanteId equals b.PostulanteId into p1
                                         from q1 in p1.DefaultIfEmpty()
                                         join c in repReceptor.Table on a.ReceptorId equals c.ReceptorId into p2
                                         from q2 in p2.DefaultIfEmpty()
                                         join e in repBSAnalisis.Table on a.BSAnalisisId equals e.BSAnalisisId
                                         join f in repGrupo.Table on q1.GrupoId equals f.GrupoId into p3
                                         from q3 in p3.DefaultIfEmpty()
                                         join g in repFactor.Table on q1.FactorId equals g.FactorId into p4
                                         from q4 in p4.DefaultIfEmpty()
                                         where e.NroBolsa == numeroBolsa
                                         select new
                                         {
                                             a.EvaluacionId,
                                             a.EstadoEvaluacionId,
                                             a.ExamenClinicoId,
                                             a.ExamenComplementarioId,
                                             a.BSAnalisisId,
                                             a.CodigoEvaluacion,
                                             a.PostulanteId,
                                             a.ReceptorId,
                                             a.FechaCreacion,
                                             GrupoId = q1 == null ? null : q1.GrupoId,
                                             FactorId = q1 == null ? null : q1.FactorId,
                                             Grupo = q3 == null ? "" : q3.Nombre,
                                             Factor = q4 == null ? "" : q4.Nombre,

                                             TipoDonacionId = q1 == null ? null : q1.TipoDonacionId,
                                             CodigoPostulante = a.CodigoPostulante == null ? (q1 == null ? null : q1.CodigoPostulante) : a.CodigoPostulante,
                                             Nombres = q1 == null ? null : q1.Nombres,
                                             ApellidoPaterno = q1 == null ? null : q1.ApellidoPaterno,
                                             ApellidoMaterno = q1 == null ? null : q1.ApellidoMaterno,
                                             FechaNacimiento = q1 == null ? default(DateTime) : q1.FechaNacimiento,
                                             Sexo = q1 == null ? null : q1.Sexo,
                                             LugarNacimiento = q1 == null ? null : q1.LugarNacimiento,
                                             LugarProcedencia = q1 == null ? null : q1.LugarProcedencia,
                                             CentroTrabajo = q1 == null ? null : q1.CentroTrabajo,
                                             EstadoCivilId = q1 == null ? null : q1.EstadoCivilId,
                                             Domicilio = q1 == null ? null : q1.Domicilio,
                                             Telefono = q1 == null ? null : q1.Telefono,
                                             Celular = q1 == null ? null : q1.Celular,
                                             Ocupacion = q1 == null ? null : q1.Ocupacion,
                                             NumeroDocumento = q1 == null ? null : q1.NumeroDocumento,
                                             TipoDocumentoId = q1 == null ? null : q1.TipoDocumentoId,
                                             EntrevistadorId = q1 == null ? default(int) : q1.EntrevistadorId,
                                             PuedeDonar = q1 == null ? false : q1.PuedeDonar,
                                             FechaHastaCuandoNoPuedeDonar = q1 == null ? default(DateTime?) : q1.FechaHastaCuandoNoPuedeDonar,
                                             Observacion = q1 == null ? null : q1.Observacion,
                                             FechaModificacion = q1 == null ? null : q1.FechaModificacion,

                                             RGrupoId = q2 == null ? default(int?) : q2.GrupoId,
                                             RFactorId = q2 == null ? default(int?) : q2.FactorId,
                                             CodigoReceptor = q2 == null ? null : q2.CodigoReceptor,
                                             RNombres = q2 == null ? null : q2.Nombres,
                                             RApellidoPaterno = q2 == null ? null : q2.ApellidoPaterno,
                                             RApellidoMaterno = q2 == null ? null : q2.ApellidoMaterno,
                                             RFechaNacimiento = q2 == null ? null : q2.FechaNacimiento,
                                             RTipoDocumentoId = q2 == null ? null : q2.TipoDocumentoId,
                                             NroDocumento = q2 == null ? null : q2.NroDocumento,
                                             NroHistoriaClinica = q2 == null ? null : q2.NroHistoriaClinica,
                                             RFechaModificacion = q2 == null ? null : q2.FechaModificacion,
                                             //e.NroLote
                                             a.NumeroLoteDonante,
                                             a.NumeroLoteCandidato,
                                             //a.NumeroLoteTemporal
                                         }
                                         ).ToList().Select(a => new Evaluacion()
                                         {
                                             EvaluacionId = a.EvaluacionId,
                                             EstadoEvaluacionId = a.EstadoEvaluacionId,
                                             ExamenClinicoId = a.ExamenClinicoId,
                                             ExamenComplementarioId = a.ExamenComplementarioId,
                                             BSAnalisisId = a.BSAnalisisId,
                                             CodigoEvaluacion = a.CodigoEvaluacion,
                                             ReceptorId = a.ReceptorId,
                                             PostulanteId = a.PostulanteId,
                                             CentroSalud = centroSalud.Nombre,
                                             FechaCreacion = a.FechaCreacion,
                                             NumeroLoteDonante = a.NumeroLoteDonante,
                                             //NumeroLoteTemporal = a.NumeroLoteTemporal,
                                             NumeroLoteCandidato = a.NumeroLoteCandidato,
                                             BSAnalisis = new BSAnalisis()
                                             {
                                                 //NroLote=a.NroLote
                                             },
                                             Receptor = new Receptor()
                                             {
                                                 ReceptorId = a.ReceptorId == null ? 0 : a.ReceptorId.Value,
                                                 GrupoId = a.RGrupoId,
                                                 FactorId = a.RFactorId,
                                                 CodigoReceptor = a.CodigoReceptor,
                                                 Nombres = a.RNombres,
                                                 ApellidoPaterno = a.RApellidoPaterno,
                                                 ApellidoMaterno = a.RApellidoMaterno,
                                                 FechaNacimiento = a.RFechaNacimiento,
                                                 TipoDocumentoId = a.RTipoDocumentoId,
                                                 NroDocumento = a.NroDocumento,
                                                 NroHistoriaClinica = a.NroHistoriaClinica,
                                                 FechaModificacion = a.RFechaModificacion
                                             },
                                             Postulante = new Postulante()
                                             {
                                                 Grupo = new Grupo()
                                                 {
                                                     GrupoId = a.GrupoId == null ? 0 : a.GrupoId.Value,
                                                     Nombre = a.Grupo
                                                 },
                                                 Factor = new Factor()
                                                 {
                                                     FactorId = a.FactorId == null ? 0 : a.FactorId.Value,
                                                     Nombre = a.Factor
                                                 },
                                                 PostulanteId = a.PostulanteId == null ? 0 : a.PostulanteId.Value,
                                                 GrupoId = a.GrupoId,
                                                 FactorId = a.FactorId,
                                                 TipoDonacionId = a.TipoDonacionId,
                                                 CodigoPostulante = a.CodigoPostulante,
                                                 Nombres = a.Nombres,
                                                 ApellidoPaterno = a.ApellidoPaterno,
                                                 ApellidoMaterno = a.ApellidoMaterno,
                                                 FechaNacimiento = a.FechaNacimiento,
                                                 Sexo = a.Sexo,
                                                 LugarNacimiento = a.LugarNacimiento,
                                                 LugarProcedencia = a.LugarProcedencia,
                                                 CentroTrabajo = a.CentroTrabajo,
                                                 EstadoCivilId = a.EstadoCivilId,
                                                 Domicilio = a.Domicilio,
                                                 Telefono = a.Telefono,
                                                 Celular = a.Celular,
                                                 Ocupacion = a.Ocupacion,
                                                 NumeroDocumento = a.NumeroDocumento,
                                                 TipoDocumentoId = a.TipoDocumentoId,
                                                 EntrevistadorId = a.EntrevistadorId,
                                                 PuedeDonar = a.PuedeDonar,
                                                 FechaModificacion = a.FechaModificacion,
                                                 FechaHastaCuandoNoPuedeDonar = a.FechaHastaCuandoNoPuedeDonar,
                                                 Observacion = a.Observacion
                                             }
                                         }).FirstOrDefault();

                    return objPostulante;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerEvaluacion."
                          , new object[] { null });
                }
            }
        }
        public override UltimaEvaluacionInfo ObtenerUltimaEvaluacion(int TipoDocumentoId, string NumeroDocumento)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    //IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    //IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    //IRepositorio<BSAnalisis> repBSAnalisis = new EfRepositorio<BSAnalisis>(ctx);

                    //var objPostulante = (from a in repEvaluacion.Table
                    //                     join b in repPostulante.Table on a.PostulanteId equals b.PostulanteId
                    //                     join e in repBSAnalisis.Table on a.BSAnalisisId equals e.BSAnalisisId
                    //                     where b.TipoDocumentoId == TipoDocumentoId &&
                    //                     b.NumeroDocumento == NumeroDocumento &&
                    //                     e.TamizajeApto == true
                    //                     orderby a.EvaluacionId descending
                    //                     select new
                    //                     {
                    //                         a.EvaluacionId,
                    //                         a.EstadoEvaluacionId,
                    //                         a.ExamenClinicoId,
                    //                         a.ExamenComplementarioId,
                    //                         a.BSAnalisisId,
                    //                         a.CodigoEvaluacion,
                    //                         a.PostulanteId,
                    //                         a.ReceptorId,
                    //                         a.FechaCreacion,
                    //                         a.FechaModificacion,
                    //                         e.FechaTamizaje,
                    //                         CodigoPostulante = a.CodigoPostulante == null ? b.CodigoPostulante : a.CodigoPostulante,
                    //                         Nombres = b.Nombres,
                    //                         ApellidoPaterno = b.ApellidoPaterno,
                    //                         ApellidoMaterno = b.ApellidoMaterno,
                    //                         FechaNacimiento = b.FechaNacimiento,
                    //                         Sexo = b.Sexo,
                    //                         LugarNacimiento = b.LugarNacimiento,
                    //                         LugarProcedencia = b.LugarProcedencia,
                    //                         CentroTrabajo = b.CentroTrabajo,
                    //                         EstadoCivilId = b.EstadoCivilId,
                    //                         Domicilio = b.Domicilio,
                    //                         Telefono = b.Telefono,
                    //                         Celular = b.Celular,
                    //                         Ocupacion = b.Ocupacion,
                    //                         NumeroDocumento = b.NumeroDocumento,
                    //                         TipoDocumentoId = b.TipoDocumentoId
                    //                     }
                    //                     ).ToList().Select(a => new Evaluacion()
                    //                     {
                    //                         EvaluacionId = a.EvaluacionId,
                    //                         EstadoEvaluacionId = a.EstadoEvaluacionId,
                    //                         ExamenClinicoId = a.ExamenClinicoId,
                    //                         ExamenComplementarioId = a.ExamenComplementarioId,
                    //                         BSAnalisisId = a.BSAnalisisId,
                    //                         CodigoEvaluacion = a.CodigoEvaluacion,
                    //                         ReceptorId = a.ReceptorId,
                    //                         PostulanteId = a.PostulanteId,
                    //                         FechaCreacion = a.FechaCreacion,
                    //                         FechaModificacion = a.FechaModificacion,
                    //                         BSAnalisis = new BSAnalisis()
                    //                         {
                    //                             FechaTamizaje = a.FechaTamizaje
                    //                         },
                    //                         Postulante = new Postulante()
                    //                         {
                    //                             PostulanteId = a.PostulanteId.Value,
                    //                             CodigoPostulante = a.CodigoPostulante,
                    //                             Nombres = a.Nombres,
                    //                             ApellidoPaterno = a.ApellidoPaterno,
                    //                             ApellidoMaterno = a.ApellidoMaterno,
                    //                             FechaNacimiento = a.FechaNacimiento,
                    //                             Sexo = a.Sexo,
                    //                             LugarNacimiento = a.LugarNacimiento,
                    //                             LugarProcedencia = a.LugarProcedencia,
                    //                             CentroTrabajo = a.CentroTrabajo,
                    //                             EstadoCivilId = a.EstadoCivilId,
                    //                             Domicilio = a.Domicilio,
                    //                             Telefono = a.Telefono,
                    //                             Celular = a.Celular,
                    //                             Ocupacion = a.Ocupacion,
                    //                             NumeroDocumento = a.NumeroDocumento,
                    //                             TipoDocumentoId = a.TipoDocumentoId
                    //                         }
                    //                     }).FirstOrDefault();

                    object[] parameters = { TipoDocumentoId, NumeroDocumento };

                    var data = ctx.Database.SqlQuery<UltimaEvaluacionInfo>("[sp_EvaluacionInfo] {0}, {1}", parameters).ToList().FirstOrDefault();

                    return data;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerUltimaEvaluacion."
                          , new object[] { null });
                }
            }
        }
        public override Evaluacion ObtenerDatosExclusion(int? evaluacionId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<BSAnalisis> repBSAnalisis = new EfRepositorio<BSAnalisis>(ctx);

                    var objPostulante = (from a in repEvaluacion.Table
                                         where a.EvaluacionId == evaluacionId
                                         orderby a.EvaluacionId descending
                                         select new
                                         {
                                             a.EvaluacionId,
                                             a.FechaHastaCuandoNoPuedeDonar,
                                             a.Observacion,
                                             a.TipoExclusionId
                                         }
                                         ).ToList().Select(a => new Evaluacion()
                                         {
                                             EvaluacionId = a.EvaluacionId,
                                             FechaHastaCuandoNoPuedeDonar = a.FechaHastaCuandoNoPuedeDonar,
                                             Observacion = a.Observacion,
                                             TipoExclusionId = a.TipoExclusionId
                                         }).FirstOrDefault();

                    return objPostulante;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerDatosExclusion."
                          , new object[] { null });
                }
            }
        }
    }
}

