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
    public class ConsultorioProvider: ConsultorioSvc
    {
        public override List<Consultorio> ListarConsultorio()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Consultorio> rep = new EfRepositorio<Consultorio>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep3.Table on a.CorrelativoId equals b.CorrelativoId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false 
                                 orderby a.Nombre ascending
                                 select new
                                 {
                                     a.ConsultorioId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.CorrelativoId,
                                     b.Prefijo,
                                     b.Ceros,
                                     b.Valor
                                 });                    

                    var listaFinal = (from a in lista.ToList()
                                      select new Consultorio()
                                      {
                                          ConsultorioId = a.ConsultorioId,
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
                          , "Error en el metodo:ListarConsultorio."
                          , new object[] { null });
                }
            }
        }
        public override List<Consultorio> ListarConsultorio(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Consultorio> rep = new EfRepositorio<Consultorio>(ctx);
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
                                     a.ConsultorioId,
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
                                      select new Consultorio()
                                      {
                                          ConsultorioId = a.ConsultorioId,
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
                          , "Error en el metodo:ListarConsultorio."
                          , new object[] { null });
                }
            }
        }
        public override Consultorio ObtenerConsultorio(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Consultorio> rep = new EfRepositorio<Consultorio>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where a.ConsultorioId == id
                                 select new
                                 {
                                     a.ConsultorioId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Consultorio()
                                      {
                                          ConsultorioId = a.ConsultorioId,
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
                          , "Error en el metodo:ObtenerConsultorio."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarConsultorio(Consultorio consultorio)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Consultorio> rep = new EfRepositorio<Consultorio>(ctx);

                    if (consultorio.ConsultorioId == 0)
                    {
                        rep.Insert(consultorio);

                    }
                    else
                    {
                        var Consultorio2 = rep.GetById(consultorio.ConsultorioId);
                        Consultorio2.Nombre = consultorio.Nombre;
                        Consultorio2.FechaModificacion = consultorio.FechaModificacion;
                        Consultorio2.ModificadoPor = consultorio.ModificadoPor;
                        rep.Update(Consultorio2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarConsultorio."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarConsultorio(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Consultorio> rep = new EfRepositorio<Consultorio>(ctx);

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
                          , "Error en el metodo:EliminarConsultorio."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoConsultorio(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Consultorio> rep = new EfRepositorio<Consultorio>(ctx);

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
                          , "Error en el metodo:CambiarEstadoConsultorio."
                          , new object[] { null });
                }

            }
        }

        public override List<Procedencia> ListarProcedencia()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Procedencia> rep = new EfRepositorio<Procedencia>(ctx);

                    var lista = (from a in rep.Table
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false
                                 orderby a.Nombre ascending
                                 select new
                                 {
                                     a.ProcedenciaId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Procedencia()
                                      {
                                          ProcedenciaId = a.ProcedenciaId,
                                          Nombre = a.Nombre,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarProcedencia."
                          , new object[] { null });
                }
            }
        }
        public override List<Procedencia> ListarProcedencia(string codigo, string nombre, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Procedencia> rep = new EfRepositorio<Procedencia>(ctx);

                    var lista = (from a in rep.Table
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       (string.IsNullOrEmpty(nombre) && string.IsNullOrEmpty(codigo)
                                        || (!string.IsNullOrEmpty(nombre) && a.Nombre.ToUpper().Contains(nombre.ToUpper()))
                                        || (!string.IsNullOrEmpty(codigo) && a.ProcedenciaId.ToString().Contains(codigo)))
                                 orderby a.Nombre ascending
                                 select new
                                 {
                                     a.ProcedenciaId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Procedencia()
                                      {
                                          ProcedenciaId = a.ProcedenciaId,
                                          Nombre = a.Nombre,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarProcedencia."
                          , new object[] { null });
                }
            }
        }
        public override Procedencia ObtenerProcedencia(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Procedencia> rep = new EfRepositorio<Procedencia>(ctx);

                    var lista = (from a in rep.Table
                                 where a.ProcedenciaId == id
                                 select new
                                 {
                                     a.ProcedenciaId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Procedencia()
                                      {
                                          ProcedenciaId = a.ProcedenciaId,
                                          Nombre = a.Nombre,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ObtenerProcedencia."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarProcedencia(Procedencia Procedencia)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Procedencia> rep = new EfRepositorio<Procedencia>(ctx);

                    if (Procedencia.ProcedenciaId == 0)
                    {
                        rep.Insert(Procedencia);

                    }
                    else
                    {
                        var Procedencia2 = rep.GetById(Procedencia.ProcedenciaId);
                        Procedencia2.Nombre = Procedencia.Nombre;
                        Procedencia2.FechaModificacion = Procedencia.FechaModificacion;
                        Procedencia2.ModificadoPor = Procedencia.ModificadoPor;
                        rep.Update(Procedencia2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarProcedencia."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarProcedencia(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Procedencia> rep = new EfRepositorio<Procedencia>(ctx);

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
                          , "Error en el metodo:EliminarProcedencia."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoProcedencia(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Procedencia> rep = new EfRepositorio<Procedencia>(ctx);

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
                          , "Error en el metodo:CambiarEstadoProcedencia."
                          , new object[] { null });
                }

            }
        }
    }
}
