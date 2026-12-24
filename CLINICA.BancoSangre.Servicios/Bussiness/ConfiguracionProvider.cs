using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using CLINICA.BancoSangre.Utilitarios;
namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    class ConfiguracionProvider : ConfiguracionSvc
    {
        #region METODOS PARA TABLA PARAMETRO
        public override Configuracion ObtenerParametroXCodigo(string codigo)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Configuracion> rep = new EfRepositorio<Configuracion>(ctx);

                    var obj = (from u in rep.Table
                               where u.Parametro.ToUpper() == codigo.ToUpper()
                               select u).FirstOrDefault();
                    return obj;
                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorConfiguracion
                        , "Error al obtener el parámetro."
                        , new object[] { null });
                }
            }
        }

        
        public override List<Configuracion> ListarParametro(string filtro)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Configuracion> rep = new EfRepositorio<Configuracion>(ctx);

                    var registros = (from u in rep.Table
                                     where (u.Parametro.ToUpper().Contains(filtro.ToUpper())
                                            || string.IsNullOrEmpty(filtro))
                                     select u).ToList();

                    return registros;
                }

                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorParametro
                          , "Error en el metodo:ListarParametro."
                          , new object[] { null });
                }
            }
        }

     
        public override void ActualizarParametro(int id, string valor, string descripcion, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Configuracion> rep = new EfRepositorio<Configuracion>(ctx);

                    var obj = rep.GetById(id);
                    obj.Valor = valor;
                    obj.Descripcion = descripcion;
                    obj.CreadoPor = "-";
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    //ctx.SaveChanges();
                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorParametro
                          , "Error en el metodo:ActualizarValorParametro."
                          , new object[] { null });
                }

            }
        }

        #endregion

         
    }
}
