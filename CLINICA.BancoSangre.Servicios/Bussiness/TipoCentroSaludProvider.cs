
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
    public class TipoCentroSaludProvider : TipoCentroSaludSvc
    {
        public override List<TipoCentroSalud> ListarTipoCentroSalud()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoCentroSalud> rep = new EfRepositorio<TipoCentroSalud>(ctx); 

                    var lista = (from a in rep.Table
                                 where a.FlagActivo ==true &&
                                 a.FlagEliminado==false
                                 orderby a.Nombre ascending
                                 select a).ToList();
                    return lista;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarTipoCentroSalud."
                          , new object[] { null });
                }
            }
        }
     
    }
}
