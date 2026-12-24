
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
    public class PruebaProvider : PruebaSvc
    {
        public override void RegistrarPruebas(List<int> pruebas, int evaluacionId, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaPostulante> repPostulante = new EfRepositorio<PruebaPostulante>(ctx);

                    var listaPruebas = (from a in repPostulante.Table
                                        where a.EvaluacionId == evaluacionId &&
                                        a.FlagEliminado == false
                                        select a).ToList();
                    foreach (var obj in listaPruebas)
                    { 
                        obj.ModificadoPor = usuario;
                        obj.FlagEliminado = true;
                        obj.FechaModificacion = DateTime.Now;                         
                    }
                    if (pruebas != null)
                    {
                        foreach (var item in pruebas)
                        {
                            ctx.Set<PruebaPostulante>().Add(
                                new PruebaPostulante()
                                {
                                    CreadoPor = usuario,
                                    FechaCreacion = DateTime.Now,
                                    PruebaId = item,
                                    EvaluacionId = evaluacionId,
                                    FlagActivo = true,
                                    FlagEliminado = false
                                }
                                );

                        }
                    }
                    ctx.SaveChanges();

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarPrueba."
                          , new object[] { null });
                }
            }
        }
        public override List<Prueba> ListarPruebaPostulante(int postulanteId, int evaluacionId, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaPostulante> repPostulante = new EfRepositorio<PruebaPostulante>(ctx);
                    IRepositorio<Prueba> rep = new EfRepositorio<Prueba>(ctx);
                    IRepositorio<Correlativo> repCorrelativo = new EfRepositorio<Correlativo>(ctx);
                    //IRepositorio<BSAnalisis> rep3 = new EfRepositorio<BSAnalisis>(ctx);

                    var Ids = (from a in repPostulante.Table
                               where a.FlagEliminado == false &&
                               a.EvaluacionId == evaluacionId
                               select a.PruebaId.Value).ToList();

                    var lista = (from a in rep.Table
                                 join z in repCorrelativo.Table on a.CorrelativoId equals z.CorrelativoId
                                 //join b in repPostulante.Table on a.PruebaId equals b.PruebaId into p1
                                 //from q1 in p1.DefaultIfEmpty()
                                 //join c in rep3.Table on q1.BSAnalisisId equals c.BSAnalisisId into p2
                                 //from q2 in p2.DefaultIfEmpty()
                                 where a.FlagEliminado == false
                                 //q1.BSAnalisisId == analisisId
                                 orderby a.Nombre ascending
                                 select new
                                 {
                                     a.Nombre,
                                     a.PruebaId,
                                     z.CorrelativoId,
                                     z.Prefijo,
                                     z.Ceros,
                                     z.Valor,
                                     Flag = (Ids.Contains(a.PruebaId) ? true : false)

                                 });

                    nroTotalRegistros = lista.Count();

                    var listaFinal = (from a in lista.ToList()
                                      select new Prueba()
                                      {
                                          PruebaId = a.PruebaId,
                                          Nombre = a.Nombre,
                                          Flag = a.Flag,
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
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarPrueba."
                          , new object[] { null });
                }
            }
        }
        public override List<Prueba> ListarPrueba(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Prueba> rep = new EfRepositorio<Prueba>(ctx);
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
                                     a.PruebaId,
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
                                      select new Prueba()
                                      {
                                          PruebaId = a.PruebaId,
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
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarPrueba."
                          , new object[] { null });
                }
            }
        }
        public override Prueba ObtenerPrueba(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Prueba> rep = new EfRepositorio<Prueba>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.PruebaId == id
                                 select new
                                 {
                                     a.PruebaId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Prueba()
                                      {
                                          PruebaId = a.PruebaId,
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
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ObtenerPrueba."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarPrueba(Prueba prueba)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Prueba> rep = new EfRepositorio<Prueba>(ctx);

                    if (prueba.PruebaId == 0)
                    {
                        rep.Insert(prueba);

                    }
                    else
                    {
                        var p = rep.GetById(prueba.PruebaId);
                        p.Nombre = prueba.Nombre;
                        p.FechaModificacion = prueba.FechaModificacion;
                        p.ModificadoPor = prueba.ModificadoPor;
                        rep.Update(p);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarPrueba."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarPrueba(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Prueba> rep = new EfRepositorio<Prueba>(ctx);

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
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:EliminarPrueba."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoPrueba(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Prueba> rep = new EfRepositorio<Prueba>(ctx);

                    var obj = rep.GetById(id);

                    obj.FlagActivo = estado;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:CambiarEstadoPrueba."
                          , new object[] { null });
                }

            }
        }
    }
}
