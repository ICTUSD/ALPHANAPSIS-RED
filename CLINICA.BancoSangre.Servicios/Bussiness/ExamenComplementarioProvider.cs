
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
    public class ExamenComplementarioProvider : ExamenComplementarioSvc
    {
        public override ExamenComplementario ObtenerExamenComplementario(int examenComplementarioId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<ExamenComplementario > rep = new EfRepositorio<ExamenComplementario>(ctx);


                    var obj = (from a in rep.Table
                               where a.ExamenComplementarioId == examenComplementarioId
                               select a).FirstOrDefault();


                    return obj;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ObtenerExamenComplementario."
                          , new object[] { null });
                }
            }
        }
    }
}

