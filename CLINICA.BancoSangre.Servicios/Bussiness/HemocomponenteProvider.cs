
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
    public class HemocomponenteProvider : HemocomponenteSvc
    {
        public override List<Hemocomponente> ListarHemocomponente()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Hemocomponente> rep = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep3.Table on a.CorrelativoId equals b.CorrelativoId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false
                                 orderby a.Nombre ascending
                                 select new
                                 {
                                     a.HemocomponenteId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.CorrelativoId,
                                     b.Prefijo,
                                     b.Ceros,
                                     b.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Hemocomponente()
                                      {
                                          HemocomponenteId = a.HemocomponenteId,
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
                          , "Error en el metodo:ListarFactor."
                          , new object[] { null });
                }
            }
        }
        public override List<Hemocomponente> ListarHemocomponente(string codigo, string nombre,  bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Hemocomponente> rep = new EfRepositorio<Hemocomponente>(ctx);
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
                                     a.HemocomponenteId,
                                     a.Nombre,
                                     a.Vigencia,
                                     a.Abreviatura,
                                     a.Aferesis,
                                     a.Crioprecipitado,
                                     a.Plasma,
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
                                      select new Hemocomponente()
                                      {
                                          HemocomponenteId = a.HemocomponenteId,
                                          Nombre = a.Nombre,
                                          Vigencia = a.Vigencia,
                                          Abreviatura = a.Abreviatura,
                                          Aferesis = a.Aferesis,
                                          Crioprecipitado = a.Crioprecipitado,
                                          Plasma = a.Plasma,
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
                    throw new ClinicaException(ExceptionIds.ErrorHemocomponente
                          , "Error en el metodo:ListarHemocomponente."
                          , new object[] { null });
                }
            }
        }
        public override Hemocomponente ObtenerHemocomponente(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Hemocomponente> rep = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.HemocomponenteId == id
                                 select new
                                 {
                                     a.HemocomponenteId,
                                     a.Nombre,
                                     a.Valor,
                                     a.Vigencia,
                                     a.Abreviatura,
                                     a.Aferesis,
                                     a.Crioprecipitado,
                                     a.Plasma,
                                     a.SalidaCompleta,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     ValorCorrelativo = c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Hemocomponente()
                                      {
                                          HemocomponenteId = a.HemocomponenteId,
                                          Nombre = a.Nombre,
                                          Vigencia = a.Vigencia,
                                          Valor = a.Valor,
                                          Abreviatura = a.Abreviatura,
                                          Aferesis = a.Aferesis,
                                          Crioprecipitado = a.Crioprecipitado,
                                          Plasma = a.Plasma,
                                          SalidaCompleta = a.SalidaCompleta,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          Correlativo = new Correlativo()
                                          {
                                              CorrelativoId = a.CorrelativoId,
                                              Prefijo = a.Prefijo,
                                              Ceros = a.Ceros,
                                              Valor = a.ValorCorrelativo
                                          }
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorHemocomponente
                          , "Error en el metodo:ObtenerHemocomponente."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarHemocomponente(Hemocomponente hemocomponente)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Hemocomponente> rep = new EfRepositorio<Hemocomponente>(ctx);

                    if (hemocomponente.HemocomponenteId == 0)
                    {
                        rep.Insert(hemocomponente);

                    }
                    else
                    {
                        var Hemocomponente2 = rep.GetById(hemocomponente.HemocomponenteId);
                        Hemocomponente2.Nombre = hemocomponente.Nombre;
                        Hemocomponente2.Vigencia = hemocomponente.Vigencia;
                        Hemocomponente2.FechaModificacion = hemocomponente.FechaModificacion;
                        Hemocomponente2.ModificadoPor = hemocomponente.ModificadoPor;
                        Hemocomponente2.Valor = hemocomponente.Valor;
                        Hemocomponente2.Abreviatura = hemocomponente.Abreviatura;
                        Hemocomponente2.Importe = hemocomponente.Importe;
                        Hemocomponente2.Aferesis = hemocomponente.Aferesis;
                        Hemocomponente2.Crioprecipitado = hemocomponente.Crioprecipitado;
                        Hemocomponente2.Plasma = hemocomponente.Plasma;
                        Hemocomponente2.SalidaCompleta = hemocomponente.SalidaCompleta;
                        rep.Update(Hemocomponente2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorHemocomponente
                          , "Error en el metodo:RegistrarHemocomponente."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarHemocomponente(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Hemocomponente> rep = new EfRepositorio<Hemocomponente>(ctx);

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
                    throw new ClinicaException(ExceptionIds.ErrorHemocomponente
                          , "Error en el metodo:EliminarHemocomponente."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoHemocomponente(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Hemocomponente> rep = new EfRepositorio<Hemocomponente>(ctx);

                    var obj = rep.GetById(id);

                    obj.FlagActivo = estado;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorHemocomponente
                          , "Error en el metodo:CambiarEstadoHemocomponente."
                          , new object[] { null });
                }

            }
        }
    }
}
