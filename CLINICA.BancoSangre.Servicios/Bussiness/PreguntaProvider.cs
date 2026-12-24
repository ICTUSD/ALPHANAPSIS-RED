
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
    public class PreguntaProvider : PreguntaSvc
    {
        public override List<PreguntaRespuesta> ListarPregunta(int Periodo)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Pregunta> rep = new EfRepositorio<Pregunta>(ctx);
                    IRepositorio<PreguntaRespuesta> rep2 = new EfRepositorio<PreguntaRespuesta>(ctx);
                    IRepositorio<Respuesta> rep3 = new EfRepositorio<Respuesta>(ctx);
                    IRepositorio<TipoRespuesta> rep4 = new EfRepositorio<TipoRespuesta>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep2.Table on a.PreguntaId equals b.PreguntaId
                                 join c in rep3.Table on b.RespuestaId equals c.RespuestaId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join d in rep4.Table on a.TipoRespuestaId equals d.TipoRespuestaId
                                 where a.PeriodoPregunta == Periodo
                                 orderby a.PreguntaId ascending
                                 select new
                                 {
                                     b.PreguntaId,
                                     b.RespuestaId,
                                     NombrePregunta = a.Nombre,
                                     NumeroColumnas = a.NumeroColumnas,
                                     NroPregunta = a.NroPregunta,
                                     NombreRespuesta = q1 == null ? null : q1.Nombre,
                                     Distribucion = q1 == null ? null : q1.Distribucion,
                                     d.TipoRespuestaId,
                                     NombreTipoRespuesta = d.Nombre
                                 });

                    var listaFinal = lista.ToList().GroupBy(m => new
                    {
                        m.PreguntaId,
                        m.RespuestaId,
                        m.NombrePregunta,
                        m.NombreRespuesta,
                        m.TipoRespuestaId,
                        m.NombreTipoRespuesta,
                        m.Distribucion,
                        m.NumeroColumnas,
                        m.NroPregunta
                    }).Select(a => new PreguntaRespuesta()
                    {
                        PreguntaId = a.Key.PreguntaId,
                        RespuestaId = a.Key.RespuestaId,
                        Pregunta = new Pregunta()
                        {
                            PreguntaId = a.Key.PreguntaId.Value,
                            Nombre = a.Key.NombrePregunta,
                            TipoRespuestaId = a.Key.TipoRespuestaId,
                            CantidadRespuestas = a.Count(m => m.NombreRespuesta != null),
                            NumeroColumnas = a.Key.NumeroColumnas,
                            NroPregunta = a.Key.NroPregunta,
                            TipoRespuesta = new TipoRespuesta()
                            {
                                TipoRespuestaId = a.Key.TipoRespuestaId,
                                Nombre = a.Key.NombreTipoRespuesta
                            }
                        },
                        Respuesta = new Respuesta()
                        {
                            RespuestaId = a.Key.RespuestaId == null ? 0 : a.Key.RespuestaId.Value,
                            Nombre = a.Key.NombreRespuesta,
                            Distribucion = a.Key.Distribucion,
                        }
                    }).ToList();

                    //var listaFinal = (from a in lista.ToList()
                    //                  select new PreguntaRespuesta()
                    //                  {
                    //                      PreguntaId = a.PreguntaId,
                    //                      RespuestaId = a.RespuestaId,
                    //                      Pregunta = new Pregunta()
                    //                      {
                    //                          PreguntaId = a.PreguntaId.Value,
                    //                          Nombre = a.NombrePregunta,
                    //                          TipoRespuestaId = a.TipoRespuestaId,
                    //                          TipoRespuesta = new TipoRespuesta()
                    //                          {
                    //                              TipoRespuestaId = a.TipoRespuestaId,
                    //                              Nombre = a.NombreTipoRespuesta
                    //                          }
                    //                      },
                    //                      Respuesta = new Respuesta()
                    //                      {
                    //                          RespuestaId = a.RespuestaId == null ? 0 : a.RespuestaId.Value,
                    //                          Nombre = a.NombreRespuesta
                    //                      }
                    //                  }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarPregunta."
                          , new object[] { null });
                }
            }
        }
    }
}
