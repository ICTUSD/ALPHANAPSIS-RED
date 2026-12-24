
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
    public class ProtocoloProvider : ProtocoloSvc
    {
        public override List<Protocolo> ListarProtocolo(int evaluacionId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Protocolo> rep = new EfRepositorio<Protocolo>(ctx);
                    IRepositorio<Pregunta> rep2 = new EfRepositorio<Pregunta>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep2.Table on a.PreguntaId equals b.PreguntaId
                                 where a.EvaluacionId == evaluacionId &&
                                 a.FlagActivo == true &&
                                 a.FlagEliminado == false
                                 select new
                                 {
                                     a.ProtocoloId,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     a.CreadoPor,
                                     a.FechaCreacion,
                                     a.ModificadoPor,
                                     a.FechaModificacion,
                                     b.PreguntaId,
                                     a.EvaluacionId,
                                     a.ValorRespuesta,
                                     a.ValorRespuesta1,
                                     a.ValorRespuesta2,
                                     b.TipoRespuestaId
                                 }
                                 );
                    var listaFinal = (from a in lista.ToList()
                                      select new Protocolo()
                                      {
                                          ProtocoloId = a.ProtocoloId,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          CreadoPor = a.CreadoPor,
                                          FechaCreacion = a.FechaCreacion,
                                          ModificadoPor = a.ModificadoPor,
                                          FechaModificacion = a.FechaModificacion,
                                          PreguntaId = a.PreguntaId,
                                          EvaluacionId = a.EvaluacionId,
                                          ValorRespuesta = a.ValorRespuesta,
                                          ValorRespuesta1 = a.ValorRespuesta1,
                                          ValorRespuesta2 = a.ValorRespuesta2,
                                          TipoRespuestaId = a.TipoRespuestaId
                                      }).ToList();
                    return listaFinal;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarProtocolo."
                          , new object[] { null });
                }
            }
        }
    }
}

