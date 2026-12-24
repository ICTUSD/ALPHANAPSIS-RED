using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class TipoEliminacionHProvider : TipoEliminacionHSvc
    {
        public override List<TipoEliminacionH> ListarTipoEliminacion(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoEliminacionH> rep = new EfRepositorio<TipoEliminacionH>(ctx);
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
                                     a.TipoEliminacionHId,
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
                                      select new TipoEliminacionH()
                                      {
                                          TipoEliminacionHId = a.TipoEliminacionHId,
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
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:ListarTipoEliminacion."
                          , new object[] { null });
                }
            }
        }
        public override TipoEliminacionH ObtenerTipoEliminacion(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoEliminacionH> rep = new EfRepositorio<TipoEliminacionH>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.TipoEliminacionHId == id
                                 select new
                                 {
                                     a.TipoEliminacionHId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new TipoEliminacionH()
                                      {
                                          TipoEliminacionHId = a.TipoEliminacionHId,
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
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:ObtenerTipoEliminacion."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarTipoEliminacion(TipoEliminacionH tipoEliminacion)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoEliminacionH> rep = new EfRepositorio<TipoEliminacionH>(ctx);

                    if (tipoEliminacion.TipoEliminacionHId == 0)
                    {
                        rep.Insert(tipoEliminacion);

                    }
                    else
                    {
                        var TipoEliminacion2 = rep.GetById(tipoEliminacion.TipoEliminacionHId);
                        TipoEliminacion2.Nombre = tipoEliminacion.Nombre;
                        TipoEliminacion2.FechaModificacion = tipoEliminacion.FechaModificacion;
                        TipoEliminacion2.ModificadoPor = tipoEliminacion.ModificadoPor;
                        rep.Update(TipoEliminacion2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:RegistrarTipoEliminacion."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarTipoEliminacion(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoEliminacionH> rep = new EfRepositorio<TipoEliminacionH>(ctx);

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
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:EliminarTipoEliminacion."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoTipoEliminacion(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoEliminacionH> rep = new EfRepositorio<TipoEliminacionH>(ctx);

                    var obj = rep.GetById(id);

                    obj.FlagActivo = estado;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:CambiarEstadoTipoEliminacion."
                          , new object[] { null });
                }

            }
        }

        public override List<TipoEliminacionH> ListarTipoEliminacion()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoEliminacionH> repTipoEliminacion = new EfRepositorio<TipoEliminacionH>(ctx);

                    var lista = (from a in repTipoEliminacion.Table
                                 where a.FlagActivo == true
                                 && a.FlagEliminado == false
                                 orderby a.Nombre descending
                                 select new
                                 {
                                     a.TipoEliminacionHId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     a.CreadoPor,
                                     a.FechaCreacion,
                                     a.ModificadoPor,
                                     a.FechaModificacion
                                 }).ToList().Select(a => new TipoEliminacionH()
                                 {
                                     TipoEliminacionHId = a.TipoEliminacionHId,
                                     Nombre = a.Nombre,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     FechaCreacion = a.FechaCreacion,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion
                                 }).ToList();




                    return lista;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:ListarTipoEliminacion."
                          , new object[] { null });
                }
            }
        }

        public override List<ListarTipoEliminacion> ListarTipoEliminacionHemoAlm()
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    var data = ctx.Database.SqlQuery<ListarTipoEliminacion>("[sp_ListarHemoEliAlm]").ToList();

                    return data;


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:ListarTipoEliminacionHemoAlm."
                          , new object[] { null });
                }
            }
        }
        public override List<ListarTipoEliminacion> ListarTipoEliminacionHemoFracc()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var data = ctx.Database.SqlQuery<ListarTipoEliminacion>("[sp_ListarHemoEliFracc]").ToList();

                    return data;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:ListarTipoEliminacionHemoFracc."
                          , new object[] { null });
                }
            }
        }
    }
}
