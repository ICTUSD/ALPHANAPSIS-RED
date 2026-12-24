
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
    public class TipoReposicionProvider : TipoReposicionSvc
    {
        public override List<TipoReposicion> ListarTipoReposicion(string codigo, string nombre,  bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoReposicion> rep = new EfRepositorio<TipoReposicion>(ctx);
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
                                     a.TipoReposicionId,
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
                                      select new TipoReposicion()
                                      {
                                          TipoReposicionId = a.TipoReposicionId,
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
                          , "Error en el metodo:ListarTipoReposicion."
                          , new object[] { null });
                }
            }
        }
        public override TipoReposicion ObtenerTipoReposicion(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoReposicion> rep = new EfRepositorio<TipoReposicion>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.TipoReposicionId == id
                                 select new
                                 {
                                     a.TipoReposicionId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new TipoReposicion()
                                      {
                                          TipoReposicionId = a.TipoReposicionId,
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
                          , "Error en el metodo:ObtenerTipoReposicion."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarTipoReposicion(TipoReposicion tipoReposicion)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoReposicion> rep = new EfRepositorio<TipoReposicion>(ctx);

                    if (tipoReposicion.TipoReposicionId == 0)
                    {
                        rep.Insert(tipoReposicion);

                    }
                    else
                    {
                        var TipoReposicion2 = rep.GetById(tipoReposicion.TipoReposicionId);
                        TipoReposicion2.Nombre = tipoReposicion.Nombre;
                        TipoReposicion2.FechaModificacion = tipoReposicion.FechaModificacion;
                        TipoReposicion2.ModificadoPor = tipoReposicion.ModificadoPor;
                        rep.Update(TipoReposicion2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarTipoReposicion."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarTipoReposicion(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoReposicion> rep = new EfRepositorio<TipoReposicion>(ctx);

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
                          , "Error en el metodo:EliminarTipoReposicion."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoTipoReposicion(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoReposicion> rep = new EfRepositorio<TipoReposicion>(ctx);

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
                          , "Error en el metodo:CambiarEstadoTipoReposicion."
                          , new object[] { null });
                }

            }
        }
    }
}
