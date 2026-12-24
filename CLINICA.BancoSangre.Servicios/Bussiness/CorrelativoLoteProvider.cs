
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
    public class CorrelativoLoteProvider : CorrelativoLoteSvc
    {
        public override CorrelativoLoteDonante ObtenerCorrelativoLoteDonante(string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteDonante> repCorrelativo = new EfRepositorio<CorrelativoLoteDonante>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where  a.Fecha.Year == fechaActual.Year
                                             orderby a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;


                    var correlativo = new CorrelativoLoteDonante()
                    {
                        Valor = nuevoValor,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        Fecha=DateTime.Now,
                        FlagEliminado = false
                    };
                    repCorrelativo.Insert(correlativo);
                    #endregion
                    return correlativo;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteDonante
                          , "Error en el metodo:ObtenerCorrelativoLoteDonante."
                          , new object[] { null });
                }
            }
        }
        public override CorrelativoLoteDonante ObtenerCorrelativoLoteDonanteHD(string usuario, int? tipoDonanteId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteDonante> repCorrelativo = new EfRepositorio<CorrelativoLoteDonante>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where a.Fecha.Year == fechaActual.Year && a.TipoDonanteId == tipoDonanteId
                                             orderby a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;

                    var correlativo = new CorrelativoLoteDonante()
                    {
                        Valor = nuevoValor,
                        TipoDonanteId = tipoDonanteId,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        Fecha = DateTime.Now,
                        FlagEliminado = false
                    };

                    repCorrelativo.Insert(correlativo);

                    #endregion
                    return correlativo;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteDonante
                          , "Error en el metodo:ObtenerCorrelativoLoteDonante."
                          , new object[] { null });
                }
            }
        }
        public override int ObtenerCorrelativoLoteDonante()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteDonante> repCorrelativo = new EfRepositorio<CorrelativoLoteDonante>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where  a.Fecha.Year == fechaActual.Year
                                             orderby a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    var year = fechaActual.Year;

                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;
                
                    //var dato = year.ToString() + nuevoValor.ToString();

                    #endregion
                    return nuevoValor;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteDonante
                          , "Error en el metodo:ObtenerCorrelativoLoteDonante."
                          , new object[] { null });
                }
            }
        }
        public override int ObtenerCorrelativoLoteDonanteHD(int? tipoDonanteId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteDonante> repCorrelativo = new EfRepositorio<CorrelativoLoteDonante>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where a.Fecha.Year == fechaActual.Year && a.TipoDonanteId == tipoDonanteId
                                             orderby a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    var year = fechaActual.Year;

                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;

                    //var dato = year.ToString() + nuevoValor.ToString();

                    #endregion
                    return nuevoValor;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteDonante
                          , "Error en el metodo:ObtenerCorrelativoLoteDonante."
                          , new object[] { null });
                }
            }
        }
        public override CorrelativoLoteDonante ObtenerCorrelativoLoteDonante(string usuario, bool esCorrelativo, string codDonante)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteDonante> repCorrelativo = new EfRepositorio<CorrelativoLoteDonante>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where a.Fecha.Year == fechaActual.Year
                                             orderby a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;

                    try
                    {
                        if (!esCorrelativo)
                            nuevoValor = Convert.ToInt32(codDonante);
                    }
                    catch { }

                    var correlativo = new CorrelativoLoteDonante()
                    {
                        Valor = nuevoValor,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        Fecha = DateTime.Now,
                        FlagEliminado = false
                    };
                    repCorrelativo.Insert(correlativo);
                    #endregion
                    return correlativo;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteDonante
                          , "Error en el metodo:ObtenerCorrelativoLoteDonante."
                          , new object[] { null });
                }
            }
        }
        public override CorrelativoLoteCandidato ObtenerCorrelativoLoteCandidato(string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteCandidato> repCorrelativo = new EfRepositorio<CorrelativoLoteCandidato>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where a.Fecha.Year == fechaActual.Year
                                             orderby a.Fecha descending, a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;


                    var correlativo = new CorrelativoLoteCandidato()
                    {
                        Valor = nuevoValor,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        Fecha = DateTime.Now,
                        FlagEliminado = false
                    };
                    repCorrelativo.Insert(correlativo);
                    #endregion
                    return correlativo;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteCandidato
                          , "Error en el metodo:ObtenerCorrelativoLoteCandidato."
                          , new object[] { null });
                }
            }
        }
        public override CorrelativoLoteCandidato ObtenerCorrelativoLoteCandidatoHD(string usuario, int? tipoDonanteId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteCandidato> repCorrelativo = new EfRepositorio<CorrelativoLoteCandidato>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where a.Fecha.Year == fechaActual.Year && a.TipoDonanteId == tipoDonanteId
                                             orderby a.Fecha descending, a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;


                    var correlativo = new CorrelativoLoteCandidato()
                    {
                        Valor = nuevoValor,
                        TipoDonanteId = tipoDonanteId,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        Fecha = DateTime.Now,
                        FlagEliminado = false
                    };
                    repCorrelativo.Insert(correlativo);
                    #endregion
                    return correlativo;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteCandidato
                          , "Error en el metodo:ObtenerCorrelativoLoteCandidato."
                          , new object[] { null });
                }
            }
        }
        public override CorrelativoLoteCandidato ObtenerCorrelativoLoteCandidato(string usuario, bool esCorrelativo, string codCandidato)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteCandidato> repCorrelativo = new EfRepositorio<CorrelativoLoteCandidato>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where  a.Fecha.Year == fechaActual.Year
                                             orderby a.Fecha descending, a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;

                    try
                    {
                        if (!esCorrelativo)
                            nuevoValor = Convert.ToInt32(codCandidato);
                    }
                    catch { }

                    var correlativo = new CorrelativoLoteCandidato()
                    {
                        Valor = nuevoValor,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        Fecha = DateTime.Now,
                        FlagEliminado = false
                    };
                    repCorrelativo.Insert(correlativo);
                    #endregion
                    return correlativo;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteCandidato
                          , "Error en el metodo:ObtenerCorrelativoLoteCandidato."
                          , new object[] { null });
                }
            }
        }
        public override int ObtenerCorrelativoLoteCandidato()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteCandidato> repCorrelativo = new EfRepositorio<CorrelativoLoteCandidato>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where  a.Fecha.Year == fechaActual.Year
                                             orderby a.Fecha descending, a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;

                    #endregion
                    return nuevoValor;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteCandidato
                          , "Error en el metodo:ObtenerCorrelativoLoteCandidato."
                          , new object[] { null });
                }
            }
        }
        public override int ObtenerCorrelativoLoteCandidatoHD(int? tipoDonanteId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteCandidato> repCorrelativo = new EfRepositorio<CorrelativoLoteCandidato>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where a.Fecha.Year == fechaActual.Year && a.TipoDonanteId == tipoDonanteId
                                             orderby a.Fecha descending, a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;

                    #endregion
                    return nuevoValor;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteCandidato
                          , "Error en el metodo:ObtenerCorrelativoLoteCandidato."
                          , new object[] { null });
                }
            }
        }
        public override CorrelativoLoteTemporal ObtenerCorrelativoLoteTemporal(string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteTemporal> repCorrelativo = new EfRepositorio<CorrelativoLoteTemporal>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where a.Fecha.Year == fechaActual.Year
                                             orderby a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;


                    var correlativo = new CorrelativoLoteTemporal()
                    {
                        Valor = nuevoValor,
                        CreadoPor = usuario,
                        FechaCreacion = DateTime.Now,
                        FlagActivo = true,
                        Fecha = DateTime.Now,
                        FlagEliminado = false
                    };
                    repCorrelativo.Insert(correlativo);
                    #endregion
                    return correlativo;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteTemporal
                          , "Error en el metodo:ObtenerCorrelativoLoteTemporal."
                          , new object[] { null });
                }
            }
        }
        public override int ObtenerCorrelativoLoteTemporal()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    #region Correlativo
                    var fechaActual = DateTime.Now;
                    IRepositorio<CorrelativoLoteTemporal> repCorrelativo = new EfRepositorio<CorrelativoLoteTemporal>(ctx);
                    var valorMaximoPorDia = (from a in repCorrelativo.Table
                                             where a.Fecha.Year == fechaActual.Year && a.FlagActivo == true
                                             orderby a.Valor descending
                                             select a).FirstOrDefault();
                    var nuevoValor = 0;
                    var year = fechaActual.Year;

                    if (valorMaximoPorDia == null)
                        nuevoValor = 1;
                    else
                        nuevoValor = valorMaximoPorDia.Valor + 1;

                    //var dato = year.ToString() + nuevoValor.ToString();

                    #endregion
                    return nuevoValor;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorLoteTemporal
                          , "Error en el metodo:ObtenerCorrelativoLoteTemporal."
                          , new object[] { null });
                }
            }
        }
    }
}
