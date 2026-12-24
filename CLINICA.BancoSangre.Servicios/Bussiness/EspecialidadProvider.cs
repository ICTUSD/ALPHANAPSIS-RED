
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
    public class EspecialidadProvider : EspecialidadSvc
    {
        public override List<Especialidad> ListarEspecialidad()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Especialidad> rep = new EfRepositorio<Especialidad>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep3.Table on a.CorrelativoId equals b.CorrelativoId
                                 where a.FlagActivo ==true &&
                                       a.FlagEliminado==false  
                                 orderby a.Nombre ascending
                                 select  new
                                 {
                                     a.EspecialidadId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.CorrelativoId,
                                     b.Prefijo,
                                     b.Ceros,
                                     b.Valor
                                 });
                     
                    var listaFinal = (from a in lista.ToList()
                                      select new Especialidad()
                                      {
                                          EspecialidadId = a.EspecialidadId,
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
                          , "Error en el metodo:ListarEspecialidad."
                          , new object[] { null });
                }
            }
        }
        public override List<Especialidad> ListarEspecialidad(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Especialidad> rep = new EfRepositorio<Especialidad>(ctx);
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
                                     a.EspecialidadId,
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
                                      select new Especialidad()
                                      {
                                          EspecialidadId = a.EspecialidadId,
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
                          , "Error en el metodo:ListarEspecialidad."
                          , new object[] { null });
                }
            }
        }
        public override Especialidad ObtenerEspecialidad(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Especialidad> rep = new EfRepositorio<Especialidad>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.EspecialidadId == id
                                 select new
                                 {
                                     a.EspecialidadId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Especialidad()
                                      {
                                          EspecialidadId = a.EspecialidadId,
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
                          , "Error en el metodo:ObtenerEspecialidad."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarEspecialidad(Especialidad especialidad)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Especialidad> rep = new EfRepositorio<Especialidad>(ctx);

                    if (especialidad.EspecialidadId == 0)
                    {
                        rep.Insert(especialidad);

                    }
                    else
                    {
                        var Especialidad2 = rep.GetById(especialidad.EspecialidadId);
                        Especialidad2.Nombre = especialidad.Nombre;
                        Especialidad2.FechaModificacion = especialidad.FechaModificacion;
                        Especialidad2.ModificadoPor = especialidad.ModificadoPor;
                        rep.Update(Especialidad2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarEspecialidad."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarEspecialidad(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Especialidad> rep = new EfRepositorio<Especialidad>(ctx);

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
                          , "Error en el metodo:EliminarEspecialidad."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoEspecialidad(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Especialidad> rep = new EfRepositorio<Especialidad>(ctx);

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
                          , "Error en el metodo:CambiarEstadoEspecialidad."
                          , new object[] { null });
                }

            }
        }
    }
}
