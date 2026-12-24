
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
    public class TipoInstruccionProvider : TipoInstruccionSvc
    {
        public override List<TipoInstruccion> ListarTipoInstruccion(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoInstruccion> rep = new EfRepositorio<TipoInstruccion>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep3.Table on a.CorrelativoId equals b.CorrelativoId
                                 where a.FlagActivo ==true &&
                                       a.FlagEliminado==false &&
                                       (string.IsNullOrEmpty(nombre) && string.IsNullOrEmpty(codigo)
                                        || (!string.IsNullOrEmpty(nombre) && a.Nombre.ToUpper().Contains(nombre.ToUpper()))
                                        || (!string.IsNullOrEmpty(codigo) && (b.Prefijo + b.Ceros + b.Valor.ToString()).ToUpper().Contains(codigo.ToUpper())))
                                 orderby a.Nombre ascending
                                 select  new
                                 {
                                     a.TipoInstruccionId,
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
                                      select new TipoInstruccion()
                                      {
                                          TipoInstruccionId = a.TipoInstruccionId,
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
                          , "Error en el metodo:ListarTipoInstruccion."
                          , new object[] { null });
                }
            }
        }
        public override TipoInstruccion ObtenerTipoInstruccion(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoInstruccion> rep = new EfRepositorio<TipoInstruccion>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.TipoInstruccionId == id
                                 select new
                                 {
                                     a.TipoInstruccionId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new TipoInstruccion()
                                      {
                                          TipoInstruccionId = a.TipoInstruccionId,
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
                          , "Error en el metodo:ObtenerTipoInstruccion."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarTipoInstruccion(TipoInstruccion tipoInstruccion)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoInstruccion> rep = new EfRepositorio<TipoInstruccion>(ctx);

                    if (tipoInstruccion.TipoInstruccionId == 0)
                    {
                        rep.Insert(tipoInstruccion);

                    }
                    else
                    {
                        var TipoInstruccion2 = rep.GetById(tipoInstruccion.TipoInstruccionId);
                        TipoInstruccion2.Nombre = tipoInstruccion.Nombre;
                        TipoInstruccion2.FechaModificacion = tipoInstruccion.FechaModificacion;
                        TipoInstruccion2.ModificadoPor = tipoInstruccion.ModificadoPor;
                        rep.Update(TipoInstruccion2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarTipoInstruccion."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarTipoInstruccion(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoInstruccion> rep = new EfRepositorio<TipoInstruccion>(ctx);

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
                          , "Error en el metodo:EliminarTipoInstruccion."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoTipoInstruccion(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoInstruccion> rep = new EfRepositorio<TipoInstruccion>(ctx);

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
                          , "Error en el metodo:CambiarEstadoTipoInstruccion."
                          , new object[] { null });
                }

            }
        }
    }
}
