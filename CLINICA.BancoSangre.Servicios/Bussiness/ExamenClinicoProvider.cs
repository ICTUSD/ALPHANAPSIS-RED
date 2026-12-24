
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
    public class ExamenClinicoProvider : ExamenClinicoSvc
    {
        public override ExamenClinico ObtenerExamenClinico(int examenClinicoId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<ExamenClinico> rep = new EfRepositorio<ExamenClinico>(ctx);


                    var obj = (from a in rep.Table
                               where a.ExamenClinicoId == examenClinicoId
                               select a).FirstOrDefault();


                    return obj;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerExamenClinico."
                          , new object[] { null });
                }
            }
        }
    }
}

