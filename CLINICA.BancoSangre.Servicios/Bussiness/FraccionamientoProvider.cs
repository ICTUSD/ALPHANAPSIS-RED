
using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class FraccionamientoProvider : FraccionamientoSvc
    {
        public override List<int> ListarAniosFraccionamiento()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSFraccionamiento> rep = new EfRepositorio<BSFraccionamiento>(ctx);
                    return rep.Table
                        .Where(p => p.FlagActivo == true && p.FlagEliminado == false)
                        .Select(p => p.FechaCreacion.Year)
                        .Distinct()
                        .OrderByDescending(anio => anio)
                        .ToList();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante,
                        "Error en el metodo:ListarAniosFraccionamiento.",
                        new object[] { null });
                }
            }
        }

        public override List<int> ListarMesesFraccionamiento(int? anio)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSFraccionamiento> rep = new EfRepositorio<BSFraccionamiento>(ctx);
                    return rep.Table
                        .Where(p => p.FlagActivo == true &&
                                    p.FlagEliminado == false &&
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
                        "Error en el metodo:ListarMesesFraccionamiento.",
                        new object[] { null });
                }
            }
        }

        public override List<BSFraccionamiento> ListarFraccionamiento()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    var lista = (from a in repFraccionamiento.Table
                                 join b in repHemocomponente.Table on a.HemocomponenteId equals b.HemocomponenteId
                                 where a.FlagActivo == true &&
                                 a.FlagEliminado == false
                                 select new
                                 {
                                     BSFraccionamientoId = a.BSFraccionamientoId,
                                     BSAnalisisId = a.BSAnalisisId,
                                     HemocomponenteId = a.HemocomponenteId,
                                     Valor = a.Valor,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     FechaCreacion = a.FechaCreacion,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion,
                                     NroBolsaHemo = a.NroBolsaHemo,
                                     FechaVencimiento = a.FechaVencimiento,
                                     b.Nombre,
                                     b.Abreviatura

                                 });

                    var listaFinal = lista.ToList().Select(a => new BSFraccionamiento()
                    {
                        BSFraccionamientoId = a.BSFraccionamientoId,
                        BSAnalisisId = a.BSAnalisisId,
                        HemocomponenteId = a.HemocomponenteId,
                        Valor = a.Valor,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        CreadoPor = a.CreadoPor,
                        FechaCreacion = a.FechaCreacion,
                        ModificadoPor = a.ModificadoPor,
                        FechaModificacion = a.FechaModificacion,
                        NroBolsaHemo = a.NroBolsaHemo,
                        FechaVencimiento = a.FechaVencimiento,
                        Hemocomponente = new Hemocomponente()
                        {
                            Nombre = a.Nombre,
                            Abreviatura = a.Abreviatura
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarFraccionamiento."
                          , new object[] { null });
                }
            }
        }

        public override List<BSFraccionamiento> ListarFraccionamiento(int? HemocomponenteId,string estado, int? anio, int? mes, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<Correlativo> repCorrelativo = new EfRepositorio<Correlativo>(ctx);

                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista = (from a in repFraccionamiento.Table                                 
                                 join b in repHemocomponente.Table on a.HemocomponenteId equals b.HemocomponenteId
                                 join c in repCorrelativo.Table on b.CorrelativoId equals c.CorrelativoId
                                 join d in repAnalisis.Table on a.BSAnalisisId equals d.BSAnalisisId
                                 join e in repEvaluacion.Table on d.BSAnalisisId equals e.BSAnalisisId
                                 join f in repAlmRegistro.Table on e.EvaluacionId equals f.EvaluacionId
                                 where a.FlagActivo == true &&
                                 a.FlagEliminado == false &&
                                 e.BSAnalisisId == f.BSAnalisisId &&
                                 a.BSFraccionamientoId == f.BSFraccionamientoId &&
                                 (anio == null || a.FechaCreacion.Year == anio) &&
                                 (mes == null || a.FechaCreacion.Month == mes) &&
                                 (HemocomponenteId==null || b.HemocomponenteId== HemocomponenteId)
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     BSFraccionamientoId = a.BSFraccionamientoId,
                                     BSAnalisisId = a.BSAnalisisId,
                                     HemocomponenteId = a.HemocomponenteId,
                                     Valor = a.Valor,
                                     FlagActivo = f.FlagActivo,
                                     FlagEliminado = f.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     FechaCreacion = a.FechaCreacion,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion,
                                     NroBolsaHemo = a.NroBolsaHemo,
                                     FechaVencimiento = a.FechaVencimiento,
                                     e.NumeroLoteDonante,
                                     //e.NumeroLoteTemporal,
                                     f.MotivoEliminacion,
                                     b.Nombre,
                                     b.Abreviatura,
                                     b.Vigencia,

                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     ValorC = c.Valor
                                 });

                    var fechaActual = DateTime.Now;
                    fechaActual = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day);
                    fechaActual = fechaActual.AddHours(23).AddMinutes(59);

                    if (estado == "Vigente")
                    {
                        lista = lista.Where(p => p.FechaVencimiento >= fechaActual).OrderBy(p=>p.FechaCreacion);
                    }
                    else if (estado == "Vencido")
                    {
                        lista = lista.Where(p => p.FechaVencimiento < fechaActual).OrderBy(p => p.FechaCreacion);
                    }

                        nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);


                    var listaFinal = lista.ToList().Select(a => new BSFraccionamiento()
                    {
                        BSFraccionamientoId = a.BSFraccionamientoId,
                        BSAnalisisId = a.BSAnalisisId,
                        HemocomponenteId = a.HemocomponenteId,
                        Valor = a.Valor,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        CreadoPor = a.CreadoPor,
                        FechaCreacion = a.FechaCreacion,
                        ModificadoPor = a.ModificadoPor,
                        FechaModificacion = a.FechaModificacion,
                        NroBolsaHemo = a.NroBolsaHemo,
                        FechaVencimiento = a.FechaVencimiento,
                        NroLote = a.NumeroLoteDonante, //== null ? a.NumeroLoteTemporal : a.NumeroLoteDonante,
                        MotivoEliminacion = a.MotivoEliminacion,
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
                                Valor = a.ValorC
                            }
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarFraccionamiento."
                          , new object[] { null });
                }
            }
        }
    }
}
