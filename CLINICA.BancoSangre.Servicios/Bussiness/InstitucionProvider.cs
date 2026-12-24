using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class InstitucionProvider : InstitucionSvc
    {
        public override List<Institucion> ListarInstitucion()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Institucion> rep = new EfRepositorio<Institucion>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep3.Table on a.CorrelativoId equals b.CorrelativoId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false
                                 orderby a.Nombre ascending
                                 select new
                                 {
                                     a.InstitucionId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.CorrelativoId,
                                     b.Prefijo,
                                     b.Ceros,
                                     b.Valor
                                 });



                    var listaFinal = (from a in lista.ToList()
                                      select new Institucion()
                                      {
                                          InstitucionId = a.InstitucionId,
                                          Nombre = a.Nombre,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          Correlativo = new Correlativo()
                                          {
                                              CorrelativoId = a.CorrelativoId,
                                              Prefijo = a.Prefijo,
                                              Ceros = a.Ceros,
                                              Valor = a.Valor
                                          }
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorInstitucion
                          , "Error en el metodo:ListarInstitucion."
                          , new object[] { null });
                }
            }
        }
        public override List<Institucion> ListarInstitucion(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Institucion> rep = new EfRepositorio<Institucion>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep3.Table on a.CorrelativoId equals b.CorrelativoId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       (string.IsNullOrEmpty(nombre) && string.IsNullOrEmpty(codigo)
                                        || (!string.IsNullOrEmpty(nombre) && a.Nombre.ToUpper().Contains(nombre.ToUpper()))
                                        || (!string.IsNullOrEmpty(codigo) && (b.Prefijo + b.Ceros + b.Valor.ToString()).ToUpper().Contains(codigo.ToUpper())))
                                 orderby a.Nombre ascending
                                 select new
                                 {
                                     a.InstitucionId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.CorrelativoId,
                                     b.Prefijo,
                                     b.Ceros,
                                     b.Valor
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Institucion()
                                      {
                                          InstitucionId = a.InstitucionId,
                                          Nombre = a.Nombre,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          Correlativo = new Correlativo()
                                          {
                                              CorrelativoId = a.CorrelativoId,
                                              Prefijo = a.Prefijo,
                                              Ceros = a.Ceros,
                                              Valor = a.Valor
                                          }
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorInstitucion
                          , "Error en el metodo:ListarInstitucion."
                          , new object[] { null });
                }
            }
        }
        public override Institucion ObtenerInstitucion(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Institucion> rep = new EfRepositorio<Institucion>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.InstitucionId == id
                                 select new
                                 {
                                     a.InstitucionId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Institucion()
                                      {
                                          InstitucionId = a.InstitucionId,
                                          Nombre = a.Nombre,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          Correlativo = new Correlativo()
                                          {
                                              CorrelativoId = a.CorrelativoId,
                                              Prefijo = a.Prefijo,
                                              Ceros = a.Ceros,
                                              Valor = a.Valor
                                          }
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorInstitucion
                          , "Error en el metodo:ObtenerInstitucion."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarInstitucion(Institucion institucion)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Institucion> rep = new EfRepositorio<Institucion>(ctx);

                    if (institucion.InstitucionId == 0)
                    {
                        rep.Insert(institucion);

                    }
                    else
                    {
                        var Institucion2 = rep.GetById(institucion.InstitucionId);
                        Institucion2.Nombre = institucion.Nombre;
                        Institucion2.FechaModificacion = institucion.FechaModificacion;
                        Institucion2.ModificadoPor = institucion.ModificadoPor;
                        rep.Update(Institucion2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorInstitucion
                          , "Error en el metodo:RegistrarInstitucion."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarInstitucion(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Institucion> rep = new EfRepositorio<Institucion>(ctx);

                    var obj = rep.GetById(id);
                    obj.FlagActivo = false;
                    obj.FlagEliminado = true;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorInstitucion
                          , "Error en el metodo:EliminarInstitucion."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoInstitucion(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Institucion> rep = new EfRepositorio<Institucion>(ctx);

                    var obj = rep.GetById(id);

                    obj.FlagActivo = estado;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorInstitucion
                          , "Error en el metodo:CambiarEstadoInstitucion."
                          , new object[] { null });
                }

            }
        }

        public override List<Evaluacion> ListarIngresoHemocomponentes(string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaPostulante> repPruebaPostulante = new EfRepositorio<PruebaPostulante>(ctx);


                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                 join d in repGrupo.Table on a.GrupoId equals d.GrupoId
                                 join e in repFactor.Table on a.FactorId equals e.FactorId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false && b.FlagEliminado == false &&
                                       (string.IsNullOrEmpty(busquedaGeneral) ||
                                        (a.Nombres + " " + a.ApellidoPaterno + " " + a.ApellidoMaterno).Contains(busquedaGeneral.ToUpper()) ||
                                        a.CodigoPostulante.Contains(busquedaGeneral) ||
                                        c.NroBolsa.Contains(busquedaGeneral.ToUpper()) ||
                                        b.NumeroLoteDonante == busquedaGeneral) &&
                                       (string.IsNullOrEmpty(nombre) || a.Nombres.Contains(nombre.ToUpper()) ||
                                        a.ApellidoPaterno.Contains(nombre.ToUpper()) ||
                                        a.ApellidoMaterno.Contains(nombre.ToUpper())) &&
                                       (string.IsNullOrEmpty(nroBolsa) || c.NroBolsa.Contains(nroBolsa.ToUpper())) &&
                                       (b.NumeroLoteDonante == nroLote || nroLote == null) &&
                                       (c.TamizajeApto == true || c.TamizajeApto == null) &&
                                       b.InstitucionId != null
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     a.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaCreacion,
                                     EvaluacionId = b.EvaluacionId,
                                     EstadoEvaluacionId = b.EstadoEvaluacionId,
                                     CodigoEvaluacion = b.CodigoEvaluacion,
                                     BSAnalisisId = c.BSAnalisisId,
                                     NroBolsa = c.NroBolsa,
                                     CodigoFabBolsa = c.CodigoFabBolsa,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     c.FechaExtraccion,
                                     TamizajeApto = c.TamizajeApto,
                                     c.Almacenado,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.CodigoPronahebas,
                                     b.InstitucionId,
                                     d.GrupoId,
                                     NombreGrupo = d.Nombre,
                                     e.FactorId,
                                     NombreFactor = e.Nombre,
                                     FlagFracciona = (from a in repFraccionamiento.Table
                                                      where a.BSAnalisisId == c.BSAnalisisId &&
                                                      a.FlagEliminado == false
                                                      select a).Count() > 0,
                                     FechaVcto = (from a in repFraccionamiento.Table
                                                  where a.BSAnalisisId == c.BSAnalisisId &&
                                                  a.FlagEliminado == false
                                                  select new { a.FechaVencimiento }).FirstOrDefault().FechaVencimiento
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList().Distinct()
                                      select new Evaluacion()
                                      {
                                          PostulanteId = a.PostulanteId,
                                          CodigoPostulante = a.CodigoPostulante,
                                          NombreCompleto = a.ApellidoPaterno + " " + a.ApellidoMaterno + " " + a.Nombres,
                                          FechaCreacion = a.FechaCreacion,
                                          EvaluacionId = a.EvaluacionId,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisisId = a.BSAnalisisId,
                                          NroBolsa = a.NroBolsa,
                                          CodigoFabBolsa = a.CodigoFabBolsa,
                                          NumeroLoteCandidato = a.NumeroLoteCandidato,
                                          NumeroLoteDonante = a.NumeroLoteDonante,
                                          FechaExtraccion = a.FechaExtraccion,
                                          FechaVcto = a.FechaVcto,
                                          TamizajeApto = a.TamizajeApto,
                                          Almacenado = a.Almacenado,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          CodigoPronahebas = a.CodigoPronahebas,
                                          InstitucionId = a.InstitucionId,
                                          GrupoId = a.GrupoId,
                                          NombreGrupo = a.NombreGrupo,
                                          FactorId = a.FactorId,
                                          NombreFactor = a.NombreFactor,
                                          Postulante = new Postulante { ApellidoPaterno = a.ApellidoPaterno,
                                                                        ApellidoMaterno = a.ApellidoMaterno,
                                                                        Nombres = a.Nombres},
                                          FlagFracciona = a.FlagFracciona
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorInstitucion
                          , "Error en el metodo:ListarIngresoHemocomponentes."
                          , new object[] { null });
                }
            }
        }

        public override void RegistrarIngresoHemocomponente(Evaluacion evaluacion, List<BSFraccionamiento> bsFraccionamiento)
        {
            using (var ctx = new ModelBD())
            {
                using (var transaction = ctx.Database.BeginTransaction())
                {
                    try
                    {
                        IRepositorio<Postulante> rep = new EfRepositorio<Postulante>(ctx);
                        IRepositorio<Evaluacion> eva = new EfRepositorio<Evaluacion>(ctx);
                        IRepositorio<BSAnalisis> bsa = new EfRepositorio<BSAnalisis>(ctx);
                        IRepositorio<Institucion> inst = new EfRepositorio<Institucion>(ctx);

                        var postulanteId = 0;
                        var evaluacionId = 0;
                        var bsanalisisId = 0;

                        if (evaluacion.Postulante.PostulanteId == 0)
                        {
                            var institucion = inst.GetById(evaluacion.InstitucionId);
                            var postBD = (from a in rep.Table
                                          where a.Nombres == institucion.Nombre &&
                                          a.FlagEliminado == false
                                          select new { a.PostulanteId }).FirstOrDefault();

                            if (postBD == null)
                            {
                                var codigoPostulante = "";
                                evaluacion.Postulante.CreadoPor = evaluacion.CreadoPor;
                                evaluacion.Postulante.FechaCreacion = DateTime.Now;
                                evaluacion.Postulante.FechaNacimiento = DateTime.Now;
                                evaluacion.Postulante.FlagActivo = true;
                                evaluacion.MostrarExtraccion = true;

                                rep.Insert(evaluacion.Postulante);
                                postulanteId = evaluacion.Postulante.PostulanteId;
                                codigoPostulante = string.Format("{0}{1}", DateTime.Now.ToString("yymm"), postulanteId.ToString());
                                var obj = rep.GetById(postulanteId);
                                obj.CodigoPostulante = codigoPostulante;
                                rep.Update(obj);
                            }
                            else
                                postulanteId = postBD.PostulanteId;
                        }

                        var correlativo = ServiceManager<CorrelativoSvc>.Provider.ObtenerCorrelativo((int)TipoGestionCorrelativo.Bolsa, evaluacion.CreadoPor);

                        var bsAnalisis = new BSAnalisis()
                        {
                            NroBolsa = correlativo.CodigoAutogenerado,
                            TamizajeAntiVIH = false,
                            TamizajeAntiHTLV = false,
                            TamizajeAntiVHC = false,
                            TamizajeAntiChagas = false,
                            TamizajeAntiCoreVHB = false,
                            TamizajeSifilis = false,
                            TamizajeHBSAg = false,
                            TamizajeApto = true,
                            FechaTamizaje = DateTime.Now,
                            FechaExpedicion = DateTime.Now,
                            Almacenado = true,
                            FechaAlmacenado = DateTime.Now,
                            UsuarioTamizajeId = evaluacion.EntrevistaDorId,
                            FechaExtraccion = DateTime.Now,
                            UsuarioExtraccionId = evaluacion.EntrevistaDorId,
                            FechaFracciona = DateTime.Now,
                            UsuarioFraccionaId = evaluacion.EntrevistaDorId,
                            UsuarioAlmacenaId = evaluacion.EntrevistaDorId,
                            CreadoPor = evaluacion.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false
                        };

                        bsa.Insert(bsAnalisis);
                        bsanalisisId = bsAnalisis.BSAnalisisId;

                        if (evaluacion.EvaluacionId == 0)
                        {
                            var count = eva.Table.Count(o => o.FechaCreacion.Year == DateTime.Now.Year && o.FechaCreacion.Month == DateTime.Now.Month &&
                                                         o.FechaCreacion.Day == DateTime.Now.Day);

                            var codigoEvaluacion = "";
                            evaluacion.Postulante = null;
                            evaluacion.ExamenClinico = null;
                            evaluacion.ExamenComplementario = null;
                            evaluacion.PostulanteId = postulanteId;
                            evaluacion.BSAnalisisId = bsanalisisId;
                            evaluacion.NumeroLoteDonante = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonante(bsAnalisis.CreadoPor).Valor.ToString();
                            evaluacion.TipoEvaluacionId = (int)TipoEvaluacion.Donante;
                            evaluacion.NroPostulante = count + 1;

                            eva.Insert(evaluacion);
                            evaluacionId = evaluacion.EvaluacionId;
                            //codigoEvaluacion = string.Format("E{0}{1}", DateTime.Now.ToString("yyMMdd"), evaluacionId.ToString());
                            codigoEvaluacion = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMdd"), evaluacion.NroPostulante.ToString().PadLeft(3, '0'));

                            var obj = eva.GetById(evaluacionId);
                            obj.CodigoEvaluacion = codigoEvaluacion;
                            eva.Update(obj);
                        }

                        transaction.Commit();

                        foreach (var item in bsFraccionamiento)
                        {
                            IRepositorio<BSFraccionamiento> bsf = new EfRepositorio<BSFraccionamiento>(ctx);

                            item.BSAnalisisId = bsanalisisId;
                            item.NroBolsaHemo = correlativo.CodigoAutogenerado + item.NroBolsaHemo;
                            bsf.Insert(item);
                            var bsfraccionamientoId = item.BSFraccionamientoId;

                            var almacenRegistro = new AlmacenRegistro()
                            {
                                EvaluacionId = evaluacionId,
                                BSAnalisisId = item.BSAnalisisId,
                                AlmacenRegistroId = item.AlmacenRegistroId,
                                AlmacenId = (int)Almacen.Principal,
                                BSFraccionamientoId = item.BSFraccionamientoId,
                                FechaIngreso = DateTime.Now,
                                ValorMovimiento = item.Valor,
                                CreadoPor = evaluacion.CreadoPor,
                                FechaCreacion = DateTime.Now,
                                FlagActivo = true,
                                FlagEliminado = false,
                                AlmacenMovimiento = new AlmacenMovimiento()
                                {
                                    AlmacenRegistroId = item.AlmacenRegistroId,
                                    TipoAlmacenMovimientoId = (int)TipoAlmacenMovimiento.Entrada,
                                    Cantidad = item.Valor,
                                    FechaMovimiento = DateTime.Now,
                                    CreadoPor = evaluacion.CreadoPor,
                                    FechaCreacion = DateTime.Now,
                                    ModificadoPor = evaluacion.CreadoPor,
                                    FechaModificacion = DateTime.Now,
                                    FlagActivo = true,
                                    FlagEliminado = false,
                                }
                            };

                            ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacen(almacenRegistro);
                            
                        }

                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ExceptionManager.Instance.ManageException(ex);
                        throw new ClinicaException(ExceptionIds.ErrorInstitucion
                              , "Error en el metodo:RegistrarIngresoHemocomponente."
                              , new object[] { null });
                    }
                }
            }
        }

        //public override List<Evaluacion> ListarEgresoHemocomponentes(string nroLote, string nombre, string nroBolsa, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<PruebaPostulante> repPruebaPostulante = new EfRepositorio<PruebaPostulante>(ctx);


        //            IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
        //            IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
        //            IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
        //            IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
        //            IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

        //            IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);

        //            var lista = (from a in repPostulante.Table
        //                         join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
        //                         join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
        //                         join d in repGrupo.Table on a.GrupoId equals d.GrupoId
        //                         join e in repFactor.Table on a.FactorId equals e.FactorId
        //                         where a.FlagActivo == true &&
        //                               a.FlagEliminado == false && b.FlagEliminado == false &&
        //                               (string.IsNullOrEmpty(nombre) || a.Nombres.Contains(nombre.ToUpper()) ||
        //                                a.ApellidoPaterno.Contains(nombre.ToUpper()) ||
        //                                a.ApellidoMaterno.Contains(nombre.ToUpper())) &&
        //                               (string.IsNullOrEmpty(nroBolsa) || c.NroBolsa.Contains(nroBolsa.ToUpper())) &&
        //                               (b.NumeroLoteDonante == nroLote || nroLote == null) &&
        //                               (c.TamizajeApto == true || c.TamizajeApto == null) &&
        //                               b.InstitucionId != null
        //                         orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
        //                         select new
        //                         {
        //                             a.PostulanteId,
        //                             a.CodigoPostulante,
        //                             a.Nombres,
        //                             a.ApellidoPaterno,
        //                             a.ApellidoMaterno,
        //                             a.FechaCreacion,
        //                             EvaluacionId = b.EvaluacionId,
        //                             EstadoEvaluacionId = b.EstadoEvaluacionId,
        //                             CodigoEvaluacion = b.CodigoEvaluacion,
        //                             BSAnalisisId = c.BSAnalisisId,
        //                             NroBolsa = c.NroBolsa,
        //                             CodigoFabBolsa = c.CodigoFabBolsa,
        //                             b.NumeroLoteCandidato,
        //                             b.NumeroLoteDonante,
        //                             TamizajeApto = c.TamizajeApto,
        //                             c.Almacenado,
        //                             a.FlagActivo,
        //                             a.FlagEliminado,
        //                             b.CodigoPronahebas,
        //                             b.InstitucionId,
        //                             d.GrupoId,
        //                             NombreGrupo = d.Nombre,
        //                             e.FactorId,
        //                             NombreFactor = e.Nombre,
        //                             FlagFracciona = (from a in repFraccionamiento.Table
        //                                              where a.BSAnalisisId == c.BSAnalisisId &&
        //                                              a.FlagEliminado == false
        //                                              select a).Count() > 0
        //                         });

        //            nroTotalRegistros = lista.Count();
        //            lista = lista.Skip((page - 1) * rows).Take(rows);

        //            var listaFinal = (from a in lista.ToList().Distinct()
        //                              select new Evaluacion()
        //                              {
        //                                  PostulanteId = a.PostulanteId,
        //                                  CodigoPostulante = a.CodigoPostulante,
        //                                  NombreCompleto = a.ApellidoPaterno.ToUpper() + " " + a.ApellidoMaterno.ToUpper() + " " + a.Nombres.ToUpper(),
        //                                  FechaCreacion = a.FechaCreacion,
        //                                  EvaluacionId = a.EvaluacionId,
        //                                  EstadoEvaluacionId = a.EstadoEvaluacionId,
        //                                  CodigoEvaluacion = a.CodigoEvaluacion,
        //                                  BSAnalisisId = a.BSAnalisisId,
        //                                  NroBolsa = a.NroBolsa,
        //                                  CodigoFabBolsa = a.CodigoFabBolsa,
        //                                  NumeroLoteCandidato = a.NumeroLoteCandidato,
        //                                  NumeroLoteDonante = a.NumeroLoteDonante,
        //                                  TamizajeApto = a.TamizajeApto,
        //                                  Almacenado = a.Almacenado,
        //                                  FlagActivo = a.FlagActivo,
        //                                  FlagEliminado = a.FlagEliminado,
        //                                  CodigoPronahebas = a.CodigoPronahebas,
        //                                  InstitucionId = a.InstitucionId,
        //                                  GrupoId = a.GrupoId,
        //                                  NombreGrupo = a.NombreGrupo,
        //                                  FactorId = a.FactorId,
        //                                  NombreFactor = a.NombreFactor,
        //                                  Postulante = new Postulante
        //                                  {
        //                                      ApellidoPaterno = a.ApellidoPaterno.ToUpper(),
        //                                      ApellidoMaterno = a.ApellidoMaterno.ToUpper(),
        //                                      Nombres = a.Nombres.ToUpper()
        //                                  },
        //                                  FlagFracciona = a.FlagFracciona
        //                              }).ToList();

        //            return listaFinal;

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new ClinicaException(ExceptionIds.ErrorInstitucion
        //                  , "Error en el metodo:ListarIngresoHemocomponentes."
        //                  , new object[] { null });
        //        }
        //    }
        //}

    }
}
