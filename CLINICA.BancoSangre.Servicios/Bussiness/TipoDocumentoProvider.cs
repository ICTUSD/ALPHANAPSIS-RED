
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
    public class TipoDocumentoProvider : TipoDocumentoSvc
    {
        public override List<TipoDocumento> ListarTipoDocumento()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDocumento> rep = new EfRepositorio<TipoDocumento>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep3.Table on a.CorrelativoId equals b.CorrelativoId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false 
                                 orderby a.Nombre ascending
                                 select new
                                 {
                                     a.TipoDocumentoId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.CorrelativoId,
                                     b.Prefijo,
                                     b.Ceros,
                                     b.Valor
                                 });                    

                    var listaFinal = (from a in lista.ToList()
                                      select new TipoDocumento()
                                      {
                                          TipoDocumentoId = a.TipoDocumentoId,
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
                          , "Error en el metodo:ListarTipoDocumento."
                          , new object[] { null });
                }
            }
        }
        
       
        public override List<TipoDocumento> ListarTipoDocumento(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDocumento> rep = new EfRepositorio<TipoDocumento>(ctx);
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
                                     a.TipoDocumentoId,
                                     a.Nombre,
                                     a.Longitud,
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
                                      select new TipoDocumento()
                                      {
                                          TipoDocumentoId = a.TipoDocumentoId,
                                          Nombre = a.Nombre,
                                          Longitud = a.Longitud,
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
                          , "Error en el metodo:ListarTipoDocumento."
                          , new object[] { null });
                }
            }
        }
        public override TipoDocumento ObtenerTipoDocumento(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDocumento> rep = new EfRepositorio<TipoDocumento>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.TipoDocumentoId == id
                                 select new
                                 {
                                     a.TipoDocumentoId,
                                     a.Nombre,
                                     a.Longitud,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new TipoDocumento()
                                      {
                                          TipoDocumentoId = a.TipoDocumentoId,
                                          Nombre = a.Nombre,
                                          Longitud = a.Longitud,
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
                          , "Error en el metodo:ObtenerTipoDocumento."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarTipoDocumento(TipoDocumento tipoDocumento)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDocumento> rep = new EfRepositorio<TipoDocumento>(ctx);

                    if (tipoDocumento.TipoDocumentoId == 0)
                    {
                        rep.Insert(tipoDocumento);

                    }
                    else
                    {
                        var TipoDocumento2 = rep.GetById(tipoDocumento.TipoDocumentoId);
                        TipoDocumento2.Nombre = tipoDocumento.Nombre;
                        TipoDocumento2.Longitud = tipoDocumento.Longitud;
                        TipoDocumento2.FechaModificacion = tipoDocumento.FechaModificacion;
                        TipoDocumento2.ModificadoPor = tipoDocumento.ModificadoPor;
                        rep.Update(TipoDocumento2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarTipoDocumento."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarTipoDocumento(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDocumento> rep = new EfRepositorio<TipoDocumento>(ctx);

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
                          , "Error en el metodo:EliminarTipoDocumento."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoTipoDocumento(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoDocumento> rep = new EfRepositorio<TipoDocumento>(ctx);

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
                          , "Error en el metodo:CambiarEstadoTipoDocumento."
                          , new object[] { null });
                }

            }
        }
    }
}
