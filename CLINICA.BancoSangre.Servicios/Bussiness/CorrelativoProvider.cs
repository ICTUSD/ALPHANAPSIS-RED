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
    class CorrelativoProvider : CorrelativoSvc
    {
        public override Correlativo RegistrarCorrelativo(int tipoCorrelativo, string usuario)
        {

            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Correlativo> rep = new EfRepositorio<Correlativo>(ctx);
                    var correlativo = rep.Table.Where(m => m.TipoCorrelativo == tipoCorrelativo).OrderByDescending(p => p.CorrelativoId).FirstOrDefault();
                    if (correlativo == null)
                    {
                        rep.Insert(new Correlativo()
                        {
                            Valor = 1,
                            Ceros = "00000",
                            FechaCreacion = DateTime.Now,
                            CreadoPor = usuario,
                            FlagActivo = true,
                            TipoCorrelativo = tipoCorrelativo,
                            Prefijo = Util.GetEnumDescription((TipoCorrelativo)tipoCorrelativo)
                        });
                    }
                    else
                    {
                        rep.Insert(new Correlativo()
                        {
                            Valor = correlativo.Valor + 1,
                            Ceros = "".PadLeft(6 - (correlativo.Valor + 1).ToString().Length, '0'),
                            FechaCreacion = DateTime.Now,
                            CreadoPor = usuario,
                            FlagActivo = true,
                            TipoCorrelativo = tipoCorrelativo,
                            Prefijo = Util.GetEnumDescription((TipoCorrelativo)tipoCorrelativo)
                        });
                    }
                    correlativo = rep.Table.Where(m => m.TipoCorrelativo == tipoCorrelativo).OrderByDescending(p => p.CorrelativoId).FirstOrDefault();
                    return correlativo;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorConfiguracion
                          , "Error en el metodo:RegistrarCorrelativo."
                          , new object[] { null });
                }
            }
        }

        public override GestionCorrelativo ObtenerCorrelativo(int tipoGestionCorrelativoId, string usuario)
        {

            using (var ctx = new ModelBD())
            {
                try
                {
                    var anioActual = DateTime.Now.Year;
                    IRepositorio<GestionCorrelativo> rep = new EfRepositorio<GestionCorrelativo>(ctx);
                    var correlativo = rep.Table.Where(m => m.TipoGestionCorrelativoId == tipoGestionCorrelativoId && m.FechaCreacion.Year == anioActual).OrderByDescending(p => p.GestionCorrelativoId).FirstOrDefault();
                    var consecutivo = correlativo == null ? 0 : correlativo.Valor;

                    consecutivo = consecutivo + 1;
                    var objCorrelativo = new GestionCorrelativo()
                    {
                        Valor = consecutivo,
                        Anio = anioActual,
                        Mes= DateTime.Now.Month,
                        FechaCreacion = DateTime.Now,
                        CreadoPor = usuario,
                        FlagActivo = true,
                        CodigoAplicacion= Util.Get<string>("Codigo.Aplicacion"),
                        TipoGestionCorrelativoId = tipoGestionCorrelativoId,
                        Prefijo = Util.GetEnumDescription((TipoGestionCorrelativo)tipoGestionCorrelativoId)
                    };
                    rep.Insert(objCorrelativo);
                    return objCorrelativo;
                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorConfiguracion
                          , "Error en el metodo:ObtenerCorrelativo."
                          , new object[] { null });
                }
            }
        }
    }
}
