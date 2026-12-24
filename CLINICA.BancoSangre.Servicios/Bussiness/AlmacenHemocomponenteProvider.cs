using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class AlmacenHemocomponenteProvider: AlmacenHemocomponenteSvc
    {        
        public override void RegistrarHemoMovAlmacen(AlmacenRegistro almacenRegistro)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<AlmacenRegistro> rep = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<AlmacenMovimiento> rep1 = new EfRepositorio<AlmacenMovimiento>(ctx);

                    var almacenRegistro2 = rep.GetById(almacenRegistro.AlmacenRegistroId);

                    if (almacenRegistro2 == null)
                    {
                        almacenRegistro.Stock = almacenRegistro.ValorMovimiento;
                        rep.Insert(almacenRegistro);

                        var almacenMovimiento = almacenRegistro.AlmacenMovimiento;
                        almacenMovimiento.AlmacenRegistroId = almacenRegistro.AlmacenRegistroId;
                        rep1.Insert(almacenMovimiento);
                    }
                    else
                    {
                        var almacenMovimiento = almacenRegistro.AlmacenMovimiento;

                        if (almacenMovimiento.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida ||
                            almacenMovimiento.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Elmininado)
                            almacenRegistro2.Stock -= almacenRegistro.ValorMovimiento;
                        else
                            almacenRegistro2.Stock += almacenRegistro.ValorMovimiento;

                        almacenRegistro2.FechaModificacion = almacenRegistro.FechaModificacion;
                        almacenRegistro2.ModificadoPor = almacenRegistro.ModificadoPor;
                        almacenRegistro2.FlagActivo = almacenRegistro.FlagActivo;
                        almacenRegistro2.FlagEliminado = almacenRegistro.FlagEliminado;
                        if (almacenRegistro.MotivoEliminacion != null)
                            almacenRegistro2.MotivoEliminacion = almacenRegistro.MotivoEliminacion;
                        if (almacenRegistro.MotivoReingreso != null)
                            almacenRegistro2.MotivoReingreso = almacenRegistro.MotivoReingreso;
                        if (almacenRegistro.MotivoSalida != null)
                            almacenRegistro2.MotivoSalida = almacenRegistro.MotivoSalida;

                        almacenRegistro2.TipoEliminacionHId = almacenRegistro.TipoEliminacionHId;
                        almacenRegistro2.UsuarioEliminaconId = almacenRegistro.UsuarioEliminaconId;
                        almacenRegistro2.FechaEliminacion = almacenRegistro.FechaEliminacion;

                        rep.Update(almacenRegistro2);

                        rep1.Insert(almacenMovimiento);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorAlmacenHemo
                          , "Error en el metodo:RegistrarHemoMovAlmacen."
                          , new object[] { null });
                }
            }
        }

        public override void RegistrarHemoMovAlmacenAdm(AlmacenRegistro almacenRegistro)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<AlmacenRegistro> rep = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<AlmacenMovimiento> rep1 = new EfRepositorio<AlmacenMovimiento>(ctx);
                    var almacenRegistro2 = new AlmacenRegistro();

                    if (almacenRegistro.BSFraccionamientoId != 0)
                        almacenRegistro2 = rep.Table.FirstOrDefault(o => o.BSAnalisisId == almacenRegistro.BSAnalisisId &&
                                                                         o.EvaluacionId == almacenRegistro.EvaluacionId &&
                                                                         o.BSFraccionamientoId == almacenRegistro.BSFraccionamientoId);
                    else
                        almacenRegistro2 = rep.GetById(almacenRegistro.AlmacenRegistroId);

                    if (almacenRegistro2 == null)
                    {
                        almacenRegistro.Stock = almacenRegistro.ValorMovimiento;
                        rep.Insert(almacenRegistro);

                        var almacenMovimiento = almacenRegistro.AlmacenMovimiento;
                        almacenMovimiento.AlmacenRegistroId = almacenRegistro.AlmacenRegistroId;
                        rep1.Insert(almacenMovimiento);
                    }
                    else
                    {
                        var almacenMovimiento = almacenRegistro.AlmacenMovimiento;

                        almacenRegistro2.Stock -= almacenRegistro.ValorAlmacen;

                        almacenRegistro2.FechaModificacion = almacenRegistro.FechaModificacion;
                        almacenRegistro2.ModificadoPor = almacenRegistro.ModificadoPor;
                        almacenRegistro2.FlagEliminado = almacenRegistro.FlagEliminado;

                        almacenRegistro2.TipoEliminacionHId = almacenRegistro.TipoEliminacionHId;
                        almacenRegistro2.UsuarioEliminaconId = almacenRegistro.UsuarioEliminaconId;
                        almacenRegistro2.FechaEliminacion = almacenRegistro.FechaEliminacion;

                        rep.Update(almacenRegistro2);

                        almacenMovimiento.AlmacenRegistroId = almacenRegistro2.AlmacenRegistroId;
                        rep1.Insert(almacenMovimiento);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorAlmacenHemo
                          , "Error en el metodo:RegistrarHemoMovAlmacen."
                          , new object[] { null });
                }
            }
        }

        public override List<AlmacenRegistro> ListarStockHemocomponente(int? anio, int? mes, int? grupoId, int? hemoId, string estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Correlativo> repCorrelativo = new EfRepositorio<Correlativo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);

                    var lista = (from a in repEvaluacion.Table
                                 join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                 join c in repPostulante.Table on a.PostulanteId equals c.PostulanteId
                                 join d in repFraccionamiento.Table on a.BSAnalisisId equals d.BSAnalisisId
                                 join e in repHemocomponente.Table on d.HemocomponenteId equals e.HemocomponenteId
                                 join f in repAlmRegistro.Table on a.EvaluacionId equals f.EvaluacionId
                                 join g in repCorrelativo.Table on e.CorrelativoId equals g.CorrelativoId
                                 join h in repFactor.Table on c.FactorId equals h.FactorId
                                 join i in repGrupo.Table on c.GrupoId equals i.GrupoId
                                 where a.FlagActivo == true &&
                                 a.FlagEliminado == false &&
                                 f.BSAnalisisId == b.BSAnalisisId && 
                                 f.BSFraccionamientoId == d.BSFraccionamientoId &&
                                 f.Stock > 0 &&
                                 (grupoId == null || c.GrupoId == grupoId) &&
                                 (hemoId == null || e.HemocomponenteId == hemoId) &&
                                 (anio == null || d.FechaVencimiento.Value.Year == anio) &&
                                 (mes == null || d.FechaVencimiento.Value.Month == mes)
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     BSAnalisisId = a.BSAnalisisId,
                                     a.NumeroLoteDonante,
                                     HemocomponenteId = e.HemocomponenteId,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     FechaCreacion = d.FechaCreacion,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion,
                                     NroBolsaHemo = d.NroBolsaHemo,
                                     FechaVencimiento = d.FechaVencimiento,
                                     Factor = h.Nombre,
                                     Grupo = i.Nombre,
                                     e.Nombre,
                                     e.Abreviatura,
                                     e.Vigencia,
                                     f.Stock,
                                     g.CorrelativoId,
                                     g.Prefijo,
                                     g.Ceros,
                                     g.Valor
                                 });

                    var fechaActual = DateTime.Now;
                    fechaActual = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day);
                    fechaActual = fechaActual.AddHours(23).AddMinutes(59);

                    if (estado == "Vigente")
                    {
                        lista = lista.Where(p => p.FechaVencimiento >= fechaActual).OrderBy(p => p.FechaCreacion);
                    }
                    else if (estado == "Vencido")
                    {
                        lista = lista.Where(p => p.FechaVencimiento < fechaActual).OrderBy(p => p.FechaCreacion);
                    }

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);


                    var listaFinal = lista.ToList().Select(a => new AlmacenRegistro()
                    {
                        BSAnalisisId = a.BSAnalisisId,
                        HemocomponenteId = a.HemocomponenteId,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        CreadoPor = a.CreadoPor,
                        FechaCreacion = a.FechaCreacion,
                        ModificadoPor = a.ModificadoPor,
                        FechaModificacion = a.FechaModificacion,
                        NroBolsaHemo = a.NroBolsaHemo,
                        NroLote = a.NumeroLoteDonante,
                        FechaVencimiento = a.FechaVencimiento,
                        Stock = a.Stock,
                        Factor = a.Factor,
                        Grupo = a.Grupo,
                        Hemocomponente = new Hemocomponente()
                        {
                            Nombre = a.Nombre,
                            Abreviatura = a.Abreviatura,
                            Vigencia = a.Vigencia,
                            Correlativo = new Correlativo()
                            {
                                CorrelativoId = a.CorrelativoId,
                                Prefijo = a.Prefijo,
                                Ceros = a.Ceros,
                                Valor = a.Valor
                            }
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorAlmacenHemo
                          , "Error en el metodo:ListarStockHemocomponente."
                          , new object[] { null });
                }
            }
        }

    }
}
