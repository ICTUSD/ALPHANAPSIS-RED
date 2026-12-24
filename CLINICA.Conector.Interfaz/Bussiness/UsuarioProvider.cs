
using CLINICA.BancoSangre.Utilitarios;
using CLINICA.Conector.Datos;
using CLINICA.Conector.Entidad;
using CLINICA.Conector.Interfaz.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
namespace CLINICA.Conector.Interfaz.Bussiness
{
    public class UsuarioProvider : UsuarioSvc
    {
        public override List<BIntPrueba> ListarPruebaUsuario(string orden)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BIntPostulante> rep = new EfRepositorio<BIntPostulante>(ctx);
                    IRepositorio<BIntPrueba> repPrueba = new EfRepositorio<BIntPrueba>(ctx);

                    var listaPruebas = (from a in repPrueba.Table
                                        join b in rep.Table on a.BIntPostulanteId equals b.BIntPostulanteId
                                        where b.NumeroOrden == orden
                                        //&& a.EstadoMaglumiId== (int)EstadoMaglumi.PENDIENTE
                                        && b.FlagActivo==true
                                        && a.FlagActivo == true
                                        select a).ToList();

                    return listaPruebas;

                }
                catch (Exception ex)
                {                    
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarPruebaUsuario."
                          , new object[] { null });
                }
            }
        }
        public override BIntPostulante ObtenerUsuario(string orden)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BIntPostulante> rep = new EfRepositorio<BIntPostulante>(ctx);
                    IRepositorio<BIntPrueba> repPrueba = new EfRepositorio<BIntPrueba>(ctx);
                    var usuario = (from a in rep.Table
                                   where a.NumeroOrden == orden
                                   && a.FlagActivo==true
                                   select a).FirstOrDefault();

                    var listaPruebas = (from a in repPrueba.Table
                                        join b in rep.Table on a.BIntPostulanteId equals b.BIntPostulanteId
                                        where b.NumeroOrden == orden
                                            //&& a.EstadoMaglumiId == (int)EstadoMaglumi.PENDIENTE
                                            && b.FlagActivo == true
                                            && a.FlagActivo == true
                                        select a).ToList();

                    usuario.BIntPrueba = listaPruebas;
                    return usuario;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ObtenerUsuario."
                          , new object[] { null });
                }
            }
        }
        public override void CambiarEstadoUsuario(BIntPostulante postulante)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BIntPostulante> rep = new EfRepositorio<BIntPostulante>(ctx);


                    var user = rep.GetById(postulante.BIntPostulanteId);
                    user.FechaModificacion = postulante.FechaModificacion;
                    user.ModificadoPor = postulante.ModificadoPor; 
                    rep.Update(user);

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:CambiarEstadoUsuario."
                          , new object[] { null });
                }
            }
        }
        public override void EnviarTramaUsuario(string orden, string trama)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BIntPostulante> rep = new EfRepositorio<BIntPostulante>(ctx);
                    var usuario = (from a in rep.Table
                                   where a.NumeroOrden == orden
                                   select a).FirstOrDefault();
                    usuario.TramaEnvio = trama;
                    usuario.FechaEnvio = DateTime.Now;
                    usuario.EstadoMaglumiId = (int)EstadoMaglumi.ENVIADO;
                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:EnviarTramaUsuario."
                          , new object[] { null });
                }
            }
        }
        public override void RecibirTramaUsuario(string orden, string trama)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BIntPostulante> rep = new EfRepositorio<BIntPostulante>(ctx);
                    var usuario = (from a in rep.Table
                                   where a.NumeroOrden == orden
                                   select a).FirstOrDefault();
                    usuario.TramaResultado = trama;
                    usuario.FechaModificacion = DateTime.Now;
                    usuario.ModificadoPor = "AUTO";
                    usuario.EstadoInterfaz = 1;
                    usuario.EstadoMaglumiId = (int)EstadoMaglumi.CONRESPUESTA;
                    usuario.FechaProcesamiento = DateTime.Now;

                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RecibirTramaUsuario."
                          , new object[] { null });
                }
            }
        }

        public override void ActualizarPruebas(List<BIntPrueba> pruebas)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var Ids = pruebas.Select(x => x.CodigoUnicoExamen).ToList();
                    IRepositorio<BIntPrueba> repPrueba = new EfRepositorio<BIntPrueba>(ctx);

                    var listaPruebas = (from a in repPrueba.Table
                                        where Ids.Contains(a.CodigoUnicoExamen)
                                        select a).Include("BIntPostulante").ToList();

                    foreach (var item in listaPruebas)
                    {
                        var obj = pruebas.FirstOrDefault(x => x.CodigoUnicoExamen == item.CodigoUnicoExamen);
                        if (obj != null)
                        {
                            item.FechaProcesaMaglumi = obj.FechaProcesaMaglumi;
                            item.ModificadoPor = obj.ModificadoPor;
                            item.ResultadoPrueba = obj.ResultadoPrueba;
                            item.Valor = obj.Valor;
                            item.Unidad = obj.Unidad;
                            item.ValorReferencia = obj.ValorReferencia;
                            item.EstadoInterfaz = obj.EstadoInterfaz;
                            item.FechaModificacion = obj.FechaModificacion;
                            item.FechaProcesamiento = obj.FechaProcesamiento;
                            item.EstadoMaglumiId = (int)EstadoMaglumi.CONRESPUESTA;
                        }
                    }
                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ActualizarPruebas."
                          , new object[] { null });
                }
            }
        }
    }
}
