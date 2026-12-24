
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
    public class TipoDonanteProvider : TipoDonanteSvc
    {
        public override List<TipoDonante> ListarTipoDonante(string codigo, string nombre,  bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonante> rep = new EfRepositorio<TipoDonante>(ctx);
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
                                     a.TipoDonanteId,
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
                                      select new TipoDonante()
                                      {
                                          TipoDonanteId = a.TipoDonanteId,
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
                          , "Error en el metodo:ListarTipoDonante."
                          , new object[] { null });
                }
            }
        }
        public override List<TipoDonante> ListarTipoDonante()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonante> rep = new EfRepositorio<TipoDonante>(ctx);

                    var lista = (from a in rep.Table
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false
                                 orderby a.TipoDonanteId ascending
                                 select new
                                 {
                                     a.TipoDonanteId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado
                                 });       

                    var listaFinal = (from a in lista.ToList()
                                      select new TipoDonante()
                                      {
                                          TipoDonanteId = a.TipoDonanteId,
                                          Nombre = a.Nombre,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarTipoDonante."
                          , new object[] { null });
                }
            }
        }
        public override TipoDonante ObtenerTipoDonante(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonante> rep = new EfRepositorio<TipoDonante>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.TipoDonanteId == id
                                 select new
                                 {
                                     a.TipoDonanteId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new TipoDonante()
                                      {
                                          TipoDonanteId = a.TipoDonanteId,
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
                          , "Error en el metodo:ObtenerTipoDonante."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarTipoDonante(TipoDonante tipoDonante)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonante> rep = new EfRepositorio<TipoDonante>(ctx);

                    if (tipoDonante.TipoDonanteId == 0)
                    {
                        rep.Insert(tipoDonante);

                    }
                    else
                    {
                        var TipoDonante2 = rep.GetById(tipoDonante.TipoDonanteId);
                        TipoDonante2.Nombre = tipoDonante.Nombre;
                        TipoDonante2.FechaModificacion = tipoDonante.FechaModificacion;
                        TipoDonante2.ModificadoPor = tipoDonante.ModificadoPor;
                        rep.Update(TipoDonante2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarTipoDonante."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarTipoDonante(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonante> rep = new EfRepositorio<TipoDonante>(ctx);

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
                          , "Error en el metodo:EliminarTipoDonante."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoTipoDonante(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDonante> rep = new EfRepositorio<TipoDonante>(ctx);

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
                          , "Error en el metodo:CambiarEstadoTipoDonante."
                          , new object[] { null });
                }

            }
        }
    }
}
