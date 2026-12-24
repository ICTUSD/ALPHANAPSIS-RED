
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
    public class TipoDonacionProvider : TipoDonacionSvc
    {
        public override List<TipoDonacion> ListarTipoDonacion()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonacion> rep = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep3.Table on a.CorrelativoId equals b.CorrelativoId
                                 where a.FlagActivo ==true &&
                                       a.FlagEliminado==false 
                                 orderby a.Nombre ascending
                                 select  new
                                 {
                                     a.TipoDonacionId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.CorrelativoId,
                                     b.Prefijo,
                                     b.Ceros,
                                     b.Valor
                                 });                    

                    var listaFinal = (from a in lista.ToList()
                                      select new TipoDonacion()
                                      {
                                          TipoDonacionId = a.TipoDonacionId,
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
                          , "Error en el metodo:ListarTipoDonacion."
                          , new object[] { null });
                }
            }
        }
        public override List<TipoDonacion> ListarTipoDonacion(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonacion> rep = new EfRepositorio<TipoDonacion>(ctx);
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
                                     a.TipoDonacionId,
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
                                      select new TipoDonacion()
                                      {
                                          TipoDonacionId = a.TipoDonacionId,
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
                          , "Error en el metodo:ListarTipoDonacion."
                          , new object[] { null });
                }
            }
        }
        public override TipoDonacion ObtenerTipoDonacion(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonacion> rep = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.TipoDonacionId == id
                                 select new
                                 {
                                     a.TipoDonacionId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new TipoDonacion()
                                      {
                                          TipoDonacionId = a.TipoDonacionId,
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
                          , "Error en el metodo:ObtenerTipoDonacion."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarTipoDonacion(TipoDonacion tipoDonacion)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonacion> rep = new EfRepositorio<TipoDonacion>(ctx);

                    if (tipoDonacion.TipoDonacionId == 0)
                    {
                        rep.Insert(tipoDonacion);

                    }
                    else
                    {
                        var TipoDonacion2 = rep.GetById(tipoDonacion.TipoDonacionId);
                        TipoDonacion2.Nombre = tipoDonacion.Nombre;
                        TipoDonacion2.FechaModificacion = tipoDonacion.FechaModificacion;
                        TipoDonacion2.ModificadoPor = tipoDonacion.ModificadoPor;
                        rep.Update(TipoDonacion2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarTipoDonacion."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarTipoDonacion(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonacion> rep = new EfRepositorio<TipoDonacion>(ctx);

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
                          , "Error en el metodo:EliminarTipoDonacion."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoTipoDonacion(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonacion> rep = new EfRepositorio<TipoDonacion>(ctx);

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
                          , "Error en el metodo:CambiarEstadoTipoDonacion."
                          , new object[] { null });
                }

            }
        }
    }
}
