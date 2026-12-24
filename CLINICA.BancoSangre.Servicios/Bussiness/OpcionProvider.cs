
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
    public class OpcionProvider : OpcionSvc
    {
        public override List<Opcion> ListarOpciones(int UsuarioId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Opcion> repOpcion = new EfRepositorio<Opcion>(ctx);
                    IRepositorio<OpcionUsuario> repOpcionUsuario = new EfRepositorio<OpcionUsuario>(ctx);

                    var lista = (from a in repOpcion.Table
                                 join b in repOpcionUsuario.Table on a.OpcionId equals b.OpcionId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       b.FlagActivo == true &&
                                       b.FlagEliminado == false &&
                                       b.UsuarioId == UsuarioId
                                 select a).ToList();
                    return lista;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarOpciones."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarOpcionUsuario(List<int> listaOpciones, int UsuarioId, string usuarioActual)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    //IRepositorio<OpcionUsuario> repOpcionUsuario = new EfRepositorio<OpcionUsuario>(ctx);

                    var lista = (from a in ctx.Set<OpcionUsuario>()
                                 where a.UsuarioId == UsuarioId &&
                                 a.FlagActivo == true &&
                                 a.FlagEliminado == false
                                 select a.OpcionUsuarioId).ToList();

                    foreach (var opcion in lista)
                    {
                        var obj = ctx.Set<OpcionUsuario>().FirstOrDefault(p => p.OpcionUsuarioId == opcion);
                        obj.FlagActivo = false;
                        obj.FlagEliminado = true;
                        obj.FechaModificacion = DateTime.Now;
                        obj.ModificadoPor = usuarioActual;
                    }
                    if (listaOpciones != null)
                    {
                        foreach (var opcion in listaOpciones)
                        {
                            ctx.Set<OpcionUsuario>().Add(
                                new OpcionUsuario()
                                {
                                    UsuarioId = UsuarioId,
                                    OpcionId = opcion,
                                    CreadoPor = usuarioActual,
                                    FechaCreacion = DateTime.Now,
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
                          , "Error en el metodo:RegistrarOpcionUsuario."
                          , new object[] { null });
                }
            }
        }
        public override List<OpcionUsuario> ListarOpcionesUsuario(int UsuarioId, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Opcion> repOpcion = new EfRepositorio<Opcion>(ctx);
                    IRepositorio<OpcionUsuario> repOpcionUsuario = new EfRepositorio<OpcionUsuario>(ctx);

                    var lista1 = (from a in repOpcion.Table
                                  join b in repOpcionUsuario.Table on a.OpcionId equals b.OpcionId.Value
                                  where a.FlagActivo == true &&
                                        a.FlagEliminado == false &&
                                        b.FlagActivo == true &&
                                        b.FlagEliminado == false &&
                                        b.UsuarioId == UsuarioId                                  
                                  select new
                                  {
                                      a.OpcionId,
                                      a.Etiqueta,
                                      a.Url,
                                      a.ParentId,
                                      a.Orden,
                                      a.FlagActivo,
                                      a.FlagEliminado,
                                      a.CreadoPor,
                                      a.FechaCreacion,
                                      a.ModificadoPor,
                                      a.FechaModificacion,
                                      OpcionUsuarioId = b.OpcionUsuarioId
                                  }).ToList().Select(m => new OpcionUsuario()
                                  {
                                      Opcion = new Opcion()
                                      {
                                          OpcionId = m.OpcionId,
                                          Etiqueta = m.Etiqueta,
                                          Url = m.Url,
                                          ParentId = m.ParentId,
                                          Orden = m.Orden,
                                          FlagActivo = m.FlagActivo,
                                          FlagEliminado = m.FlagEliminado,
                                          CreadoPor = m.CreadoPor,
                                          FechaCreacion = m.FechaCreacion,
                                          ModificadoPor = m.ModificadoPor,
                                          FechaModificacion = m.FechaModificacion
                                      },
                                      OpcionUsuarioId = m.OpcionUsuarioId
                                  }).ToList();





                    var lista2 = (from a in repOpcion.Table
                                  where a.FlagActivo == true &&
                                        a.FlagEliminado == false
                                  select new
                                  {
                                      a.OpcionId,
                                      a.Etiqueta,
                                      a.Url,
                                      a.ParentId,
                                      a.Orden,
                                      a.FlagActivo,
                                      a.FlagEliminado,
                                      a.CreadoPor,
                                      a.FechaCreacion,
                                      a.ModificadoPor,
                                      a.FechaModificacion,
                                      OpcionUsuarioId = 0
                                  }).ToList().Select(m => new OpcionUsuario()
                                  {
                                      Opcion = new Opcion()
                                      {
                                          OpcionId = m.OpcionId,
                                          Etiqueta = m.Etiqueta,
                                          Url = m.Url,
                                          ParentId = m.ParentId,
                                          Orden = m.Orden,
                                          FlagActivo = m.FlagActivo,
                                          FlagEliminado = m.FlagEliminado,
                                          CreadoPor = m.CreadoPor,
                                          FechaCreacion = m.FechaCreacion,
                                          ModificadoPor = m.ModificadoPor,
                                          FechaModificacion = m.FechaModificacion
                                      },
                                      OpcionUsuarioId = m.OpcionUsuarioId
                                  }).ToList();


                    var lista3 = lista2.Select(m => new OpcionUsuario()
                    {
                        Opcion = new Opcion()
                        {
                            OpcionId = m.Opcion.OpcionId,
                            Etiqueta = m.Opcion.Etiqueta,
                            Url = m.Opcion.Url,
                            ParentId = m.Opcion.ParentId,
                            Orden = m.Opcion.Orden,
                            FlagActivo = m.Opcion.FlagActivo,
                            FlagEliminado = m.Opcion.FlagEliminado,
                            CreadoPor = m.Opcion.CreadoPor,
                            FechaCreacion = m.Opcion.FechaCreacion,
                            ModificadoPor = m.Opcion.ModificadoPor,
                            FechaModificacion = m.Opcion.FechaModificacion
                        },
                        OpcionUsuarioId = (lista1.Count(p => p.Opcion.OpcionId == m.Opcion.OpcionId))
                    }).ToList();

                    nroTotalRegistros = lista3.Count();
                    return lista3;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarOpcionesUsuario."
                          , new object[] { null });
                }
            }
        }
    }
}
