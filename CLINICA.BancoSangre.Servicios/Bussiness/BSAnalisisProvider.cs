using CLINICA.BancoSangre.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Utilitarios;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class BSAnalisisProvider : BSAnalisisSvc
    {

        #region General      
        public override List<Evaluacion> ListarTamizajePostulante(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            busquedaGeneral = string.IsNullOrWhiteSpace(busquedaGeneral) ? null : busquedaGeneral.Trim();
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaPostulante> repPruebaPostulante = new EfRepositorio<PruebaPostulante>(ctx);


                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join d in repAlmRegistro.Table on b.EvaluacionId equals d.EvaluacionId into p2
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false && b.FlagEliminado == false &&
                                       (anio == null || b.FechaCreacion.Year == anio) &&
                                       (string.IsNullOrEmpty(busquedaGeneral) ||
                                       a.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                       a.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                       a.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                       a.NumeroDocumento.Contains(busquedaGeneral) ||
                                       a.CodigoPostulante.Contains(busquedaGeneral.ToUpper()) ||
                                       (q1 != null && q1.NroBolsa.Contains(busquedaGeneral.ToUpper())) ||
                                       (q1 != null && q1.CodigoFabBolsa.Contains(busquedaGeneral.ToUpper())) ||
                                       b.NroLoteBolsa.Contains(busquedaGeneral) ||
                                        b.NumeroLoteCandidato == busquedaGeneral ||
                                        b.NumeroLoteDonante == busquedaGeneral) &&
                                       (string.IsNullOrEmpty(nombre) || a.Nombres.Contains(nombre.ToUpper()) ||
                                       a.ApellidoPaterno.Contains(nombre.ToUpper()) ||
                                       a.ApellidoMaterno.Contains(nombre.ToUpper())) &&
                                       (string.IsNullOrEmpty(nroBolsa) || q1.NroBolsa.Contains(nroBolsa.ToUpper()) || b.NroLoteBolsa.Contains(nroBolsa)) &&
                                       (b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto || b.EstadoEvaluacionId == null) &&
                                       ((b.NumeroLoteCandidato == nroLote || nroLote == null) ||
                                       (b.NumeroLoteDonante == nroLote || nroLote == null)) &&
                                       b.MostrarTamizaje == true &&
                                       b.InstitucionId == null
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     b.FechaCreacion,
                                     EvaluacionId = b.EvaluacionId,
                                     EstadoEvaluacionId = b.EstadoEvaluacionId,
                                     CodigoEvaluacion = b.CodigoEvaluacion,
                                     BSAnalisisId = q1 == null ? 0 : q1.BSAnalisisId,
                                     NroBolsa = q1 == null ? (b.NroLoteBolsa == null ? "" : b.NroLoteBolsa) : q1.NroBolsa,
                                     CodigoFabBolsa = q1 == null ? "" : q1.CodigoFabBolsa,
                                     //NroLote = q1 == null ? "" : q1.NroLote,
                                     b.TipoEvaluacionId,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     b.TipoDonanteId,
                                     TipoEliminacionEId = q1 == null ? 0 : q1.TipoEliminacionEId,
                                     //b.NumeroLoteTemporal,
                                     TamizajeApto = q1 == null ? null : q1.TamizajeApto,
                                     // AlmacenRegistro contiene una fila por hemocomponente. Solo
                                     // se necesita saber si existe almacenamiento; aplanar la unión
                                     // duplicaba evaluaciones antes del Skip/Take y una página de 50
                                     // terminaba mostrando muchas menos filas.
                                     AlmacenRegistroId = p2.Any() ? b.EvaluacionId : 0,
                                     GrupoSanguineo = q3 == null ? null : q3.Nombre,
                                     Factor = q4 == null ? null : q4.Nombre,
                                     b.FechaNumeroLoteCandidato,
                                     FechaExtraccion = q1 == null ? null : q1.FechaExtraccion,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     FlagPruebas = (from a in repPruebaPostulante.Table
                                                    where a.EvaluacionId == b.EvaluacionId &&
                                                    a.FlagEliminado == false
                                                    select a).Count() > 0
                                  });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Evaluacion()
                                      {
                                          PostulanteId = a.PostulanteId,
                                          CodigoPostulante = a.CodigoPostulante,
                                          NombreCompleto = a.ApellidoPaterno.ToUpper() + " " + a.ApellidoMaterno.ToUpper() + " " + a.Nombres.ToUpper(),
                                          FechaCreacion = a.FechaCreacion,
                                          EvaluacionId = a.EvaluacionId,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisisId = a.BSAnalisisId,
                                          NroBolsa = a.NroBolsa,
                                          CodigoFabBolsa = a.CodigoFabBolsa,
                                          //NroLote = a.NroLote,
                                          TipoEvaluacionId = a.TipoEvaluacionId,
                                          NumeroLoteCandidato = a.NumeroLoteCandidato,
                                          NumeroLoteDonante = a.NumeroLoteDonante,
                                          TipoEliminacionEId = a.TipoEliminacionEId == null ? 0 : a.TipoEliminacionEId.Value,
                                          TipoDonanteId = a.TipoDonanteId,
                                          //NumeroLoteTemporal = a.NumeroLoteTemporal,
                                          TamizajeApto = a.TamizajeApto,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          NombreGrupo = a.GrupoSanguineo,
                                          NombreFactor = a.Factor,
                                          FechaNumeroLoteCandidato = a.FechaNumeroLoteCandidato,
                                          FechaExtraccion = a.FechaExtraccion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          FlagPruebas = a.FlagPruebas
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarTamizajePostulante."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarTamizajePostulanteGlobal(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            busquedaGeneral = string.IsNullOrWhiteSpace(busquedaGeneral) ? null : busquedaGeneral.Trim();
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaPostulante> repPruebaPostulante = new EfRepositorio<PruebaPostulante>(ctx);


                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId 
                                 join d in repAlmRegistro.Table on b.EvaluacionId equals d.EvaluacionId into p2
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false && b.FlagEliminado == false &&
                                       (anio == null || b.FechaCreacion.Year == anio) &&
                                        (string.IsNullOrEmpty(busquedaGeneral) ||
                                        a.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                        a.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                        a.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                        a.NumeroDocumento.Contains(busquedaGeneral) ||
                                        a.CodigoPostulante.Contains(busquedaGeneral.ToUpper()) ||
                                        c.NroBolsa.Contains(busquedaGeneral.ToUpper()) ||
                                        c.CodigoFabBolsa.Contains(busquedaGeneral.ToUpper()) ||
                                        b.NroLoteBolsa.Contains(busquedaGeneral) ||
                                        b.NumeroLoteCandidato == busquedaGeneral ||
                                         b.NumeroLoteDonante == busquedaGeneral) &&
                                       (string.IsNullOrEmpty(nombre) || a.Nombres.Contains(nombre.ToUpper()) ||
                                       a.ApellidoPaterno.Contains(nombre.ToUpper()) ||
                                       a.ApellidoMaterno.Contains(nombre.ToUpper())) &&
                                       (string.IsNullOrEmpty(nroBolsa) || c.NroBolsa.Contains(nroBolsa.ToUpper())) &&
                                       ((b.NumeroLoteCandidato == nroLote || nroLote == null) ||
                                       (b.NumeroLoteDonante == nroLote || nroLote == null)) &&
                                      //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                      //b.MostrarTamizaje == true &&
                                       //(c.Almacenado == false) &&
                                       b.InstitucionId == null
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     b.FechaCreacion,
                                     EvaluacionId = b.EvaluacionId,
                                     EstadoEvaluacionId = b.EstadoEvaluacionId,
                                     CodigoEvaluacion = b.CodigoEvaluacion,
                                     BSAnalisisId = c.BSAnalisisId,
                                     NroBolsa = c.NroBolsa,
                                     CodigoFabBolsa = c.CodigoFabBolsa,
                                     //NroLote = q1 == null ? "" : q1.NroLote,
                                     b.TipoEvaluacionId,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     c.TipoEliminacionEId,
                                     b.TipoDonanteId,
                                     //b.NumeroLoteTemporal,
                                     TamizajeApto = c.TamizajeApto,
                                     // Evita multiplicar una evaluación por cada hemocomponente
                                     // almacenado antes de contar y paginar.
                                     AlmacenRegistroId = p2.Any() ? b.EvaluacionId : 0,                                     
                                     GrupoSanguineo = q3 == null ? null : q3.Nombre,
                                     Factor = q4 == null ? null : q4.Nombre,
                                     b.FechaNumeroLoteCandidato,
                                     FechaExtraccion = c.FechaExtraccion,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     FlagPruebas = (from a in repPruebaPostulante.Table
                                                    where a.EvaluacionId == b.EvaluacionId &&
                                                    a.FlagEliminado == false
                                                    select a).Count() > 0
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Evaluacion()
                                      {
                                          PostulanteId = a.PostulanteId,
                                          CodigoPostulante = a.CodigoPostulante,
                                          NombreCompleto = a.ApellidoPaterno.ToUpper() + " " + a.ApellidoMaterno.ToUpper() + " " + a.Nombres.ToUpper(),
                                          FechaCreacion = a.FechaCreacion,
                                          EvaluacionId = a.EvaluacionId,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisisId = a.BSAnalisisId,
                                          NroBolsa = a.NroBolsa,
                                          CodigoFabBolsa = a.CodigoFabBolsa,
                                          //NroLote = a.NroLote,
                                          TipoEvaluacionId = a.TipoEvaluacionId,
                                          NumeroLoteCandidato = a.NumeroLoteCandidato,
                                          NumeroLoteDonante = a.NumeroLoteDonante,
                                          TipoEliminacionEId = a.TipoEliminacionEId == null ? 0 : a.TipoEliminacionEId.Value,
                                          TipoDonanteId = a.TipoDonanteId,
                                          //NumeroLoteTemporal = a.NumeroLoteTemporal,
                                          TamizajeApto = a.TamizajeApto,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          NombreGrupo = a.GrupoSanguineo,
                                          NombreFactor = a.Factor,
                                          FechaNumeroLoteCandidato = a.FechaNumeroLoteCandidato,
                                          FechaExtraccion = a.FechaExtraccion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          FlagPruebas = a.FlagPruebas
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarTamizajePostulanteGlobal."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarAnalisisPostulante(int? anio, string nroLote, string nombre, string nroBolsa, string nroFabBolsa, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            busquedaGeneral = string.IsNullOrWhiteSpace(busquedaGeneral) ? null : busquedaGeneral.Trim();
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaPostulante> repPruebaPostulante = new EfRepositorio<PruebaPostulante>(ctx);


                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join d in repAlmRegistro.Table on b.EvaluacionId equals d.EvaluacionId into p2
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false && b.FlagEliminado == false &&
                                       (anio == null || b.FechaCreacion.Year == anio) &&
                                       (string.IsNullOrEmpty(busquedaGeneral) ||
                                       a.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                       a.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                       a.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                       a.NumeroDocumento.Contains(busquedaGeneral) ||
                                       a.CodigoPostulante.Contains(busquedaGeneral.ToUpper()) ||
                                       (q1 != null && q1.NroBolsa.Contains(busquedaGeneral.ToUpper())) ||
                                        (q1 != null && q1.CodigoFabBolsa.Contains(busquedaGeneral.ToUpper())) ||
                                        b.NroLoteBolsa.Contains(busquedaGeneral) ||
                                        b.NumeroLoteCandidato == busquedaGeneral ||
                                        b.NumeroLoteDonante == busquedaGeneral) &&
                                       (string.IsNullOrEmpty(nombre) || a.Nombres.Contains(nombre.ToUpper()) ||
                                        a.ApellidoPaterno.Contains(nombre.ToUpper()) ||
                                        a.ApellidoMaterno.Contains(nombre.ToUpper())) &&
                                       (string.IsNullOrEmpty(nroBolsa) || q1.NroBolsa.Contains(nroBolsa.ToUpper()) || b.NroLoteBolsa.Contains(nroBolsa)) &&
                                       (b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto || b.EstadoEvaluacionId == null) &&
                                       b.MostrarExtraccion == true &&
                                       ((b.NumeroLoteCandidato == nroLote || nroLote == null) ||
                                       (b.NumeroLoteDonante == nroLote || nroLote == null)) &&
                                       (string.IsNullOrEmpty(nroFabBolsa) || q1.CodigoFabBolsa.Contains(nroFabBolsa.ToUpper())) &&
                                       b.InstitucionId == null

                                 //&&
                                 //(q1 == null || q1.TamizajeApto == (b.TipoEvaluacionId == (int)TipoEvaluacion.Donante ? default(bool?) : true))
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     b.FechaCreacion,
                                     b.NroLoteBolsa,
                                     EvaluacionId = b.EvaluacionId,
                                     EstadoEvaluacionId = b.EstadoEvaluacionId,
                                     CodigoEvaluacion = b.CodigoEvaluacion,
                                     BSAnalisisId = q1 == null ? 0 : q1.BSAnalisisId,
                                     TipoEliminacionEId = q1 == null ? 0 : q1.TipoEliminacionEId,
                                     NroBolsa = q1 == null ? "" : q1.NroBolsa,
                                     CodigoFabBolsa = q1 == null ? "" : q1.CodigoFabBolsa,
                                     //NroLote = q1 == null ? "" : q1.NroLote,
                                     b.TipoEvaluacionId,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     b.TipoDonanteId,
                                     //b.NumeroLoteTemporal,
                                     TamizajeApto = q1 == null ? null : q1.TamizajeApto,
                                     // Un almacenamiento puede tener varios hemocomponentes. Solo
                                     // se requiere conocer su existencia para no duplicar la
                                     // evaluación antes de contar y paginar.
                                     AlmacenRegistroId = p2.Any() ? b.EvaluacionId : 0,
                                     GrupoSanguineo = q3 == null ? "" : q3.Nombre,
                                     Factor = q4 == null ? "" : q4.Nombre,
                                     b.FechaNumeroLoteCandidato,
                                     FechaExtraccion = q1 == null ? null : q1.FechaExtraccion,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     FlagPruebas = (from a in repPruebaPostulante.Table
                                                    where a.EvaluacionId == b.EvaluacionId &&
                                                    a.FlagEliminado == false
                                                    select a).Count() > 0
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Evaluacion()
                                      {
                                          PostulanteId = a.PostulanteId,
                                          CodigoPostulante = a.CodigoPostulante,
                                          NombreCompleto = a.ApellidoPaterno + " " + a.ApellidoMaterno + " " + a.Nombres,
                                          FechaCreacion = a.FechaCreacion,
                                          EvaluacionId = a.EvaluacionId,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisisId = a.BSAnalisisId,
                                          TipoEliminacionEId = a.TipoEliminacionEId == null ? 0 : a.TipoEliminacionEId.Value,
                                          NroBolsa = a.NroBolsa,
                                          NroLoteBolsa = a.NroLoteBolsa,
                                          CodigoFabBolsa = a.CodigoFabBolsa,
                                          //NroLote = a.NroLote,
                                          TipoEvaluacionId = a.TipoEvaluacionId,
                                          NumeroLoteCandidato = a.NumeroLoteCandidato,
                                          NumeroLoteDonante = a.NumeroLoteDonante,
                                          //NumeroLoteTemporal = a.NumeroLoteTemporal,
                                          TamizajeApto = a.TamizajeApto,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          NombreGrupo = a.GrupoSanguineo,
                                          NombreFactor = a.Factor,
                                          FechaNumeroLoteCandidato = a.FechaNumeroLoteCandidato,
                                          FechaExtraccion = a.FechaExtraccion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          FlagPruebas = a.FlagPruebas,
                                          TipoDonanteId = a.TipoDonanteId
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarAnalisisPostulante."
                          , new object[] { null });
                }
            }
        }
        public override Evaluacion ListarAnalisisPostulante(int? anio, string numeroBolsa)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFracciona = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                 join d in repFactor.Table on a.FactorId equals d.FactorId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join f in repFracciona.Table on new { c.BSAnalisisId, FlagActivo = true, FlagEliminado = false }  equals 
                                                                 new { BSAnalisisId = f.BSAnalisisId, FlagActivo = f.FlagActivo, FlagEliminado = f.FlagEliminado } into p0
                                 from q0 in p0.DefaultIfEmpty()
                                 where b.FlagActivo == true &&
                                       b.FlagEliminado == false &&
                                       b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                       (c.NroBolsa == numeroBolsa || b.NumeroLoteDonante == numeroBolsa || q0.NroBolsaHemo == numeroBolsa) &&
                                       (anio == null || b.FechaCreacion.Year == anio)
                                 orderby a.Nombres + a.ApellidoPaterno + a.ApellidoMaterno ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     b.FechaCreacion,
                                     b.NroLoteBolsa,
                                     EvaluacionId = b.EvaluacionId,
                                     EstadoEvaluacionId = b.EstadoEvaluacionId,
                                     CodigoEvaluacion = b.CodigoEvaluacion,
                                     BSAnalisisId = c.BSAnalisisId,
                                     NroBolsa = c.NroBolsa,
                                     FactorId = q1 == null? 0 : q1.FactorId,
                                     NombreFactor = q1 == null ? "" : q1.Nombre,
                                     GrupoId = q2 == null ? 0 : q2.GrupoId,
                                     NombreGrupo = q2 == null ? "" : q2.Nombre
                                 });

                    var listaFinal = (from a in lista.ToList().Distinct()
                                      select new Evaluacion()
                                      {
                                          PostulanteId = a.PostulanteId,
                                          CodigoPostulante = a.CodigoPostulante,
                                          NroLoteBolsa = a.NroLoteBolsa,
                                          NombreCompleto = a.ApellidoPaterno.ToUpper() + " " + a.ApellidoMaterno.ToUpper() + " " + a.Nombres.ToUpper(),
                                          FechaCreacion = a.FechaCreacion,
                                          EvaluacionId = a.EvaluacionId,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisisId = a.BSAnalisisId,
                                          NroBolsa = a.NroBolsa,
                                          Postulante = new Postulante()
                                          {
                                              PostulanteId = a.PostulanteId,
                                              GrupoId = a.GrupoId,
                                              FactorId = a.FactorId,
                                              CodigoPostulante = a.CodigoPostulante,
                                              Factor = new Factor()
                                              {
                                                  FactorId = a.FactorId,
                                                  Nombre = a.NombreFactor
                                              },
                                              Grupo = new Grupo()
                                              {
                                                  GrupoId = a.GrupoId,
                                                  Nombre = a.NombreGrupo
                                              }
                                          }
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarAnalisisPostulante."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarPruebaCompatibilidad(PruebaCompatibilidad prueba)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaCompatibilidad> rep = new EfRepositorio<PruebaCompatibilidad>(ctx);
                    rep.Insert(prueba);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarPruebaCompatibilidad."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarPruebaCompatibilidad(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaCompatibilidad> rep = new EfRepositorio<PruebaCompatibilidad>(ctx);

                    var obj = rep.GetById(id);
                    obj.FlagActivo = false;
                    obj.FlagEliminado = true;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:EliminarPruebaCompatibilidad."
                          , new object[] { null });
                }

            }
        }
        public override List<TipoReaccionAdversa> ListarTiposReaccionAdversa()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoReaccionAdversa> repTipoReaccion = new EfRepositorio<TipoReaccionAdversa>(ctx);

                    return (from tipo in repTipoReaccion.Table
                            where tipo.FlagActivo == true && tipo.FlagEliminado == false
                            orderby tipo.TipoReaccionAdversaId
                            select tipo).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarTiposReaccionAdversa."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarReaccionAdversa(int pruebaCompatibilidadId, int tipoReaccionAdversaId, string observacionReaccionAdversa, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaCompatibilidad> repPrueba = new EfRepositorio<PruebaCompatibilidad>(ctx);
                    IRepositorio<TipoReaccionAdversa> repTipoReaccion = new EfRepositorio<TipoReaccionAdversa>(ctx);

                    var prueba = repPrueba.GetById(pruebaCompatibilidadId);
                    if (prueba == null || prueba.FlagActivo == false || prueba.FlagEliminado)
                        throw new InvalidOperationException("La prueba de compatibilidad seleccionada ya no está disponible.");

                    var tipoReaccionValido = repTipoReaccion.Table.Any(tipo =>
                        tipo.TipoReaccionAdversaId == tipoReaccionAdversaId &&
                        tipo.FlagActivo == true &&
                        tipo.FlagEliminado == false);

                    if (!tipoReaccionValido)
                        throw new InvalidOperationException("La reacción adversa seleccionada no está disponible.");

                    var observacion = string.IsNullOrWhiteSpace(observacionReaccionAdversa)
                        ? null
                        : observacionReaccionAdversa.Trim();

                    if (observacion != null && observacion.Length > 1000)
                        throw new InvalidOperationException("La observación de la reacción adversa no puede exceder los 1000 caracteres.");

                    // La reacción puede notificarse después de una transfusión; por eso no se
                    // valida ni se modifica el movimiento de salida de la unidad.
                    prueba.TipoReaccionAdversaId = tipoReaccionAdversaId;
                    prueba.ObservacionReaccionAdversa = observacion;
                    prueba.ModificadoPor = usuario;
                    prueba.FechaModificacion = DateTime.Now;
                    repPrueba.Update(prueba);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarReaccionAdversa."
                          , new object[] { null });
                }
            }
        }
        public override PruebaCompatibilidad ValidarPruebaCompatibilidad(int idReceptor, int idBsAnalisis, int idHemo)
        {
            //var flg = false;
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<PruebaCompatibilidad> rep = new EfRepositorio<PruebaCompatibilidad>(ctx);
                    IRepositorio<Hemocomponente> rep1 = new EfRepositorio<Hemocomponente>(ctx);

                    var hemo = rep1.GetById(idHemo);

                    if (hemo != null)
                    {
                        if (hemo.Compatibilidad == false || hemo.Compatibilidad == null)
                        {
                            var pc = new PruebaCompatibilidad() {
                                PruebaCompatibilidadId = 0,
                                TipoPruebaCompatibilidadId = (int)TipoCompatibilidad.MetodoLISS,
                                TarjetaLiss = true,
                                Coombs = true,
                                Termica = true,
                                Salina = true
                            };

                            return pc;
                        }
                    }

                    var lista = (from a in rep.Table
                                 where a.ReceptorId == idReceptor
                                  && a.HemocomponenteId == idHemo
                                  && a.BSAnalisisId == idBsAnalisis
                                  && a.FlagEliminado == false
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     a.PruebaCompatibilidadId,
                                     a.TipoPruebaCompatibilidadId,
                                     a.TarjetaLiss,
                                     a.Coombs,
                                     a.Termica,
                                     a.Salina
                                 });

                    var listaFinal = (from a in lista.ToList().Distinct()
                                      select new PruebaCompatibilidad()
                                      {
                                          PruebaCompatibilidadId = a.PruebaCompatibilidadId,
                                          TipoPruebaCompatibilidadId = a.TipoPruebaCompatibilidadId,
                                          TarjetaLiss = a.TarjetaLiss,
                                          Coombs = a.Coombs,
                                          Termica = a.Termica,
                                          Salina = a.Salina
                                      }).FirstOrDefault();

                    //if (lista.Where(p => p.TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoLISS).Count() > 0)
                    //{
                    //    flg = lista.Where(p => p.TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoLISS &&
                    //                           p.TarjetaLiss == true).Count() != 0;
                    //}

                    //if (lista.Where(p => p.TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoTubo).Count() > 0 && !flg)
                    //{
                    //    flg = lista.Where(p => p.TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoTubo &&
                    //                           p.Coombs == true && p.Termica == true && p.Salina == true).Count() != 0;
                    //}

               
                    return listaFinal;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ValidarPruebaCompatibilidad."
                          , new object[] { null });
                }
            }
        }
        public override List<PruebaCompatibilidad> ListarPruebasCompatibilidad(int id, int page, int rows, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Grupo> repGrupoPost = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Grupo> repGrupoRecep = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<PruebaCompatibilidad> repPruebaComp = new EfRepositorio<PruebaCompatibilidad>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Factor> repFactorPost = new EfRepositorio<Factor>(ctx);
                    IRepositorio<Factor> repFactorRecep = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoReaccionAdversa> repTipoReaccion = new EfRepositorio<TipoReaccionAdversa>(ctx);

                    var lista = (from a in repPruebaComp.Table
                                 join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                 join c in repEvaluacion.Table on b.BSAnalisisId equals c.BSAnalisisId
                                 join d in repHemocomponente.Table on a.HemocomponenteId equals d.HemocomponenteId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join e in repFraccionamiento.Table on b.BSAnalisisId equals e.BSAnalisisId
                                 join f in repReceptor.Table on a.ReceptorId equals f.ReceptorId
                                 join g in repUsuario.Table on a.ResposableId equals g.UsuarioId
                                 join h in repPostulante.Table on c.PostulanteId equals h.PostulanteId
                                 join i in repGrupoPost.Table on h.GrupoId equals i.GrupoId
                                 join j in repGrupoRecep.Table on f.GrupoId equals j.GrupoId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join k in repFactorPost.Table on h.FactorId equals k.FactorId
                                 join l in repFactorRecep.Table on f.FactorId equals l.FactorId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join m in repTipoReaccion.Table on a.TipoReaccionAdversaId equals m.TipoReaccionAdversaId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       e.HemocomponenteId == q1.HemocomponenteId &&
                                       a.ReceptorId == id
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     a.PruebaCompatibilidadId,
                                     a.FechaCreacion,
                                     c.NumeroLoteDonante,
                                     GrupoPost = i.Nombre,
                                     FactorPost = k.Nombre,
                                     NombreRecep = f.Nombres,
                                     ApePatRecep = f.ApellidoPaterno,
                                     ApeMatRecep = f.ApellidoMaterno,
                                     GrupoRecep = q2 == null ? "" : q2.Nombre,
                                     FactorRecep = q3 == null ? "" : q3.Nombre,
                                     a.TipoPruebaCompatibilidadId,
                                     a.TipoReaccionAdversaId,
                                     NombreReaccionAdversa = q4 == null ? "Sin reacción adversa" : q4.Nombre,
                                     a.ObservacionReaccionAdversa,
                                     a.TarjetaLiss,
                                     a.Coombs,
                                     a.Termica,
                                     a.Salina,
                                     NombreHemocomponente = q1 == null ? "" : q1.Nombre,
                                     SiglaHemocomponente = q1 == null ? "" : q1.Abreviatura,
                                     NroBolsaHemo = e.NroBolsaHemo,
                                     b.NroBolsa,
                                     DocumentoPostulante = h.NumeroDocumento,
                                     Volumen = e.Valor,
                                     NombreResp = g.Nombres,
                                     ApePatResp = g.ApellidoPaterno,
                                     ApeMatResp = g.ApellidoMaterno
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new PruebaCompatibilidad()
                                      {
                                          PruebaCompatibilidadId = a.PruebaCompatibilidadId,
                                          FechaCreacion = a.FechaCreacion,
                                          NroLote = a.NumeroLoteDonante,
                                          GrupoPost = a.GrupoPost,
                                          FactorPost = a.FactorPost.ToUpper() == "POSITIVO" ? "+" : "-",
                                          NombreCompletoRecep = string.Concat(a.ApePatRecep == null ? "" : a.ApePatRecep.ToUpper() + " ", a.ApeMatRecep == null ? "" : a.ApeMatRecep.ToUpper() + " ", a.NombreRecep.ToUpper().Substring(0, 1)),
                                          //a.NombreRecep.ToUpper() + " " +
                                          //                      a.ApePatRecep == null ? "" : a.ApePatRecep.ToUpper() + " " +
                                          //                      a.ApeMatRecep == null ? "" : a.ApeMatRecep.ToUpper(),
                                          GrupoRecep = a.GrupoRecep,
                                          FactorRecep = a.FactorRecep.ToUpper() == "" ? "" : (a.FactorRecep.ToUpper() == "POSITIVO" ? "+" : "-"),
                                          NombreHemocomponente = a.NombreHemocomponente,
                                          TipoPruebaCompatibilidadId = a.TipoPruebaCompatibilidadId,
                                          TipoReaccionAdversaId = a.TipoReaccionAdversaId,
                                          NombreReaccionAdversa = a.NombreReaccionAdversa,
                                          ObservacionReaccionAdversa = a.ObservacionReaccionAdversa,
                                          TarjetaLiss = a.TarjetaLiss,
                                          Coombs = a.Coombs,
                                          Termica = a.Termica,
                                          Salina = a.Salina,
                                          SiglaHemocomponente = a.SiglaHemocomponente,
                                          NroBolsa = a.NroBolsa,
                                          DocumentoPostulante = a.DocumentoPostulante,
                                          NroBolsaHemo = a.NroBolsaHemo,
                                          Volumen = "V " + a.Volumen.ToString() + " ml",
                                          NombreResponsable = string.Concat(a.NombreResp ?? "", " ", a.ApePatResp ?? "", " ", a.ApeMatResp ?? "").Trim(),
                                          NombreAbreviadoResp = string.Concat(a.NombreResp == null || a.NombreResp == "" ? "" : a.NombreResp.ToUpper().Substring(0, 1), 
                                                                              a.ApePatResp == null || a.ApePatResp == "" ? "" : a.ApePatResp.ToUpper().Substring(0, 1), 
                                                                              a.ApeMatResp == null || a.ApeMatResp == "" ? "" : a.ApeMatResp.ToUpper().Substring(0, 1))
                                          //a.NombreResp.ToUpper().Substring(0, 1) + "" +
                                          //                      a.ApePatResp == null ? "" : a.ApePatResp.ToUpper().Substring(0, 1) + "" +
                                          //                      a.ApeMatResp == null ? "" : a.ApeMatResp.ToUpper().Substring(0, 1)

                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarPruebasCompatibilidad."
                          , new object[] { null });
                }
            }
        }
        public override List<PruebaCompatibilidad> ListarUltimasPruebasCompatibilidad(int? receptorId, string busquedaGeneral, int page, int rows, out int nroTotalRegistros)
        {
            page = page < 1 ? 1 : page;
            rows = rows < 1 ? 10 : rows;
            var termino = string.IsNullOrWhiteSpace(busquedaGeneral) ? null : busquedaGeneral.Trim().ToUpper();

            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaCompatibilidad> repPruebaCompatibilidad = new EfRepositorio<PruebaCompatibilidad>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);
                    IRepositorio<TipoReaccionAdversa> repTipoReaccion = new EfRepositorio<TipoReaccionAdversa>(ctx);

                    // La grilla debe partir de Receptor y no de PruebaCompatibilidad. De ese modo
                    // el usuario puede buscar y registrar la primera prueba de un receptor que aún
                    // no tiene compatibilidades; una prueba inexistente nunca debe ocultar al receptor.
                    var receptores = from receptor in repReceptor.Table
                                     where receptor.FlagActivo == true &&
                                           receptor.FlagEliminado == false &&
                                           (receptorId == null || receptor.ReceptorId == receptorId) &&
                                           (termino == null ||
                                            (receptor.NroDocumento ?? "").Contains(termino) ||
                                            (receptor.NroHistoriaClinica ?? "").Contains(termino) ||
                                            (receptor.CodigoReceptor ?? "").Contains(termino) ||
                                            (receptor.CodigoInterno ?? "").Contains(termino) ||
                                            (receptor.Nombres ?? "").Contains(termino) ||
                                            (receptor.ApellidoPaterno ?? "").Contains(termino) ||
                                            (receptor.ApellidoMaterno ?? "").Contains(termino) ||
                                            ((receptor.Nombres ?? "") + " " + (receptor.ApellidoPaterno ?? "") + " " + (receptor.ApellidoMaterno ?? "")).Contains(termino) ||
                                            ((receptor.ApellidoPaterno ?? "") + " " + (receptor.ApellidoMaterno ?? "") + " " + (receptor.Nombres ?? "")).Contains(termino))
                                     orderby receptor.Nombres + receptor.ApellidoPaterno + receptor.ApellidoMaterno ascending
                                     select new
                                     {
                                         receptor.ReceptorId,
                                         receptor.Nombres,
                                         receptor.ApellidoPaterno,
                                         receptor.ApellidoMaterno,
                                         receptor.NroDocumento,
                                         receptor.NroHistoriaClinica
                                     };

                    nroTotalRegistros = receptores.Count();
                    var paginaReceptores = receptores.Skip((page - 1) * rows).Take(rows).ToList();

                    if (!paginaReceptores.Any())
                        return new List<PruebaCompatibilidad>();

                    var receptorIds = paginaReceptores.Select(x => x.ReceptorId).ToList();

                    // Se resuelve la última prueba solo para los receptores de la página actual.
                    // Esto evita duplicados, conserva un único resultado por receptor y mantiene
                    // la consulta estable incluso cuando existen varias pruebas históricas.
                    var ultimaPruebaIds = repPruebaCompatibilidad.Table
                        .Where(prueba => prueba.FlagActivo == true &&
                                          prueba.FlagEliminado == false &&
                                          prueba.ReceptorId.HasValue &&
                                          receptorIds.Contains(prueba.ReceptorId.Value))
                        .OrderByDescending(prueba => prueba.FechaCreacion)
                        .ThenByDescending(prueba => prueba.PruebaCompatibilidadId)
                        .Select(prueba => new
                        {
                            prueba.ReceptorId,
                            prueba.PruebaCompatibilidadId
                        })
                        .ToList()
                        .GroupBy(prueba => prueba.ReceptorId.Value)
                        .Select(grupo => grupo.First().PruebaCompatibilidadId)
                        .ToList();

                    var detallePruebas = (from prueba in repPruebaCompatibilidad.Table
                                          join analisis in repAnalisis.Table on prueba.BSAnalisisId equals analisis.BSAnalisisId into analisisJoin
                                          from bsAnalisis in analisisJoin.DefaultIfEmpty()
                                          join evaluacionRegistro in repEvaluacion.Table on prueba.BSAnalisisId equals evaluacionRegistro.BSAnalisisId into evaluacionesJoin
                                          from evaluacion in evaluacionesJoin.DefaultIfEmpty()
                                          join postulanteRegistro in repPostulante.Table on evaluacion.PostulanteId equals postulanteRegistro.PostulanteId into postulantesJoin
                                          from postulante in postulantesJoin.DefaultIfEmpty()
                                          join hemocomponenteRegistro in repHemocomponente.Table on prueba.HemocomponenteId equals hemocomponenteRegistro.HemocomponenteId into hemocomponentesJoin
                                          from hemocomponente in hemocomponentesJoin.DefaultIfEmpty()
                                          join responsableRegistro in repUsuario.Table on prueba.ResposableId equals responsableRegistro.UsuarioId into responsablesJoin
                                          from responsable in responsablesJoin.DefaultIfEmpty()
                                          join reaccionRegistro in repTipoReaccion.Table on prueba.TipoReaccionAdversaId equals reaccionRegistro.TipoReaccionAdversaId into reaccionesJoin
                                          from reaccion in reaccionesJoin.DefaultIfEmpty()
                                          where ultimaPruebaIds.Contains(prueba.PruebaCompatibilidadId)
                                          select new
                                          {
                                              prueba.PruebaCompatibilidadId,
                                              prueba.ReceptorId,
                                              prueba.FechaCreacion,
                                              prueba.TipoPruebaCompatibilidadId,
                                              prueba.TipoReaccionAdversaId,
                                              NombreReaccionAdversa = reaccion == null ? "Sin reacción adversa" : reaccion.Nombre,
                                              prueba.ObservacionReaccionAdversa,
                                              prueba.TarjetaLiss,
                                              prueba.Salina,
                                              prueba.Termica,
                                              prueba.Coombs,
                                              NroBolsa = bsAnalisis == null ? "" : bsAnalisis.NroBolsa,
                                              DocumentoPostulante = postulante == null ? "" : postulante.NumeroDocumento,
                                              NumeroLoteDonante = evaluacion == null ? "" : evaluacion.NumeroLoteDonante,
                                              NumeroLoteCandidato = evaluacion == null ? "" : evaluacion.NumeroLoteCandidato,
                                              NombreHemocomponente = hemocomponente == null ? "" : hemocomponente.Nombre,
                                              NombreResponsable = responsable == null ? "" : responsable.Nombres,
                                              ApellidoPaternoResponsable = responsable == null ? "" : responsable.ApellidoPaterno,
                                              ApellidoMaternoResponsable = responsable == null ? "" : responsable.ApellidoMaterno
                                          }).ToList();

                    var detallePorReceptor = detallePruebas
                        .Where(prueba => prueba.ReceptorId.HasValue)
                        .GroupBy(prueba => prueba.ReceptorId.Value)
                        .ToDictionary(grupo => grupo.Key, grupo => grupo.First());

                    var listaFinal = new List<PruebaCompatibilidad>();

                    foreach (var receptor in paginaReceptores)
                    {
                        var resultado = new PruebaCompatibilidad()
                        {
                            PruebaCompatibilidadId = 0,
                            ReceptorId = receptor.ReceptorId,
                            FechaCreacion = DateTime.MinValue,
                            FlagActivo = true,
                            FlagEliminado = false,
                            NombreCompletoReceptor = string.Join(" ", new[]
                            {
                                receptor.ApellidoPaterno,
                                receptor.ApellidoMaterno,
                                receptor.Nombres
                            }.Where(x => !string.IsNullOrWhiteSpace(x))).ToUpper(),
                            DocumentoReceptor = receptor.NroDocumento,
                            HistoriaClinicaReceptor = receptor.NroHistoriaClinica,
                            NombreHemocomponente = "Sin compatibilidad registrada",
                            NombreReaccionAdversa = "Sin reacción adversa"
                        };

                        if (detallePorReceptor.ContainsKey(receptor.ReceptorId))
                        {
                            var detalle = detallePorReceptor[receptor.ReceptorId];
                            resultado.PruebaCompatibilidadId = detalle.PruebaCompatibilidadId;
                            resultado.FechaCreacion = detalle.FechaCreacion;
                            resultado.TipoPruebaCompatibilidadId = detalle.TipoPruebaCompatibilidadId;
                            resultado.TipoReaccionAdversaId = detalle.TipoReaccionAdversaId;
                            resultado.NombreReaccionAdversa = detalle.NombreReaccionAdversa;
                            resultado.ObservacionReaccionAdversa = detalle.ObservacionReaccionAdversa;
                            resultado.TarjetaLiss = detalle.TarjetaLiss;
                            resultado.Salina = detalle.Salina;
                            resultado.Termica = detalle.Termica;
                            resultado.Coombs = detalle.Coombs;
                            resultado.NroBolsa = detalle.NroBolsa;
                            resultado.DocumentoPostulante = detalle.DocumentoPostulante;
                            resultado.NroLote = !string.IsNullOrWhiteSpace(detalle.NumeroLoteDonante)
                                ? detalle.NumeroLoteDonante
                                : detalle.NumeroLoteCandidato;
                            resultado.NombreHemocomponente = string.IsNullOrWhiteSpace(detalle.NombreHemocomponente)
                                ? "No registrado"
                                : detalle.NombreHemocomponente;
                            resultado.NombreResponsable = string.Join(" ", new[]
                            {
                                detalle.NombreResponsable,
                                detalle.ApellidoPaternoResponsable,
                                detalle.ApellidoMaternoResponsable
                            }.Where(x => !string.IsNullOrWhiteSpace(x))).ToUpper();
                        }

                        listaFinal.Add(resultado);
                    }

                    return listaFinal;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarUltimasPruebasCompatibilidad."
                          , new object[] { null });
                }
            }
        }

        public override BSAnalisis ObtenerAnalisis(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<ExamenComplementario> repExaC = new EfRepositorio<ExamenComplementario>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmacenRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista = (from a in repAnalisis.Table
                                 join b in repEvaluacion.Table on a.BSAnalisisId equals b.BSAnalisisId
                                 join c in repPostulante.Table on b.PostulanteId equals c.PostulanteId
                                 join d in repGrupo.Table on c.GrupoId equals d.GrupoId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join e in repFactor.Table on c.FactorId equals e.FactorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join f in repExaC.Table on b.ExamenComplementarioId equals f.ExamenComplementarioId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 where a.BSAnalisisId == id
                                 select new
                                 {
                                     a.BSAnalisisId,
                                     b.EvaluacionId,
                                     c.PostulanteId,
                                     c.NumeroDocumento,
                                     c.Nombres,
                                     c.ApellidoPaterno,
                                     c.ApellidoMaterno,
                                     a.NroBolsa,
                                     b.NumeroLoteDonante,
                                     b.NumeroLoteCandidato,
                                     //b.NumeroLoteTemporal,
                                     a.CodigoFabBolsa,
                                     NombreGrupo = q1 == null ? "" : q1.Nombre,
                                     NombreFactor = q2 == null ? "" : q2.Nombre,
                                     a.TamizajeAntiChagas,
                                     a.TamizajeAntiCoreVHB,
                                     a.TamizajeAntiHTLV,
                                     a.TamizajeAntiVHC,
                                     a.TamizajeAntiVIH,
                                     a.TamizajeHBSAg,
                                     a.TamizajeSifilis,
                                     a.TamizajeApto,
                                     a.UsuarioTamizajeId,
                                     a.FechaTamizaje,
                                     a.NroHoras,
                                     a.FechaExpedicion,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     FenotipoRH = q3 == null ? "" : q3.FenotipoRh,
                                     a.SelloCalidad,
                                     a.RAIId
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new BSAnalisis()
                                      {
                                          BSAnalisisId = a.BSAnalisisId,
                                          EvaluacionId = a.EvaluacionId,
                                          PostulanteId = a.PostulanteId,
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante, // == null ? a.NumeroLoteTemporal : a.NumeroLoteDonante,
                                          CodigoFabBolsa = a.CodigoFabBolsa,
                                          NombreGrupo = a.NombreGrupo,
                                          NombreFactor = a.NombreFactor,
                                          TamizajeAntiChagas = a.TamizajeAntiChagas,
                                          TamizajeAntiCoreVHB = a.TamizajeAntiCoreVHB,
                                          TamizajeAntiHTLV = a.TamizajeAntiHTLV,
                                          TamizajeAntiVHC = a.TamizajeAntiVHC,
                                          TamizajeAntiVIH = a.TamizajeAntiVIH,
                                          TamizajeHBSAg = a.TamizajeHBSAg,
                                          TamizajeSifilis = a.TamizajeSifilis,
                                          TamizajeApto = a.TamizajeApto,
                                          UsuarioTamizajeId = a.UsuarioTamizajeId,
                                          FechaTamizaje = a.FechaTamizaje,
                                          NroHoras = (a.NroHoras != null) ? a.NroHoras.Value : 0,
                                          FechaExpedicion = a.FechaExpedicion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          NombrePostulante = string.Format("{0} {1} {2}", a.ApellidoPaterno, a.ApellidoMaterno, a.Nombres).ToUpper(),
                                          NumeroDocumento = a.NumeroDocumento,
                                          FenotipoRH = a.FenotipoRH,
                                          SelloCalidad = string.IsNullOrEmpty(a.SelloCalidad) ? "" : a.SelloCalidad,
                                          RAIId = a.RAIId
                                      }).FirstOrDefault();

                    // El sello puede haberse registrado en el detalle de almacenamiento
                    // antes de existir en la cabecera. Se prioriza ese valor y, si no hay
                    // ninguno, se conserva el de BSAnalisis como respaldo.
                    if (listaFinal != null)
                    {
                        var selloDetalle = repAlmacenRegistro.Table
                            .Where(x => x.BSAnalisisId == id && x.SelloCalidad != null && x.SelloCalidad != "")
                            .OrderByDescending(x => x.FechaModificacion ?? x.FechaCreacion)
                            .Select(x => x.SelloCalidad)
                            .FirstOrDefault();

                        if (!String.IsNullOrWhiteSpace(selloDetalle))
                        {
                            listaFinal.SelloCalidad = selloDetalle.Trim();
                        }
                    }

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerAnalisis."
                          , new object[] { null });
                }
            }
        }
        public override Evaluacion ObtenerAnalisisEvaluacion(int analisisId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                 join d in repFactor.Table on a.FactorId equals d.FactorId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join e in repGrupo.Table on a.GrupoId equals e.GrupoId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join f in repReceptor.Table on b.ReceptorId equals f.ReceptorId
                                 where c.BSAnalisisId == analisisId
                                 orderby a.Nombres + a.ApellidoPaterno + a.ApellidoMaterno ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     b.FechaCreacion,
                                     a.NumeroDocumento,
                                     EvaluacionId = b.EvaluacionId,
                                     EstadoEvaluacionId = b.EstadoEvaluacionId,
                                     CodigoEvaluacion = b.CodigoEvaluacion,
                                     BSAnalisisId = c.BSAnalisisId,
                                     NroBolsa = c.NroBolsa,
                                     FactorId = q1 == null? 0 : q1.FactorId,
                                     NombreFactor = q1 == null ? "" : q1.Nombre,
                                     GrupoId = q2 == null ? 0 : q2.GrupoId,
                                     NombreGrupo = q2 == null ? "" : q2.Nombre,
                                     RNombres = f.Nombres,
                                     RApellidoPaterno = f.ApellidoPaterno,
                                     RApellidoMaterno = f.ApellidoMaterno
                                 });

                    var listaFinal = (from a in lista.ToList().Distinct()
                                      select new Evaluacion()
                                      {
                                          PostulanteId = a.PostulanteId,
                                          CodigoPostulante = a.CodigoPostulante,
                                          NombreCompleto = a.ApellidoPaterno.ToUpper() + " " + a.ApellidoMaterno.ToUpper() + " " + a.Nombres.ToUpper(),
                                          FechaCreacion = a.FechaCreacion,
                                          EvaluacionId = a.EvaluacionId,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisisId = a.BSAnalisisId,
                                          NroBolsa = a.NroBolsa,
                                          Receptor = new Receptor()
                                          {
                                              Nombres = a.RNombres,
                                              ApellidoMaterno = a.RApellidoMaterno,
                                              ApellidoPaterno = a.RApellidoPaterno
                                          },
                                          Postulante = new Postulante()
                                          {
                                              Nombres = a.Nombres,
                                              ApellidoMaterno = a.ApellidoMaterno,
                                              ApellidoPaterno = a.ApellidoPaterno,
                                              PostulanteId = a.PostulanteId,
                                              GrupoId = a.GrupoId,
                                              FactorId = a.FactorId,
                                              NumeroDocumento = a.NumeroDocumento,
                                              CodigoPostulante = a.CodigoPostulante,
                                              Factor = new Factor()
                                              {
                                                  FactorId = a.FactorId,
                                                  Nombre = a.NombreFactor
                                              },
                                              Grupo = new Grupo()
                                              {
                                                  GrupoId = a.GrupoId,
                                                  Nombre = a.NombreGrupo
                                              }
                                          }
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerAnalisisEvaluacion."
                          , new object[] { null });
                }
            }
        }
        public override List<TipoEliminacionE> ListarTipoEliminacionE()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                   

                    var data = ctx.Database.SqlQuery<TipoEliminacionE>("[sp_ListarTipoEliminacionE]").ToList();

                    return data;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarTipoEliminacionE."
                          , new object[] { null });
                }
            }
        }
        public override ValidaLoteApto ValidarLoteAptoDonante(int bsId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    object[] parameters = { bsId };

                    var data = ctx.Database.SqlQuery<ValidaLoteApto>("[SP_ValidarLoteAptoDonante] {0}", parameters).FirstOrDefault();

                    return data;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ValidarLoteAptoDonante."
                          , new object[] { null });
                }
            }
        }
        public override ValidaLoteApto ValidarNroBolsaAptoDonante(int bsAnio, string bsBolsa)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    object[] parameters = { bsAnio, bsBolsa };

                    var data = ctx.Database.SqlQuery<ValidaLoteApto>("[SP_ValidarNroBolsaAptoDonante] {0}, {1}", parameters).FirstOrDefault();

                    return data;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ValidarLoteAptoDonante."
                          , new object[] { null });
                }
            }
        }
        #endregion

        #region Extraccion
        public override void RegistrarExtraccion(BSAnalisis bsAnalisis)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSAnalisis> rep = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> rep1 = new EfRepositorio<Evaluacion>(ctx);

                    var evaluacion = rep1.GetById(bsAnalisis.EvaluacionId);
                    evaluacion.TipoEvaluacionId = (int)TipoEvaluacion.Donante;
                    var nroLoteBolsa = "";

                    if (bsAnalisis.BSAnalisisId == 0)
                    {
                        if (string.IsNullOrEmpty(evaluacion.NumeroLoteDonante))
                        {
                            var correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonante(bsAnalisis.CreadoPor);
                            evaluacion.NumeroLoteDonante = correlativo.Valor.ToString();
                            nroLoteBolsa = DateTime.Now.Year.ToString() + correlativo.Valor.ToString().PadLeft(7, '0');
                            bsAnalisis.NroBolsa = nroLoteBolsa;
                        }
                        else
                            bsAnalisis.NroBolsa = evaluacion.NroLoteBolsa;

                        bsAnalisis.EvaluacionId = evaluacion.EvaluacionId;

                        rep.Insert(bsAnalisis);
                        evaluacion.BSAnalisisId = bsAnalisis.BSAnalisisId;
                        evaluacion.FechaModificacion = bsAnalisis.FechaModificacion;
                        evaluacion.ModificadoPor = bsAnalisis.ModificadoPor;
                       
                        evaluacion.NroLoteBolsa = nroLoteBolsa;
                        evaluacion.FechaNumeroLoteCandidato = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                        evaluacion.MostrarTamizaje = true;
                        evaluacion.MostrarExtraccion = false;
                        rep1.Update(evaluacion);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(evaluacion.NumeroLoteDonante))
                        {
                            var correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonante(bsAnalisis.ModificadoPor);
                            nroLoteBolsa = DateTime.Now.Year.ToString() + correlativo.Valor.ToString().PadLeft(7, '0');
                            
                            evaluacion.NroLoteBolsa = nroLoteBolsa;
                            evaluacion.FechaNumeroLoteCandidato = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                            bsAnalisis.NroBolsa = nroLoteBolsa;
                            evaluacion.NumeroLoteDonante = correlativo.Valor.ToString();
                        }
                        evaluacion.FechaModificacion = bsAnalisis.FechaModificacion;
                        evaluacion.ModificadoPor = bsAnalisis.ModificadoPor;
                        if (evaluacion.TipoEvaluacionId == (int)TipoEvaluacion.Donante)
                            evaluacion.MostrarTamizaje = true;
                        else
                            evaluacion.MostrarTamizaje = false;
                        evaluacion.MostrarExtraccion = false;
                        rep1.Update(evaluacion);
                        var bsAnalisis2 = rep.GetById(bsAnalisis.BSAnalisisId);
                        bsAnalisis2.UsuarioExtraccionId = bsAnalisis.UsuarioExtraccionId;
                        bsAnalisis2.FechaExtraccion = bsAnalisis.FechaExtraccion;
                        bsAnalisis2.NroBolsa = bsAnalisis.NroBolsa;
                        bsAnalisis2.CodigoFabBolsa = bsAnalisis.CodigoFabBolsa;
                        bsAnalisis2.NroHoras = bsAnalisis.NroHoras;
                        bsAnalisis2.FechaExpedicion = bsAnalisis.FechaExpedicion;
                        bsAnalisis2.ModificadoPor = bsAnalisis.ModificadoPor;
                        rep.Update(bsAnalisis2);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarExtraccion."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarExtraccionEGB(BSAnalisis bsAnalisis)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSAnalisis> rep = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> rep1 = new EfRepositorio<Evaluacion>(ctx);

                    var evaluacion = rep1.GetById(bsAnalisis.EvaluacionId);
                    evaluacion.TipoEvaluacionId = (int)TipoEvaluacion.Donante;
                    var nroLoteBolsa = "";

                    if (bsAnalisis.BSAnalisisId == 0)
                    {
                        nroLoteBolsa = bsAnalisis.NroBolsa;
                        bsAnalisis.NroBolsa = nroLoteBolsa;
                        evaluacion.NumeroLoteDonante = bsAnalisis.NroLote;

                        bsAnalisis.EvaluacionId = evaluacion.EvaluacionId;

                        rep.Insert(bsAnalisis);
                        evaluacion.BSAnalisisId = bsAnalisis.BSAnalisisId;
                        evaluacion.FechaModificacion = bsAnalisis.FechaModificacion;
                        evaluacion.ModificadoPor = bsAnalisis.ModificadoPor;

                        evaluacion.NroLoteBolsa = nroLoteBolsa;
                        evaluacion.FechaNumeroLoteCandidato = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                        evaluacion.MostrarTamizaje = true;
                        evaluacion.MostrarExtraccion = false;
                        rep1.Update(evaluacion);
                    }
                    else
                    {
                       
                        
                        nroLoteBolsa = bsAnalisis.NroBolsa;
                        bsAnalisis.NroBolsa = nroLoteBolsa;
                        evaluacion.NumeroLoteDonante = bsAnalisis.NroLote;
                        evaluacion.FechaNumeroLoteCandidato = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                        evaluacion.NroLoteBolsa = nroLoteBolsa;

                        evaluacion.FechaModificacion = bsAnalisis.FechaModificacion;
                        evaluacion.ModificadoPor = bsAnalisis.ModificadoPor;
                        if (evaluacion.TipoEvaluacionId == (int)TipoEvaluacion.Donante)
                            evaluacion.MostrarTamizaje = true;
                        else
                            evaluacion.MostrarTamizaje = false;
                        evaluacion.MostrarExtraccion = false;
                        rep1.Update(evaluacion);
                        var bsAnalisis2 = rep.GetById(bsAnalisis.BSAnalisisId);
                        bsAnalisis2.UsuarioExtraccionId = bsAnalisis.UsuarioExtraccionId;
                        bsAnalisis2.FechaExtraccion = bsAnalisis.FechaExtraccion;
                        bsAnalisis2.NroBolsa = bsAnalisis.NroBolsa;
                        bsAnalisis2.CodigoFabBolsa = bsAnalisis.CodigoFabBolsa;
                        bsAnalisis2.NroHoras = bsAnalisis.NroHoras;
                        bsAnalisis2.FechaExpedicion = bsAnalisis.FechaExpedicion;
                        bsAnalisis2.ModificadoPor = bsAnalisis.ModificadoPor;
                        rep.Update(bsAnalisis2);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarExtraccion."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarExtraccionHD(BSAnalisis bsAnalisis)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSAnalisis> rep = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> rep1 = new EfRepositorio<Evaluacion>(ctx);

                    var evaluacion = rep1.GetById(bsAnalisis.EvaluacionId);
                    evaluacion.TipoEvaluacionId = (int)TipoEvaluacion.Donante;
                    var nroLoteBolsa = "";

                    if (bsAnalisis.BSAnalisisId == 0)
                    {
                        if (bsAnalisis.CambioLote == true)
                        {
                            nroLoteBolsa = DateTime.Now.Year.ToString() + bsAnalisis.NroLote.ToString().PadLeft(7, '0');
                            bsAnalisis.NroBolsa = nroLoteBolsa;
                            evaluacion.NumeroLoteDonante = bsAnalisis.NroLote;
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(evaluacion.NumeroLoteDonante))
                            {
                                var correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonanteHD(bsAnalisis.CreadoPor, bsAnalisis.TipoDonanteId);

                                var result = "";
                                if (bsAnalisis.TipoDonanteId == 2)
                                    result = "AFD" + correlativo.Valor.ToString().PadLeft(4, '0');
                                else
                                    result = correlativo.Valor.ToString();

                                evaluacion.NumeroLoteDonante = result;
                                nroLoteBolsa = DateTime.Now.Year.ToString() + result.ToString().PadLeft(7, '0');
                                bsAnalisis.NroBolsa = nroLoteBolsa;
                            }
                            else
                                bsAnalisis.NroBolsa = evaluacion.NroLoteBolsa;
                        }

                        bsAnalisis.EvaluacionId = evaluacion.EvaluacionId;

                        rep.Insert(bsAnalisis);
                        evaluacion.BSAnalisisId = bsAnalisis.BSAnalisisId;
                        evaluacion.FechaModificacion = bsAnalisis.FechaModificacion;
                        evaluacion.ModificadoPor = bsAnalisis.ModificadoPor;

                        evaluacion.NroLoteBolsa = nroLoteBolsa;
                        evaluacion.FechaNumeroLoteCandidato = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                        evaluacion.MostrarTamizaje = true;
                        // La extracción HD permanece disponible después de guardarla.
                        evaluacion.MostrarExtraccion = true;
                        rep1.Update(evaluacion);
                    }
                    else
                    {

                        if (string.IsNullOrEmpty(evaluacion.NumeroLoteDonante))
                        {
                            var correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonanteHD(bsAnalisis.ModificadoPor, bsAnalisis.TipoDonanteId);

                            var result = "";
                            if (bsAnalisis.TipoDonanteId == 2)
                                result = "AFD" + correlativo.Valor.ToString().PadLeft(4, '0');
                            else
                                result = correlativo.Valor.ToString();

                            nroLoteBolsa = DateTime.Now.Year.ToString() + result.ToString().PadLeft(7, '0');

                            evaluacion.NroLoteBolsa = nroLoteBolsa;
                            bsAnalisis.NroBolsa = nroLoteBolsa;
                            evaluacion.NumeroLoteDonante = result;
                        }
                        else
                        {
                            nroLoteBolsa = bsAnalisis.NroBolsa;
                            evaluacion.NroLoteBolsa = nroLoteBolsa;
                            bsAnalisis.NroBolsa = nroLoteBolsa;
                            evaluacion.NumeroLoteDonante = bsAnalisis.NroLote;
                        }

                        evaluacion.FechaNumeroLoteCandidato = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                       

                        evaluacion.FechaModificacion = bsAnalisis.FechaModificacion;
                        evaluacion.ModificadoPor = bsAnalisis.ModificadoPor;
                        if (evaluacion.TipoEvaluacionId == (int)TipoEvaluacion.Donante)
                            evaluacion.MostrarTamizaje = true;
                        else
                            evaluacion.MostrarTamizaje = false;

                        // MostrarExtraccion controla la visibilidad de esta bandeja.
                        // Una edición de extracción no tiene autorización para modificar
                        // esa columna: se excluye explícitamente del UPDATE de Evaluacion.
                        ctx.Entry(evaluacion).Property(x => x.MostrarExtraccion).IsModified = false;
                        rep1.Update(evaluacion);
                        var bsAnalisis2 = rep.GetById(bsAnalisis.BSAnalisisId);
                        bsAnalisis2.UsuarioExtraccionId = bsAnalisis.UsuarioExtraccionId;
                        bsAnalisis2.FechaExtraccion = bsAnalisis.FechaExtraccion;
                        bsAnalisis2.NroBolsa = bsAnalisis.NroBolsa;
                        bsAnalisis2.CodigoFabBolsa = bsAnalisis.CodigoFabBolsa;
                        bsAnalisis2.NroHoras = bsAnalisis.NroHoras;
                        bsAnalisis2.FechaExpedicion = bsAnalisis.FechaExpedicion;
                        bsAnalisis2.ModificadoPor = bsAnalisis.ModificadoPor;
                        rep.Update(bsAnalisis2);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarExtraccion."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarExtraccion(BSAnalisis bsAnalisis, int usuarioId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { bsAnalisis.BSAnalisisId, bsAnalisis.TipoEliminacionEId, bsAnalisis.MotivoEliminacion, usuarioId };

                    ctx.Database.ExecuteSqlCommand("[sp_EliminarExtraccion] {0}, {1}, {2}, {3}", parameters);


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:EliminarExtraccion."
                          , new object[] { null });
                }
            }
        }
        #endregion

        #region Fraccionamiento
        public override List<Evaluacion> ListarFraccionamientoPostulante(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            busquedaGeneral = string.IsNullOrWhiteSpace(busquedaGeneral) ? null : busquedaGeneral.Trim();
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaPostulante> repPruebaPostulante = new EfRepositorio<PruebaPostulante>(ctx);


                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                 join d in repAlmRegistro.Table on b.EvaluacionId equals d.EvaluacionId into p2
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false && b.FlagEliminado == false &&
                                       (anio == null || b.FechaCreacion.Year == anio) &&
                                       (string.IsNullOrEmpty(busquedaGeneral) ||
                                       a.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                       a.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                       a.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                       a.NumeroDocumento.Contains(busquedaGeneral) ||
                                       a.CodigoPostulante.Contains(busquedaGeneral.ToUpper()) ||
                                       c.NroBolsa.Contains(busquedaGeneral.ToUpper()) ||
                                       c.CodigoFabBolsa.Contains(busquedaGeneral.ToUpper()) ||
                                       b.NroLoteBolsa.Contains(busquedaGeneral) ||
                                       b.NumeroLoteCandidato == busquedaGeneral ||
                                       b.NumeroLoteDonante == busquedaGeneral) &&
                                       (string.IsNullOrEmpty(nombre) || a.Nombres.Contains(nombre.ToUpper()) ||
                                        a.ApellidoPaterno.Contains(nombre.ToUpper()) ||
                                        a.ApellidoMaterno.Contains(nombre.ToUpper())) &&
                                       (string.IsNullOrEmpty(nroBolsa) || c.NroBolsa.Contains(nroBolsa.ToUpper())) &&
                                       //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                       b.MostrarExtraccion == true &&
                                       c.UsuarioExtraccionId != null &&
                                       ((b.NumeroLoteCandidato == nroLote || nroLote == null) ||
                                       (b.NumeroLoteDonante == nroLote || nroLote == null)) &&
                                       //b.MostrarTamizaje == true //&&
                                       (c.TamizajeApto == true || c.TamizajeApto == null) &&
                                       b.InstitucionId ==null
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     b.FechaCreacion,
                                     b.NroLoteBolsa,
                                     EvaluacionId = b.EvaluacionId,
                                     EstadoEvaluacionId = b.EstadoEvaluacionId,
                                     CodigoEvaluacion = b.CodigoEvaluacion,
                                     BSAnalisisId = c.BSAnalisisId,
                                     NroBolsa = c.NroBolsa,
                                     CodigoFabBolsa = c.CodigoFabBolsa,
                                     c.TipoEliminacionEId,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     b.TipoDonanteId,
                                     //b.NumeroLoteTemporal,
                                     TamizajeApto = c.TamizajeApto,
                                     // La unión es de uno a muchos. Se conserva solamente la
                                     // existencia del almacenamiento para no duplicar la evaluación
                                     // antes de aplicar la paginación.
                                     AlmacenRegistroId = p2.Any() ? b.EvaluacionId : 0,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     FlagPruebas = (from a in repPruebaPostulante.Table
                                                    where a.EvaluacionId == b.EvaluacionId &&
                                                    a.FlagEliminado == false
                                                    select a).Count() > 0,
                                     FlagFracciona = (from a in repFraccionamiento.Table
                                                      where a.BSAnalisisId == c.BSAnalisisId &&
                                                      a.FlagEliminado == false
                                                      select a).Count() > 0
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Evaluacion()
                                      {
                                          PostulanteId = a.PostulanteId,
                                          CodigoPostulante = a.CodigoPostulante,
                                          NombreCompleto = a.ApellidoPaterno.ToUpper() + " " + a.ApellidoMaterno.ToUpper() + " " + a.Nombres.ToUpper(),
                                          FechaCreacion = a.FechaCreacion,
                                          EvaluacionId = a.EvaluacionId,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisisId = a.BSAnalisisId,
                                          NroBolsa = a.NroBolsa,
                                          NroLoteBolsa = a.NroLoteBolsa,
                                          CodigoFabBolsa = a.CodigoFabBolsa,
                                          TipoEliminacionEId = a.TipoEliminacionEId == null ? 0 : a.TipoEliminacionEId.Value,
                                          TipoDonanteId = a.TipoDonanteId,
                                          //NroLote = a.NroLote,
                                          NumeroLoteCandidato = a.NumeroLoteCandidato,
                                          NumeroLoteDonante = a.NumeroLoteDonante,
                                          //NumeroLoteTemporal = a.NumeroLoteTemporal,
                                          TamizajeApto = a.TamizajeApto,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          FlagPruebas = a.FlagPruebas,
                                          FlagFracciona = a.FlagFracciona
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarFraccionamientoPostulante."
                          , new object[] { null });
                }
            }
        }
        public override List<ListarFraccionamiento> ListarHemoFraccionamiento(int idEval, int idBS, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { idEval, idBS };

                    var data = ctx.Database.SqlQuery<ListarFraccionamiento>("[sp_FraccionamientoListar] {0}, {1}", parameters).ToList();

                    nroTotalRegistros = data.Count();

                    return data;

                    //               IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    //               IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    //               IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    //               IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    //               IRepositorio<AlmacenRegistro> repAlmacenRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    //IRepositorio<TipoEliminacionH> repTipoEli = new EfRepositorio<TipoEliminacionH>(ctx);

                    //               var lista1 = (from a in repHemocomponente.Table
                    //                             where a.FlagActivo == true &&
                    //                                   a.FlagEliminado == false
                    //                             orderby a.HemocomponenteId ascending
                    //                             select new
                    //                             {
                    //                                 a.HemocomponenteId,
                    //                                 a.Nombre,
                    //                                 a.Valor,
                    //                                 DiasVigencia = (a.Vigencia == null) ? 0 : a.Vigencia,
                    //                                 a.FechaCreacion,
                    //                                 a.FlagActivo,
                    //                                 a.FlagEliminado
                    //                             });

                    //               var lista2 = (from a in repEvaluacion.Table
                    //                             join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                    //                             join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId into p1
                    //                             from q1 in p1.DefaultIfEmpty()
                    //                             join d in repAlmacenRegistro.Table on q1.BSFraccionamientoId equals d.BSFraccionamientoId into p2
                    //                             from q2 in p2.DefaultIfEmpty()
                    //			  join e in repTipoEli.Table on q1.TipoEliminacionHId equals e.TipoEliminacionHId into p3
                    //                             from q3 in p3.DefaultIfEmpty()
                    //                             where a.EvaluacionId == idEval &&
                    //                                   b.BSAnalisisId == idBS &&
                    //                                   //b.TamizajeApto == true &&
                    //                                   a.MostrarExtraccion == true //&&
                    //                                                         //a.MostrarTamizaje == true
                    //                             select new
                    //                             {
                    //                                 a.EvaluacionId,
                    //                                 a.InstitucionId,
                    //                                 b.BSAnalisisId,
                    //                                 b.FechaExtraccion,
                    //                                 BSFraccionamientoId = q1 == null ? 0 : q1.BSFraccionamientoId,
                    //                                 HemocomponenteId = q1 == null ? 0 : q1.HemocomponenteId,
                    //                                 ValorIngresado = q1 == null ? 0 : q1.Valor,
                    //                                 AlmacenRegistroId = q2 == null ? 0 : q2.AlmacenRegistroId,
                    //                                 NroBolsaHemo = q1 == null ? null : q1.NroBolsaHemo,
                    //                                 TipoEliminacionHId = q3 == null ? 0 : q3.TipoEliminacionHId,
                    //                                 NombreEli = q3 == null ? null : q3.Nombre,
                    //                                 FechaVcto = q1 == null ? null : q1.FechaVencimiento
                    //                             });

                    //               nroTotalRegistros = lista1.Count();
                    //               lista1 = lista1.Skip((page - 1) * rows).Take(rows);

                    //               var fechaExtracion = default(DateTime?);
                    //               try
                    //               {
                    //                   fechaExtracion = lista2.FirstOrDefault().FechaExtraccion;
                    //               }
                    //               catch {
                    //               }

                    //               var listaFinal = (from a in lista1.ToList()
                    //                                 join b in lista2.ToList() on a.HemocomponenteId equals b.HemocomponenteId into p1
                    //                                 from q1 in p1.DefaultIfEmpty()                                      
                    //                                 select new BSFraccionamiento()
                    //                                 {
                    //                                     EvaluacionId = q1 == null ? 0 : q1.EvaluacionId,
                    //                                     BSAnalisisId = q1 == null ? 0 : q1.BSAnalisisId,
                    //                                     BSFraccionamientoId = q1 == null ? 0 : q1.BSFraccionamientoId,
                    //                                     HemocomponenteId = a.HemocomponenteId,
                    //                                     NombreHemocomponente = a.Nombre,
                    //                                     ValorHemocomponente = a.Valor,
                    //                                     FechaCreacion = a.FechaCreacion,
                    //                                     Valor = q1 == null ? 0 : q1.ValorIngresado,
                    //                                     NroBolsaHemo = q1 == null ? "" : q1.NroBolsaHemo,
                    //                                     FechaVencimiento = fechaExtracion == null ? DateTime.Now.AddDays(Convert.ToDouble(a.DiasVigencia)) : q1 == null ? fechaExtracion.Value.AddDays(Convert.ToDouble(a.DiasVigencia)) : q1.InstitucionId == null ? fechaExtracion.Value.AddDays(Convert.ToDouble(a.DiasVigencia)) : q1.FechaVcto,
                    //                                     AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                    //                                     TipoEliminacionH = new TipoEliminacionH() { TipoEliminacionHId = q1 == null ? 0 : q1.TipoEliminacionHId, Nombre = q1 == null ? null : q1.NombreEli },
                    //                                     FlagActivo = a.FlagActivo,
                    //                                     FlagEliminado = a.FlagEliminado
                    //                                 }).ToList();

                    //               return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarHemoFraccionamiento."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarHemoFraccionamiento(List<BSFraccionamiento> bsFraccionamiento)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    foreach (var item in bsFraccionamiento)
                    {
                        IRepositorio<BSFraccionamiento> rep = new EfRepositorio<BSFraccionamiento>(ctx);

                        if (item.BSFraccionamientoId == 0)
                        {
                            if (item.Valor > 0)
                                rep.Insert(item);
                        }
                        else
                        {
                            var bsFraccionamiento2 = rep.GetById(item.BSFraccionamientoId);
                            bsFraccionamiento2.Valor = item.Valor;
                            bsFraccionamiento2.NroBolsaHemo = item.NroBolsaHemo;
                            bsFraccionamiento2.FechaModificacion = item.FechaModificacion;
                            bsFraccionamiento2.FechaVencimiento = item.FechaVencimiento;
                            bsFraccionamiento2.ModificadoPor = item.ModificadoPor;
                            rep.Update(bsFraccionamiento2);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarHemoFraccionamiento."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarHemoFraccionamiento(BSFraccionamiento bsFraccionamiento)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<BSFraccionamiento> rep = new EfRepositorio<BSFraccionamiento>(ctx);

                    if (bsFraccionamiento.BSFraccionamientoId == 0)
                    {
                        rep.Insert(bsFraccionamiento);                        
                    }
                    else
                    {
                        var bsFraccionamiento2 = rep.GetById(bsFraccionamiento.BSFraccionamientoId);
                        bsFraccionamiento2.Valor = bsFraccionamiento.Valor;
                        bsFraccionamiento2.NroBolsaHemo = bsFraccionamiento.NroBolsaHemo;
                        bsFraccionamiento2.FechaModificacion = bsFraccionamiento.FechaModificacion;
                        bsFraccionamiento2.FechaVencimiento = bsFraccionamiento.FechaVencimiento;
                        bsFraccionamiento2.ModificadoPor = bsFraccionamiento.ModificadoPor;
                        rep.Update(bsFraccionamiento2);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarHemoFraccionamiento."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarHemoFraccionamientoUpd(BSFraccionamiento bsFraccionamiento)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<BSFraccionamiento> rep = new EfRepositorio<BSFraccionamiento>(ctx);

                    if (bsFraccionamiento.BSFraccionamientoId == 0)
                    {
                        rep.Insert(bsFraccionamiento);
                    }
                    else
                    {
                        var bsFraccionamiento2 = rep.GetById(bsFraccionamiento.BSFraccionamientoId);
                        bsFraccionamiento2.Valor = bsFraccionamiento.Valor;
                        bsFraccionamiento2.NroBolsaHemo = bsFraccionamiento.NroBolsaHemo;
                        bsFraccionamiento2.FechaModificacion = bsFraccionamiento.FechaModificacion;
                        bsFraccionamiento2.FechaVencimiento = bsFraccionamiento.FechaVencimiento;
                        bsFraccionamiento2.ModificadoPor = bsFraccionamiento.ModificadoPor;
                        rep.Update(bsFraccionamiento2);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarHemoFraccionamiento."
                          , new object[] { null });
                }
            }
        }
        #endregion

        #region Tamizaje       
        public override void RegistrarAnalisisTamizaje(BSAnalisis bsAnalisis)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSAnalisis> rep = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> rep1 = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<ExamenComplementario> repExamenComplementario = new EfRepositorio<ExamenComplementario>(ctx);
                    var examenComplementario = (from a in repExamenComplementario.Table
                                                join b in rep1.Table on a.ExamenComplementarioId equals b.ExamenComplementarioId
                                                where b.EvaluacionId == bsAnalisis.EvaluacionId
                                                select a).FirstOrDefault();
                    if (bsAnalisis.BSAnalisisId == 0)
                    {
                        bsAnalisis.EvaluacionId = bsAnalisis.EvaluacionId;

                        rep.Insert(bsAnalisis);

                        var evaluacion = rep1.GetById(bsAnalisis.EvaluacionId);
                        evaluacion.BSAnalisisId = bsAnalisis.BSAnalisisId;
                        evaluacion.FechaModificacion = bsAnalisis.FechaModificacion;
                        evaluacion.ModificadoPor = bsAnalisis.ModificadoPor;
                        rep1.Update(evaluacion);
                    }
                    else
                    {
                        var bsAnalisis2 = rep.GetById(bsAnalisis.BSAnalisisId);
                        bsAnalisis2.EvaluacionId = bsAnalisis2.EvaluacionId == null ? bsAnalisis.EvaluacionId : bsAnalisis2.EvaluacionId;
                        bsAnalisis2.TamizajeAntiChagas = bsAnalisis.TamizajeAntiChagas;
                        bsAnalisis2.TamizajeAntiCoreVHB = bsAnalisis.TamizajeAntiCoreVHB;
                        bsAnalisis2.TamizajeAntiHTLV = bsAnalisis.TamizajeAntiHTLV;
                        bsAnalisis2.TamizajeAntiVHC = bsAnalisis.TamizajeAntiVHC;
                        bsAnalisis2.TamizajeAntiVIH = bsAnalisis.TamizajeAntiVIH;
                        bsAnalisis2.TamizajeHBSAg = bsAnalisis.TamizajeHBSAg;
                        bsAnalisis2.TamizajeSifilis = bsAnalisis.TamizajeSifilis;
                        bsAnalisis2.FechaModificacion = bsAnalisis.FechaModificacion;
                        bsAnalisis2.ModificadoPor = bsAnalisis.ModificadoPor;
                        bsAnalisis2.TamizajeApto = bsAnalisis.TamizajeApto;
                        bsAnalisis2.FechaTamizaje = bsAnalisis.FechaTamizaje;
                        bsAnalisis2.UsuarioTamizajeId = bsAnalisis.UsuarioTamizajeId;
                        rep.Update(bsAnalisis2);
                    }


                    examenComplementario.VDRLRPR = bsAnalisis.TamizajeSifilis == null ? string.Empty : (bsAnalisis.TamizajeSifilis == true ? "Reactivo" : "No Reactivo");
                    examenComplementario.AntiVIH = bsAnalisis.TamizajeAntiVIH == null ? string.Empty : (bsAnalisis.TamizajeAntiVIH == true ? "Reactivo" : "No Reactivo");
                    examenComplementario.HBsAg = bsAnalisis.TamizajeHBSAg == null ? string.Empty : (bsAnalisis.TamizajeHBSAg == true ? "Reactivo" : "No Reactivo");
                    examenComplementario.AntiCoreVHB = bsAnalisis.TamizajeAntiCoreVHB == null ? string.Empty : (bsAnalisis.TamizajeAntiCoreVHB == true ? "Reactivo" : "No Reactivo");
                    examenComplementario.AntiVHC = bsAnalisis.TamizajeAntiVHC == null ? string.Empty : (bsAnalisis.TamizajeAntiVHC == true ? "Reactivo" : "No Reactivo");
                    examenComplementario.AntiHTLV = bsAnalisis.TamizajeAntiHTLV == null ? string.Empty : (bsAnalisis.TamizajeAntiHTLV == true ? "Reactivo" : "No Reactivo");
                    examenComplementario.AntiChagas = bsAnalisis.TamizajeAntiChagas == null ? string.Empty : (bsAnalisis.TamizajeAntiChagas == true ? "Reactivo" : "No Reactivo");

                    repExamenComplementario.Update(examenComplementario);

                    var evaluacion2 = rep1.GetById(bsAnalisis.EvaluacionId);
                    evaluacion2.FechaModificacion = DateTime.Now;
                    evaluacion2.MostrarTamizaje = false;
                    evaluacion2.MostrarExtraccion = true;
                    rep1.Update(evaluacion2);

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarAnalisisTamizaje."
                          , new object[] { null });
                }
            }
        }
        public override ResultadoTamizaje ObtenerResultadoTamizaje(int bsAnalisisId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    object[] parameters = { bsAnalisisId };

                    var data = ctx.Database.SqlQuery<ResultadoTamizaje>("[sp_ObtenerResultadoTamizaje] {0}", parameters).ToList().FirstOrDefault();

                    return data;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerResultadoTamizaje."
                          , new object[] { null });
                }
            }
        }
        #endregion

        #region Almacenamiento Fraccionamiento
        public override List<Evaluacion> ListarAlmacenamientoPostulante(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            busquedaGeneral = string.IsNullOrWhiteSpace(busquedaGeneral) ? null : busquedaGeneral.Trim();
            var terminoBusqueda = busquedaGeneral == null ? string.Empty : busquedaGeneral.ToUpperInvariant();
            var tieneBusquedaGeneral = !string.IsNullOrEmpty(terminoBusqueda);
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaPostulante> repPruebaPostulante = new EfRepositorio<PruebaPostulante>(ctx);


                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                 join d in repAlmRegistro.Table on b.EvaluacionId equals d.EvaluacionId into p2
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       (anio == null || b.FechaCreacion.Year == anio) &&
                                       (!tieneBusquedaGeneral ||
                                        a.Nombres.Contains(terminoBusqueda) ||
                                        a.ApellidoPaterno.Contains(terminoBusqueda) ||
                                        a.ApellidoMaterno.Contains(terminoBusqueda) ||
                                        (a.ApellidoPaterno + " " + a.ApellidoMaterno + " " + a.Nombres).Contains(terminoBusqueda) ||
                                        // NroLote mostrado: el del donante tiene prioridad; si no existe, se muestra el candidato.
                                        (b.NumeroLoteDonante != null && b.NumeroLoteDonante.Contains(terminoBusqueda)) ||
                                        (b.NumeroLoteDonante == null && b.NumeroLoteCandidato != null && b.NumeroLoteCandidato.Contains(terminoBusqueda))) &&
                                       (string.IsNullOrEmpty(nombre) || a.Nombres.Contains(nombre.ToUpper()) ||
                                        a.ApellidoPaterno.Contains(nombre.ToUpper()) ||
                                        a.ApellidoMaterno.Contains(nombre.ToUpper())) &&
                                       (string.IsNullOrEmpty(nroBolsa) || c.NroBolsa.Contains(nroBolsa.ToUpper())) &&
                                       b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                       b.MostrarExtraccion == true &&
                                       ((b.NumeroLoteCandidato == nroLote || nroLote == null) ||
                                       (b.NumeroLoteDonante == nroLote || nroLote == null)) &&
                                       c.UsuarioFraccionaId != null &&
                                       b.InstitucionId == null  //&&
                                                              //c.TamizajeApto == true
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     b.FechaCreacion,
                                     b.NroLoteBolsa,
                                     EvaluacionId = b.EvaluacionId,
                                     EstadoEvaluacionId = b.EstadoEvaluacionId,
                                     CodigoEvaluacion = b.CodigoEvaluacion,
                                     BSAnalisisId = c.BSAnalisisId,
                                     NroBolsa = c.NroBolsa,
                                     CodigoFabBolsa = c.CodigoFabBolsa,
                                     //NroLote = q1 == null ? "" : q1.NroLote,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     c.TipoEliminacionEId,
                                     b.TipoDonanteId,
                                     //b.NumeroLoteTemporal,
                                     TamizajeApto = c.TamizajeApto,
                                     // Una evaluación puede tener varios registros de almacén.
                                     // EXISTS mantiene una sola fila antes de contar y paginar.
                                     AlmacenRegistroId = p2.Any() ? b.EvaluacionId : 0,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     FlagPruebas = (from a in repPruebaPostulante.Table
                                                    where a.EvaluacionId == b.EvaluacionId &&
                                                    a.FlagEliminado == false
                                                    select a).Count() > 0
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Evaluacion()
                                      {
                                          PostulanteId = a.PostulanteId,
                                          CodigoPostulante = a.CodigoPostulante,
                                          NombreCompleto = a.ApellidoPaterno.ToUpper() + " " + a.ApellidoMaterno.ToUpper() + " " + a.Nombres.ToUpper(),
                                          FechaCreacion = a.FechaCreacion,
                                          EvaluacionId = a.EvaluacionId,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisisId = a.BSAnalisisId,
                                          NroBolsa = a.NroBolsa,
                                          NroLoteBolsa = a.NroLoteBolsa,
                                          CodigoFabBolsa = a.CodigoFabBolsa,
                                          //NroLote = a.NroLote,
                                          NumeroLoteCandidato = a.NumeroLoteCandidato,
                                          NumeroLoteDonante = a.NumeroLoteDonante,
                                          TipoEliminacionEId = a.TipoEliminacionEId == null ? 0 : a.TipoEliminacionEId.Value,
                                          TipoDonanteId = a.TipoDonanteId,
                                          //NumeroLoteTemporal = a.NumeroLoteTemporal,
                                          TamizajeApto = a.TamizajeApto,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          FlagPruebas = a.FlagPruebas
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarAlmacenamientoPostulante."
                          , new object[] { null });
                }
            }
        }
        public override List<ListarAlmacenamientoFracc> ListarHemoAlmacenar(int idEval, int idBS, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    object[] parameters = { idEval, idBS };

                    var data = ctx.Database.SqlQuery<ListarAlmacenamientoFracc>("[sp_AlmacenarFraccListar] {0}, {1}", parameters).ToList();

                    nroTotalRegistros = data.Count();

                    return data.Skip((page - 1) * rows).Take(rows).ToList();

                    //IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    //IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    //IRepositorio<BSFraccionamiento> repFraccionamient = new EfRepositorio<BSFraccionamiento>(ctx);
                    //IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    //IRepositorio<AlmacenRegistro> repAlmacenReg = new EfRepositorio<AlmacenRegistro>(ctx);

                    //var lista1 = (from a in repEvaluacion.Table
                    //              join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                    //              join c in repFraccionamient.Table on b.BSAnalisisId equals c.BSAnalisisId
                    //              join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                    //              join e in repAlmacenReg.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p0
                    //              from q0 in p0.DefaultIfEmpty()
                    //              where a.EvaluacionId == idEval &&
                    //                    b.BSAnalisisId == idBS &&
                    //                    c.Valor > 0 &&
                    //                    a.InstitucionId == null &&
                    //                    a.FlagActivo == true && a.FlagEliminado == false &&
                    //                    c.FlagActivo == true && c.FlagEliminado == false
                    //              orderby c.HemocomponenteId ascending
                    //              select new
                    //              {
                    //                  a.EvaluacionId,
                    //                  b.BSAnalisisId,
                    //                  AlmacenRegistroId = q0 == null ? 0 : q0.AlmacenRegistroId,
                    //                  c.BSFraccionamientoId,
                    //                  c.HemocomponenteId,
                    //                  d.Nombre,
                    //                  SiglaHemocomponente = d.Abreviatura,
                    //                  d.Vigencia,
                    //                  b.FechaExtraccion,
                    //                  c.FechaVencimiento,
                    //                  c.Valor,
                    //                  Stock = q0 == null ? 0 : q0.Stock,
                    //                  a.FechaCreacion,
                    //                  a.FlagActivo,
                    //                  a.FlagEliminado,
                    //                  b.NroBolsa,
                    //                  a.NumeroLoteDonante,
                    //                  SelloCalidad = q0 == null ? "" : q0.SelloCalidad
                    //              });

                    //nroTotalRegistros = lista1.Count();
                    //lista1 = lista1.Skip((page - 1) * rows).Take(rows);

                    //var listaFinal = (from a in lista1.ToList()
                    //                  select new BSFraccionamiento()
                    //                  {
                    //                      EvaluacionId = a.EvaluacionId,
                    //                      BSAnalisisId = a.BSAnalisisId,
                    //                      AlmacenRegistroId = a.AlmacenRegistroId,
                    //                      BSFraccionamientoId = a.BSFraccionamientoId,
                    //                      HemocomponenteId = a.HemocomponenteId,
                    //                      NombreHemocomponente = a.Nombre,
                    //                      SiglaHemocomponente = a.SiglaHemocomponente,
                    //                      FechaExtraccion = a.FechaExtraccion,
                    //                      FechaVencimiento = a.FechaExtraccion == null ? DateTime.Now.AddDays(Convert.ToDouble(a.Vigencia)) : a.FechaExtraccion.Value.AddDays(Convert.ToDouble(a.Vigencia)),                                          
                    //                      Valor = a.Valor,
                    //                      Stock = a.Stock,                                          
                    //                      FechaCreacion = a.FechaCreacion,
                    //                      FlagActivo = a.FlagActivo,
                    //                      FlagEliminado = a.FlagEliminado,
                    //                      NroBolsa = a.NroBolsa,
                    //                      NroLote = a.NumeroLoteDonante,
                    //                      SelloCalidad = a.SelloCalidad
                    //                  }).ToList();

                    //return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarHemoAlmacenar."
                          , new object[] { null });
                }
            }
        }
        public override BSFraccionamiento ObtenerHemoFraccionamiento(int idEval, int idBS, int idBSFracc)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamient = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmacenReg = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<ExamenComplementario> repExaC = new EfRepositorio<ExamenComplementario>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamient.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmacenReg.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p0
                                  from q0 in p0.DefaultIfEmpty()
                                  join f in repPostulante.Table on a.PostulanteId equals f.PostulanteId
                                  join g in repGrupo.Table on f.GrupoId equals g.GrupoId into p1
                                  from q1 in p1.DefaultIfEmpty()
                                  join h in repFactor.Table on f.FactorId equals h.FactorId into p2
                                  from q2 in p2.DefaultIfEmpty()
                                  join i in repExaC.Table on a.ExamenComplementarioId equals i.ExamenComplementarioId into p3
                                  from q3 in p3.DefaultIfEmpty()
                                  where a.EvaluacionId == idEval &&
                                        b.BSAnalisisId == idBS &&
                                        c.BSFraccionamientoId == idBSFracc &&
                                        c.Valor > 0
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      AlmacenRegistroId = q0 == null ? 0 : q0.AlmacenRegistroId,
                                      SelloCalidad = q0 == null ? "" : q0.SelloCalidad,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      Nombre = d.Nombre,
                                      SiglaHemocomponente = d.Abreviatura,
                                      GrupoSanguineo = q1 == null ? "" : q1.Nombre,
                                      Factor = q2 == null ? "" : q2.Nombre,
                                      b.TamizajeApto,
                                      NombrePost = f.Nombres,
                                      ApePatPost = f.ApellidoPaterno,
                                      ApeMatPost = f.ApellidoMaterno,
                                      b.FechaExtraccion,
                                      FechaVencimiento = c.FechaVencimiento,
                                      Valor = c.Valor,
                                      a.NumeroLoteDonante,
                                      //a.NumeroLoteTemporal,
                                      FechaCreacion = a.FechaCreacion,
                                      FlagActivo = a.FlagActivo,
                                      FlagEliminado = a.FlagEliminado,
                                      b.NroBolsa,
                                      VDRLRPR = q3 == null ? "" : q3.VDRLRPR.ToUpper(),
                                      HBsAg = q3 == null ? "" : q3.HBsAg.ToUpper(),
                                      AntiChagas = q3 == null ? "" : q3.AntiChagas.ToUpper(),
                                      AntiCoreVHB = q3 == null ? "" : q3.AntiCoreVHB.ToUpper(),
                                      AntiVIH = q3 == null ? "" : q3.AntiVIH.ToUpper(),
                                      AntiVHC = q3 == null ? "" : q3.AntiVHC.ToUpper(),
                                      AntiHTLV = q3 == null ? "" : q3.AntiHTLV.ToUpper(),
                                      FenotipoRH = q3 == null ? "" : q3.FenotipoRh,
                                      b.RAIId
                                  });

                    var listaFinal = (from a in lista1.ToList()
                                      select new BSFraccionamiento()
                                      {
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          SiglaHemocomponente = a.SiglaHemocomponente,
                                          GrupoSanguineo = a.GrupoSanguineo,
                                          Factor = a.Factor == null ? "" : a.Factor,
                                          TamizajeApto = a.TamizajeApto,
                                          NombreAbreviadoPost = string.Concat(a.NombrePost.ToUpper().Substring(0, 1), string.IsNullOrEmpty(a.ApePatPost) ? "" : a.ApePatPost.ToUpper().Substring(0, 1), string.IsNullOrEmpty(a.ApeMatPost) == null ? "" : a.ApeMatPost.ToUpper().Substring(0, 1)),
                                          FechaExtraccion = a.FechaExtraccion,
                                          FechaVencimiento = a.FechaVencimiento,
                                          Valor = a.Valor,
                                          NroLote = a.NumeroLoteDonante, // == null ? a.NumeroLoteTemporal : a.NumeroLoteDonante,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          NroBolsa = a.NroBolsa,
                                          VDRLRPR = a.VDRLRPR,
                                          AntiChagas = a.AntiChagas,
                                          AntiCoreVHB = a.AntiCoreVHB,
                                          AntiVIH = a.AntiVIH,
                                          AntiVHC = a.AntiVHC,
                                          AntiHTLV = a.AntiHTLV,
                                          HBsAg = a.HBsAg,
                                          FenotipoRH = a.FenotipoRH,
                                          SelloCalidad = string.IsNullOrEmpty(a.SelloCalidad) ? "" : a.SelloCalidad,
                                          RAIId = a.RAIId
                                      }).ToList();

                    return listaFinal.FirstOrDefault();

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerHemoFraccionamiento."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarUsuarioFracciona(BSAnalisis bsAnalisis)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSAnalisis> rep = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> rep1 = new EfRepositorio<Evaluacion>(ctx);


                    var bsAnalisis2 = rep.GetById(bsAnalisis.BSAnalisisId);
                    bsAnalisis2.FechaFracciona = bsAnalisis.FechaFracciona;
                    bsAnalisis2.UsuarioFraccionaId = bsAnalisis.UsuarioFraccionaId;
                    rep.Update(bsAnalisis2);


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarAnalisisTamizaje."
                          , new object[] { null });
                }
            }
        }
        public override List<BSFraccionamiento> ListarHemoAdmAlmacenar(int idEval, int idBS, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmacenReg = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista1 = (from a in repHemocomponente.Table
                                  where a.FlagActivo == true &&
                                        a.FlagEliminado == false
                                  orderby a.HemocomponenteId ascending
                                  select new
                                  {
                                      a.HemocomponenteId,
                                      a.Nombre,
                                      a.Valor,
                                      a.Abreviatura,
                                      DiasVigencia = (a.Vigencia == null) ? 0 : a.Vigencia,
                                      a.FechaCreacion,
                                      a.FlagActivo,
                                      a.FlagEliminado
                                  });

                    var lista2 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  //join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  //join e in repAlmacenReg.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p0
                                  join e in repAlmacenReg.Table on new { dat1 = c.BSFraccionamientoId, dat2 = a.EvaluacionId, dat3 = b.BSAnalisisId, dat4 = true } equals
                                                                    new { dat1 = e.BSFraccionamientoId, dat2 = (int)e.EvaluacionId, dat3 = (int)e.BSAnalisisId, dat4 = e.FlagActivo } into p0
                                  from q0 in p0.DefaultIfEmpty()
                                  where a.EvaluacionId == idEval &&
                                        b.BSAnalisisId == idBS &&
                                        c.Valor > 0 &&
                                        a.InstitucionId == null && c.FlagActivo == true && c.FlagEliminado == false
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      a.EvaluacionId,
                                      b.BSAnalisisId,
                                      AlmacenRegistroId = q0 == null ? 0 : q0.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      b.FechaExtraccion,
                                      FechaVencimiento = c.FechaVencimiento,
                                      Valor = c.Valor,
                                      Stock = q0 == null ? 0 : q0.Stock,
                                      FechaCreacion = a.FechaCreacion,
                                      FlagActivo = a.FlagActivo,
                                      FlagEliminado = a.FlagEliminado,
                                      b.NroBolsa
                                  });

                    nroTotalRegistros = lista1.Count();
                    lista1 = lista1.Skip((page - 1) * rows).Take(rows);

                    var fechaExtracion = default(DateTime?);
                    try
                    {
                        fechaExtracion = lista2.FirstOrDefault().FechaExtraccion;
                    }
                    catch
                    {
                    }

                    var listaFinal = (from a in lista1.ToList()
                                      join b in lista2.ToList() on a.HemocomponenteId equals b.HemocomponenteId into p1
                                      from q1 in p1.DefaultIfEmpty()
                                      select new BSFraccionamiento()
                                      {
                                          EvaluacionId = q1 == null ? 0 : q1.EvaluacionId,
                                          BSAnalisisId = q1 == null ? 0 : q1.BSAnalisisId,
                                          AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                                          BSFraccionamientoId = q1 == null ? 0 : q1.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          SiglaHemocomponente = a.Abreviatura,
                                          FechaExtraccion = fechaExtracion,
                                          ValorHemocomponente = a.Valor,
                                          FechaVencimiento = fechaExtracion == null ? DateTime.Now.AddDays(Convert.ToDouble(a.DiasVigencia)) : fechaExtracion.Value.AddDays(Convert.ToDouble(a.DiasVigencia)),
                                          Valor = q1 == null ? 0 : q1.Valor,
                                          Stock = q1 == null ? 0 : q1.Stock,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          NroBolsa = q1 == null ? "" : q1.NroBolsa
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarHemoAdmAlmacenar."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarFenotipoRH(int BSid, string FenotipoRH)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { BSid, FenotipoRH };

                    ctx.Database.ExecuteSqlCommand("[sp_ActualizaFenotipoRH] {0}, {1}", parameters);


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ActualizarFenotipoRH."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarFenotipoRHSelloCalidad(int BSid, string FenotipoRH, string SelloCalidad)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { BSid, FenotipoRH, SelloCalidad };

                    ctx.Database.ExecuteSqlCommand("[sp_ActualizaFenotipoRHSelloCalidad] {0}, {1}, {2}", parameters);


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ActualizarFenotipoRHSelloCalidad."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarFenotipoRHSelloCalidadRAI(int BSid, string FenotipoRH, string SelloCalidad, int? raiId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { BSid, FenotipoRH, SelloCalidad, raiId };

                    ctx.Database.ExecuteSqlCommand("[sp_ActualizaFenotipoRHSelloCalidadRAI] {0}, {1}, {2}, {3}", parameters);


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ActualizarFenotipoRHSelloCalidad."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarFenotipoRHRAI(int BSid, string FenotipoRH, int? raiId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { BSid, FenotipoRH, raiId };

                    ctx.Database.ExecuteSqlCommand("[sp_ActualizaFenotipoRHRAI] {0}, {1}, {2}", parameters);


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ActualizarFenotipoRHRAI."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarFenotipoRHSelloCalidadALM(int BSid, string FenotipoRH, string SelloCalidad)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { BSid, FenotipoRH, SelloCalidad };

                    ctx.Database.ExecuteSqlCommand("[sp_ActualizaFenotipoRHSelloCalidadALM] {0}, {1}, {2}", parameters);


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ActualizarFenotipoRHSelloCalidadALM."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarFenotipoRHSelloCalidadRAIALM(int BSid, string FenotipoRH, string SelloCalidad, int? raiId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    object[] parameters = { BSid, FenotipoRH, SelloCalidad, raiId };

                    ctx.Database.ExecuteSqlCommand("[sp_ActualizaFenotipoRHSelloCalidadRAIALM] {0}, {1}, {2}, {3}", parameters);


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ActualizarFenotipoRHSelloCalidadALM."
                          , new object[] { null });
                }
            }
        }
        public override string ObtenerSelloCalidadAlmacenamiento(int BSid)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<AlmacenRegistro> repAlmacenRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);

                    var selloDetalle = repAlmacenRegistro.Table
                        .Where(x => x.BSAnalisisId == BSid)
                        .OrderByDescending(x => x.FechaModificacion ?? x.FechaCreacion)
                        .Select(x => x.SelloCalidad)
                        .ToList()
                        .FirstOrDefault(x => !String.IsNullOrWhiteSpace(x));

                    if (!String.IsNullOrWhiteSpace(selloDetalle))
                    {
                        return selloDetalle.Trim();
                    }

                    var selloCabecera = repAnalisis.Table
                        .Where(x => x.BSAnalisisId == BSid)
                        .Select(x => x.SelloCalidad)
                        .FirstOrDefault();

                    return String.IsNullOrWhiteSpace(selloCabecera) ? String.Empty : selloCabecera.Trim();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerSelloCalidadAlmacenamiento."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarSelloCalidadAlmacenamiento(int BSid, string SelloCalidad, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var sello = (SelloCalidad ?? String.Empty).Trim();
                    // Un campo vacío no significa retirar el sello: se preserva el
                    // valor existente en todos los detalles de almacenamiento.
                    if (String.IsNullOrWhiteSpace(sello))
                    {
                        return;
                    }

                    if (sello.Length > 50)
                    {
                        sello = sello.Substring(0, 50);
                    }

                    IRepositorio<AlmacenRegistro> repAlmacenRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    var registros = repAlmacenRegistro.Table
                        .Where(x => x.BSAnalisisId == BSid)
                        .ToList();

                    foreach (var registro in registros)
                    {
                        registro.SelloCalidad = sello;
                        registro.ModificadoPor = usuario;
                        registro.FechaModificacion = DateTime.Now;
                        repAlmacenRegistro.Update(registro);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ActualizarSelloCalidadAlmacenamiento."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarFraccionamientoHemoNew(List<AlmacenRegistro> almacenRegistro, int usuarioId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    foreach (var item in almacenRegistro)
                    {
                        object[] parameters = { item.EvaluacionId, item.BSAnalisisId, item.BSFraccionamientoId, item.HemocomponenteId, item.AlmacenRegistroId, item.ValorMovimiento,
                                                item.NroBolsaHemo, item.FechaVencimiento, item.TipoEliminacionHId, item.MotivoEliminacion, usuarioId };

                        ctx.Database.ExecuteSqlCommand("[sp_FraccionamientoHemoEliminar] {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}", parameters);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:EliminarFraccionamientoHemoNew."
                          , new object[] { null });
                }
            }
        }
        #endregion

        #region Almacen Hemocomponente
        public override List<Evaluacion> ListarHemoAlmacenadoAdm(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            busquedaGeneral = string.IsNullOrWhiteSpace(busquedaGeneral) ? null : busquedaGeneral.Trim();
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<PruebaPostulante> repPruebaPostulante = new EfRepositorio<PruebaPostulante>(ctx);


                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                 //join d in repAlmRegistro.Table on b.EvaluacionId equals d.EvaluacionId into p2
                                 join d in repAlmRegistro.Table on new { dat1 = b.EvaluacionId, dat2 = c.BSAnalisisId, dat3 = true } equals
                                                                   new { dat1 = (int)d.EvaluacionId, dat2 = (int)d.BSAnalisisId, dat3 = d.FlagActivo } into p2
                                 where a.FlagActivo == true &&
                                         a.FlagEliminado == false &&
                                         (anio == null || b.FechaCreacion.Year == anio) &&
                                       (string.IsNullOrEmpty(busquedaGeneral) ||
                                        a.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                        a.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                        a.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                        a.NumeroDocumento.Contains(busquedaGeneral) ||
                                        a.CodigoPostulante.Contains(busquedaGeneral.ToUpper()) ||
                                        c.NroBolsa.Contains(busquedaGeneral.ToUpper()) ||
                                        c.CodigoFabBolsa.Contains(busquedaGeneral.ToUpper()) ||
                                        b.NroLoteBolsa.Contains(busquedaGeneral) ||
                                        b.NumeroLoteCandidato == busquedaGeneral ||
                                        b.NumeroLoteDonante == busquedaGeneral) &&
                                        (string.IsNullOrEmpty(nombre) || a.Nombres.Contains(nombre.ToUpper()) ||
                                        a.ApellidoPaterno.Contains(nombre.ToUpper()) ||
                                        a.ApellidoMaterno.Contains(nombre.ToUpper())) &&
                                       (string.IsNullOrEmpty(nroBolsa) || c.NroBolsa.Contains(nroBolsa.ToUpper())) &&
                                       b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                       b.MostrarExtraccion == true &&
                                       ((b.NumeroLoteCandidato == nroLote || nroLote == null) ||
                                       (b.NumeroLoteDonante == nroLote || nroLote == null)) &&
                                       c.UsuarioFraccionaId != null && c.Almacenado == true &&
                                       b.InstitucionId == null  //&&
                                                                //c.TamizajeApto == true
                                 orderby b.FechaCreacion descending, (a.Nombres + a.ApellidoMaterno + a.ApellidoMaterno) ascending
                                 select new
                                 {
                                     a.PostulanteId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     b.FechaCreacion,
                                     EvaluacionId = b.EvaluacionId,
                                     EstadoEvaluacionId = b.EstadoEvaluacionId,
                                     CodigoEvaluacion = b.CodigoEvaluacion,
                                     BSAnalisisId = c.BSAnalisisId,
                                     NroBolsa = c.NroBolsa,
                                     CodigoFabBolsa = c.CodigoFabBolsa,
                                     //NroLote = q1 == null ? "" : q1.NroLote,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     c.TipoEliminacionEId,
                                     b.TipoDonanteId,
                                     TamizajeApto = c.TamizajeApto,
                                     // Una unidad puede tener varios hemocomponentes almacenados.
                                     // Any se traduce a EXISTS y evita que cada uno consuma una fila
                                     // de la página solicitada.
                                     AlmacenRegistroId = p2.Any() ? b.EvaluacionId : 0,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     FlagPruebas = (from a in repPruebaPostulante.Table
                                                    where a.EvaluacionId == b.EvaluacionId &&
                                                    a.FlagEliminado == false
                                                    select a).Count() > 0
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Evaluacion()
                                      {
                                          PostulanteId = a.PostulanteId,
                                          CodigoPostulante = a.CodigoPostulante,
                                          NombreCompleto = a.ApellidoPaterno.ToUpper() + " " + a.ApellidoMaterno.ToUpper() + " " + a.Nombres.ToUpper(),
                                          FechaCreacion = a.FechaCreacion,
                                          EvaluacionId = a.EvaluacionId,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisisId = a.BSAnalisisId,
                                          NroBolsa = a.NroBolsa,
                                          CodigoFabBolsa = a.CodigoFabBolsa,
                                          //NroLote = a.NroLote,
                                          NumeroLoteCandidato = a.NumeroLoteCandidato,
                                          NumeroLoteDonante = a.NumeroLoteDonante,
                                          TipoEliminacionEId = a.TipoEliminacionEId == null ? 0 : a.TipoEliminacionEId.Value,
                                          TipoDonanteId = a.TipoDonanteId,
                                          TamizajeApto = a.TamizajeApto,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          FlagPruebas = a.FlagPruebas
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarHemoAlmacenadoAdm."
                          , new object[] { null });
                }
            }
        }
        public override List<AlmacenRegistro> ListarHemoAlmacenado(int? anio, string nroBolsa, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmRegistro.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p1
                                  from q1 in p1.DefaultIfEmpty()
                                  where (b.NroBolsa == nroBolsa || a.NumeroLoteDonante == nroBolsa || c.NroBolsaHemo == nroBolsa) && 
                                        d.Valor > 0 && // (q1 != null || q1.Stock > 0) &&
                                        (anio == null || a.FechaCreacion.Year == anio) &&
                                        a.FlagEliminado == false && b.FlagEliminado == false &&
                                        c.FlagActivo == true && c.FlagEliminado == false
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      //a.NumeroLoteTemporal,
                                      NumeroLoteCandidato = a.NumeroLoteCandidato,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      Nombre = d.Nombre,
                                      d.SalidaCompleta,
                                      Valor = q1 == null ? c.Valor : q1.Stock,
                                      FechaCreacion = q1 == null ? c.FechaCreacion : q1.FechaCreacion,
                                      FlagActivo = q1 == null ? c.FlagActivo : q1.FlagActivo,
                                      FlagEliminado = q1 == null ? c.FlagEliminado : q1.FlagEliminado
                                  });

                    nroTotalRegistros = lista1.Count();
                    lista1 = lista1.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante, // == null ? a.NumeroLoteTemporal : a.NumeroLoteDonante,
                                          EvaluacionId = a.EvaluacionId,
                                          BSAnalisisId = a.BSAnalisisId,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          FechaVencimiento = a.FechaVencimiento,
                                          ValorAlmacen = a.Valor,
                                          ValorMovimiento = a.SalidaCompleta == true ? a.Valor : 0,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarHemoAlmacenado."
                          , new object[] { null });
                }
            }
        }
        public override AlmacenRegistro ObtenerHemoElimina(int? anio, string nroBolsa)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmacenRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmacenRegistro.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p1
                                  from q1 in p1.DefaultIfEmpty()
                                  where (c.NroBolsaHemo == nroBolsa) &&// || a.NumeroLoteDonante == nroBolsa || a.NroLoteBolsa == nroBolsa) &&
                                        (anio == null || a.FechaCreacion.Year == anio) &&
                                        //d.Valor > 0 && // (q1 != null || q1.Stock > 0) &&
                                        a.FlagEliminado == false && b.FlagEliminado == false &&
                                        c.FlagActivo == true && c.FlagEliminado == false //&& (q1.FlagActivo == false && q1.FlagEliminado == true)
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      c.NroBolsaHemo,
                                      Nombre = d.Nombre,
                                      Valor = q1 == null ? c.Valor : q1.Stock,
                                      d.SalidaCompleta,
                                      FechaCreacion = a.FechaCreacion,
                                      FlagActivo = a.FlagActivo,
                                      FlagEliminado = a.FlagEliminado
                                  });

                    var hemoSalida = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante,
                                          EvaluacionId = a.EvaluacionId,
                                          BSAnalisisId = a.BSAnalisisId,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          FechaVencimiento = a.FechaVencimiento,
                                          NroBolsaHemo = a.NroBolsaHemo,
                                          ValorAlmacen = a.Valor,
                                          ValorMovimiento = a.SalidaCompleta == true ? a.Valor : 0,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).FirstOrDefault();

                    return hemoSalida;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerHemoElimina."
                          , new object[] { null });
                }
            }
        }
        public override AlmacenRegistro ObtenerHemoSalida(int? anio, string nroBolsa)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmacenRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmacenRegistro.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p1
                                  from q1 in p1.DefaultIfEmpty()
                                  where (c.NroBolsaHemo == nroBolsa) &&// || a.NumeroLoteDonante == nroBolsa || a.NroLoteBolsa == nroBolsa) &&
                                        (anio == null || a.FechaCreacion.Year == anio) &&
                                        d.Valor > 0 && // (q1 != null || q1.Stock > 0) &&
                                        a.FlagEliminado == false && b.FlagEliminado == false &&
                                        c.FlagActivo == true && c.FlagEliminado == false //&& (q1.FlagActivo == false && q1.FlagEliminado == true)
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      c.NroBolsaHemo,
                                      Nombre = d.Nombre,
                                      Valor = q1 == null ? c.Valor : q1.Stock,
                                      d.SalidaCompleta,
                                      FechaCreacion = a.FechaCreacion,
                                      FlagActivo = a.FlagActivo,
                                      FlagEliminado = a.FlagEliminado
                                  });

                    var hemoSalida = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante,
                                          EvaluacionId = a.EvaluacionId,
                                          BSAnalisisId = a.BSAnalisisId,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          FechaVencimiento = a.FechaVencimiento,
                                          NroBolsaHemo = a.NroBolsaHemo,
                                          ValorAlmacen = a.Valor,
                                          ValorMovimiento = a.SalidaCompleta == true ? a.Valor : 0,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).FirstOrDefault();

                    return hemoSalida;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerHemoSalida."
                          , new object[] { null });
                }
            }
        }
        public override List<AlmacenRegistro> ObtenerHemoSalidaLista(int? anio, string nroBolsa)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmacenRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmacenRegistro.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p1
                                  from q1 in p1.DefaultIfEmpty()
                                  where (c.NroBolsaHemo == nroBolsa || a.NumeroLoteDonante == nroBolsa || a.NroLoteBolsa == nroBolsa) &&
                                        (anio == null || a.FechaCreacion.Year == anio) &&
                                        d.Valor > 0 && // (q1 != null || q1.Stock > 0) &&
                                        a.FlagEliminado == false && b.FlagEliminado == false &&
                                        c.FlagActivo == true && c.FlagEliminado == false //&& (q1.FlagActivo == false && q1.FlagEliminado == true)
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      c.NroBolsaHemo,
                                      Nombre = d.Nombre,
                                      Valor = q1 == null ? c.Valor : q1.Stock,
                                      d.SalidaCompleta,
                                      FechaCreacion = a.FechaCreacion,
                                      FlagActivo = a.FlagActivo,
                                      FlagEliminado = a.FlagEliminado
                                  });

                    var hemoSalida = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante,
                                          EvaluacionId = a.EvaluacionId,
                                          BSAnalisisId = a.BSAnalisisId,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          FechaVencimiento = a.FechaVencimiento,
                                          NroBolsaHemo = a.NroBolsaHemo,
                                          ValorAlmacen = a.Valor,
                                          ValorMovimiento = a.SalidaCompleta == true ? a.Valor : 0,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).ToList();

                    return hemoSalida;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerHemoSalida."
                          , new object[] { null });
                }
            }
        }
        public override List<AlmacenRegistro> ObtenerHemoAlmacenados(int? anio, string nroBolsa)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmacenRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmacenRegistro.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId
                                  where (b.NroBolsa == nroBolsa || a.NumeroLoteDonante == nroBolsa || c.NroBolsaHemo == nroBolsa) && e.Stock > 0 && e.FlagActivo == true &&
                                        (anio == null || a.FechaCreacion.Year == anio)
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = e.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      Nombre = d.Nombre,
                                      Valor = e.Stock,
                                      FechaCreacion = a.FechaCreacion,
                                      FlagActivo = a.FlagActivo,
                                      FlagEliminado = a.FlagEliminado
                                  });

                    var listaFinal = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante,
                                          EvaluacionId = a.EvaluacionId,
                                          BSAnalisisId = a.BSAnalisisId,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          FechaVencimiento = a.FechaVencimiento,
                                          ValorAlmacen = a.Valor,
                                          ValorMovimiento = 0,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerHemoAlmacenados."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarAnalisisAlmacenado(BSAnalisis bsAnalisis)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSAnalisis> rep = new EfRepositorio<BSAnalisis>(ctx);

                    var bsAnalisis2 = rep.GetById(bsAnalisis.BSAnalisisId);
                    bsAnalisis2.Almacenado = bsAnalisis.Almacenado;
                    bsAnalisis2.FechaAlmacenado = bsAnalisis.FechaAlmacenado;
                    bsAnalisis2.UsuarioAlmacenaId = bsAnalisis.UsuarioAlmacenaId;
                    rep.Update(bsAnalisis2);

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarAnalisisAlmacenado."
                          , new object[] { null });
                }
            }
        }
        public override AlmacenRegistro ObtenerHemoSalidaReceptor(int evalId, int bsAnalisisId, int bsFraccId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    IRepositorio<AlmacenMovimiento> repAlmMov = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<ReceptorMovimiento> repRecMov = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<Receptor> repRec = new EfRepositorio<Receptor>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmRegistro.Table on new { dat1 = (int?)b.BSAnalisisId, dat2 = c.BSFraccionamientoId, dat3 = (int?)a.EvaluacionId, dat4 = true } equals new { dat1 = e.BSAnalisisId, dat2 = e.BSFraccionamientoId, dat3 = e.EvaluacionId, dat4 = e.FlagActivo }
                                  join f in repAlmMov.Table on e.AlmacenRegistroId equals f.AlmacenRegistroId
                                  join g in repRecMov.Table on f.AlmacenMovimientoId equals g.AlmacenMovimientoId
                                  join h in repRec.Table on g.ReceptorId equals h.ReceptorId
                                  where a.EvaluacionId == evalId && b.BSAnalisisId == bsAnalisisId && c.BSFraccionamientoId == bsFraccId &&
                                        f.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida && 
                                        e.FlagEliminado == false && c.FlagEliminado == false && g.FlagEliminado == false &&
                                        (g.Devuelto == null || g.Devuelto == false)
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      NumeroLoteCandidato = a.NumeroLoteCandidato,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = e.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      Nombre = d.Nombre,
                                      Valor = e.Stock,
                                      FechaCreacion = e.FechaCreacion,
                                      FlagActivo = e.FlagActivo,
                                      FlagEliminado = e.FlagEliminado,
                                      h.Nombres,
                                      h.CodigoInterno,
                                      h.ApellidoMaterno,
                                      h.ApellidoPaterno
                                  });
                    

                    var listaFinal = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante,
                                          EvaluacionId = a.EvaluacionId,
                                          BSAnalisisId = a.BSAnalisisId,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          FechaVencimiento = a.FechaVencimiento,
                                          ValorAlmacen = a.Valor,
                                          ValorMovimiento = 0,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          Receptor = new Receptor { Nombres = a.Nombres, ApellidoPaterno = a.ApellidoPaterno, ApellidoMaterno = a.ApellidoMaterno, CodigoInterno = a.CodigoInterno}                                          
                                      }).ToList().FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerHemoSalidaReceptor."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarEliminaFraccHemo(BSFraccionamiento bsFracc)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<BSFraccionamiento> rep = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<AlmacenMovimiento> rep1 = new EfRepositorio<AlmacenMovimiento>(ctx);

                    var fraccRegistro2 = rep.GetById(bsFracc.BSFraccionamientoId);                   

                    fraccRegistro2.FechaModificacion = bsFracc.FechaModificacion;
                    fraccRegistro2.ModificadoPor = bsFracc.ModificadoPor;                   

                    fraccRegistro2.TipoEliminacionHId = bsFracc.TipoEliminacionHId;
                    fraccRegistro2.UsuarioEliminaconId = bsFracc.UsuarioEliminaconId;
                    fraccRegistro2.FechaEliminacion = bsFracc.FechaEliminacion;
                    fraccRegistro2.MotivoEliminacion = bsFracc.MotivoEliminacion;

                    fraccRegistro2.FlagActivo = bsFracc.FlagActivo;
                    fraccRegistro2.FlagEliminado = bsFracc.FlagEliminado;

                    rep.Update(fraccRegistro2);                    


                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorAlmacenHemo
                          , "Error en el metodo:RegistrarEliminaFraccHemo."
                          , new object[] { null });
                }
            }
        }
        public override void ActualizarLoteDonanteAlmacenado(string usuario, int? evaluacionId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    //IRepositorio<BSAnalisis> rep = new EfRepositorio<BSAnalisis>(ctx);
                    //IRepositorio<Evaluacion> rep1 = new EfRepositorio<Evaluacion>(ctx);
                    //IRepositorio<CorrelativoLoteTemporal> rep2 = new EfRepositorio<CorrelativoLoteTemporal>(ctx);

                    //var evaluacion = rep1.GetById(evaluacionId);

                    //var correlativo = ServiceManager<CorrelativoLoteSvc>.Provider.ObtenerCorrelativoLoteDonante(usuario);
                    
                    //evaluacion.NumeroLoteDonante = correlativo.Valor.ToString();
                    //rep1.Update(evaluacion);
                    

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ActualizarLoteDonanteAlmacenado."
                          , new object[] { null });
                }
            }
        }
        public override AlmacenRegistro ObtenerHemoEliminado(int evalId, int bsAnalisisId, int bsFraccId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    IRepositorio<AlmacenMovimiento> repAlmMov = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<ReceptorMovimiento> repRecMov = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<Receptor> repRec = new EfRepositorio<Receptor>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join e in repAlmRegistro.Table on new { dat1 = (int?)b.BSAnalisisId, dat2 = c.BSFraccionamientoId, dat3 = (int?)a.EvaluacionId} equals new { dat1 = e.BSAnalisisId, dat2 = e.BSFraccionamientoId, dat3 = e.EvaluacionId }
                                  join f in repAlmMov.Table on e.AlmacenRegistroId equals f.AlmacenRegistroId
                                  where a.EvaluacionId == evalId && b.BSAnalisisId == bsAnalisisId && c.BSFraccionamientoId == bsFraccId &&
                                        f.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Elmininado &&
                                        e.FlagEliminado == true && c.FlagEliminado == false
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      NumeroLoteCandidato = a.NumeroLoteCandidato,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = e.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      Valor = e.Stock,
                                      FechaCreacion = e.FechaCreacion,
                                      FlagActivo = e.FlagActivo,
                                      FlagEliminado = e.FlagEliminado
                                  });


                    var listaFinal = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante,
                                          EvaluacionId = a.EvaluacionId,
                                          BSAnalisisId = a.BSAnalisisId,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          FechaVencimiento = a.FechaVencimiento,
                                          ValorAlmacen = a.Valor,
                                          ValorMovimiento = 0,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).ToList().FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ObtenerHemoEliminado."
                          , new object[] { null });
                }
            }
        }

        public override void AlmacenarFraccionamiento(List<BSFraccionamiento> bsFraccionamiento, int usuarioId, int tipoAlmcenMovId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    foreach (var item in bsFraccionamiento)
                    {
                        var sello = string.IsNullOrEmpty(item.SelloGeneral) ? item.SelloCalidad : item.SelloGeneral;

                        object[] parameters = { item.EvaluacionId, item.BSAnalisisId, item.BSFraccionamientoId, item.HemocomponenteId, item.AlmacenRegistroId, sello, usuarioId, tipoAlmcenMovId };

                        ctx.Database.ExecuteSqlCommand("[sp_AlmacenarFraccionamiento] {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}", parameters);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:AlmacenarFraccionamiento."
                          , new object[] { null });
                }
            }
        }

        public override void RegistrarEliminarHemoNew(List<AlmacenRegistro> almacenRegistro, int usuarioId, int tipoAlmcenMovId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    foreach (var item in almacenRegistro)
                    {
                        object[] parameters = { item.ReceptorId, item.EvaluacionId, item.BSAnalisisId, item.BSFraccionamientoId, item.AlmacenRegistroId, item.ValorMovimiento,
                                                item.TipoEliminacionHId, item.MotivoEliminacion, usuarioId, tipoAlmcenMovId };

                        ctx.Database.ExecuteSqlCommand("[sp_HemocomponenteEliminar] {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}", parameters);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:RegistrarEliminarHemoNew."
                          , new object[] { null });
                }
            }
        }

        public override void RegistrarSalidaHemoNew(List<AlmacenRegistro> almacenRegistro, int usuarioId, int tipoAlmcenMovId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var salidas = (almacenRegistro ?? new List<AlmacenRegistro>())
                        .Where(x => x != null && x.ValorMovimiento.HasValue && x.ValorMovimiento.Value > 0)
                        .ToList();

                    if (!salidas.Any())
                    {
                        return;
                    }

                    using (var transaction = ctx.Database.BeginTransaction())
                    {
                        var salidaPrincipal = salidas.First();
                        var nombreUsuario = ctx.Set<Usuario>()
                            .Where(x => x.UsuarioId == usuarioId)
                            .Select(x => x.Username)
                            .FirstOrDefault() ?? String.Empty;

                        var profesional = RegistrarProfesionalRecepcionHemo(ctx, salidaPrincipal, nombreUsuario);
                        var diagnostico = RegistrarDiagnosticoSalidaHemo(ctx, salidaPrincipal, nombreUsuario);

                        ctx.SaveChanges();

                        foreach (var item in salidas)
                        {
                            object[] parameters = { item.ReceptorId, item.EvaluacionId, item.BSAnalisisId, item.BSFraccionamientoId, item.AlmacenRegistroId, item.ValorMovimiento,
                                                    item.TipoEntregaId, item.ConsultorioId, item.MotivoSalida, item.MedicoId, item.Colegiatura, item.Nombres, item.ApellidoPaterno,
                                                    item.ApellidoMaterno, item.Edad, usuarioId, tipoAlmcenMovId,
                                                    diagnostico == null ? (int?)null : diagnostico.DXSAlidaHemoId,
                                                    item.Hemoglobina, item.Hematocrito, item.RecuentoPlaquetas, item.TP, item.TPT, item.INR,
                                                    profesional == null ? (int?)null : profesional.ProfesionalRecepcionHemoId };

                            ctx.Database.ExecuteSqlCommand("[sp_HemocomponenteSalida] {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, {23}, {24}", parameters);
                        }

                        transaction.Commit();
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:RegistrarEliminarHemoNew."
                          , new object[] { null });
                }
            }
        }

        public override List<DXSAlidaHemo> ListarDiagnosticosSalida(string query)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var termino = (query ?? String.Empty).Trim();
                    if (termino.Length < 3)
                    {
                        return new List<DXSAlidaHemo>();
                    }

                    var diagnosticos = ctx.Set<DXSAlidaHemo>()
                        .Where(x => x.FlagActivo && !x.FlagEliminado && x.Descripcion != null);

                    diagnosticos = diagnosticos.Where(x => x.Descripcion.Contains(termino));

                    return diagnosticos
                        .OrderBy(x => !String.IsNullOrEmpty(termino) && x.Descripcion.StartsWith(termino) ? 0 : 1)
                        .ThenBy(x => x.Descripcion)
                        .Take(20)
                        .ToList();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarDiagnosticosSalida."
                          , new object[] { null });
                }
            }
        }

        #endregion

        #region CripPrecipitado
        public override List<AlmacenRegistro> ListarHemoPlasmaAlmacenado(int? anio, string nroBolsa, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmRegistro.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p1
                                  from q1 in p1.DefaultIfEmpty()
                                  join f in repPostulante.Table on a.PostulanteId equals f.PostulanteId
                                  where (b.NroBolsa == nroBolsa || a.NumeroLoteDonante == nroBolsa) &&
                                        a.FlagEliminado == false && b.FlagEliminado == false && d.Plasma == true &&
                                        (anio == null || c.FechaCreacion.Year == anio)
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      NumeroLoteCandidato = a.NumeroLoteCandidato,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      Nombre = d.Nombre,
                                      Valor = q1 == null ? 0 : q1.Stock,
                                      FechaCreacion = q1 == null ? c.FechaCreacion : q1.FechaCreacion,
                                      FlagActivo = q1 == null ? c.FlagActivo : q1.FlagActivo,
                                      FlagEliminado = q1 == null ? c.FlagEliminado : q1.FlagEliminado,
                                      f.Nombres,
                                      f.ApellidoPaterno,
                                      f.ApellidoMaterno
                                  });

                    nroTotalRegistros = lista1.Count();
                    lista1 = lista1.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante,
                                          EvaluacionId = a.EvaluacionId,
                                          BSAnalisisId = a.BSAnalisisId,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          FechaVencimiento = a.FechaVencimiento,
                                          ValorAlmacen = a.Valor,
                                          ValorMovimiento = 0,
                                          FechaCreacion = a.FechaCreacion,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          Postulante = new Postulante { Nombres = a.Nombres, ApellidoPaterno = a.ApellidoPaterno, ApellidoMaterno = a.ApellidoMaterno }
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarHemoPlasmaAlmacenado."
                          , new object[] { null });
                }
            }
        }
        public override List<AlmacenRegistro> ListarHemoCrioAlmacenar(int? anio, string nroBolsa, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);                    

                    var lista1 = (from a in repHemocomponente.Table
                                  where a.FlagActivo == true &&
                                        a.FlagEliminado == false &&
                                        a.Crioprecipitado == true
                                  orderby a.HemocomponenteId ascending
                                  select new
                                  {
                                      a.HemocomponenteId,
                                      a.Nombre,
                                      a.Valor,
                                      DiasVigencia = (a.Vigencia == null) ? 0 : a.Vigencia,
                                      a.FechaCreacion,
                                      a.FlagActivo,
                                      a.FlagEliminado
                                  });                   

                    var lista2 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmRegistro.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p1
                                  from q1 in p1.DefaultIfEmpty()
                                  where (b.NroBolsa == nroBolsa || a.NumeroLoteDonante == nroBolsa) &&
                                        a.FlagEliminado == false && b.FlagEliminado == false && d.Crioprecipitado == true &&
                                        (anio == null || c.FechaCreacion.Year == anio)
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      b.FechaExtraccion,
                                      NumeroLoteCandidato = a.NumeroLoteCandidato,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      Nombre = d.Nombre,
                                      Valor = q1 == null ? c.Valor : q1.Stock,
                                      FechaCreacion = q1 == null ? c.FechaCreacion : q1.FechaCreacion,
                                      FlagActivo = q1 == null ? c.FlagActivo : q1.FlagActivo,
                                      FlagEliminado = q1 == null ? c.FlagEliminado : q1.FlagEliminado
                                  });

                    nroTotalRegistros = lista1.Count();
                    lista1 = lista1.Skip((page - 1) * rows).Take(rows);

                    var lista3 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  where (b.NroBolsa == nroBolsa || a.NumeroLoteDonante == nroBolsa) &&
                                        a.FlagEliminado == false && b.FlagEliminado == false &&
                                        (anio == null || a.FechaCreacion.Year == anio)
                                  select new
                                  {
                                      b.FechaExtraccion
                                  });

                    var fechaExtracion = default(DateTime?);
                    try
                    {
                        if (lista3.FirstOrDefault() != null)
                            fechaExtracion = lista3.FirstOrDefault().FechaExtraccion;
                    }
                    catch
                    {
                    }
                    if (fechaExtracion != null)
                    {
                        var listaFinal = (from a in lista1.ToList()
                                          join b in lista2.ToList() on a.HemocomponenteId equals b.HemocomponenteId into p1
                                          from q1 in p1.DefaultIfEmpty()
                                          select new AlmacenRegistro()
                                          {
                                              NroBolsa = q1 == null ? "" : q1.NroBolsa,
                                              NroLote = q1 == null ? "" : q1.NumeroLoteDonante,
                                              EvaluacionId = q1 == null ? 0 : q1.EvaluacionId,
                                              BSAnalisisId = q1 == null ? 0 : q1.BSAnalisisId,
                                              AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                                              BSFraccionamientoId = q1 == null ? 0 : q1.BSFraccionamientoId,
                                              HemocomponenteId = a.HemocomponenteId,
                                              NombreHemocomponente = a.Nombre,
                                              FechaVencimiento = fechaExtracion.Value.AddDays(Convert.ToDouble(a.DiasVigencia)),
                                              ValorAlmacen = q1 == null ? 0 : q1.Valor,
                                              ValorMovimiento = 0,
                                              FechaCreacion = a.FechaCreacion,
                                              FlagActivo = a.FlagActivo,
                                              FlagEliminado = a.FlagEliminado
                                          }).ToList();
                        return listaFinal;
                    }
                    else
                    {
                        return new List<AlmacenRegistro>();
                    }
                    

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarHemoCrioAlmacenar."
                          , new object[] { null });
                }
            }
        }
        public override AlmacenRegistro ValidarPlasmaAlmacenado(int? anio, string nroBolsa)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmRegistro.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId into p1
                                  from q1 in p1.DefaultIfEmpty()
                                  where (b.NroBolsa == nroBolsa || a.NumeroLoteDonante == nroBolsa) &&
                                        a.FlagEliminado == false && b.FlagEliminado == false && d.Plasma == true &&
                                        (anio == null || c.FechaCreacion.Year == anio)
                                  orderby c.HemocomponenteId ascending
                                  select new
                                  {
                                      b.NroBolsa,
                                      a.NumeroLoteDonante,
                                      NumeroLoteCandidato = a.NumeroLoteCandidato,
                                      EvaluacionId = a.EvaluacionId,
                                      BSAnalisisId = b.BSAnalisisId,
                                      AlmacenRegistroId = q1 == null ? 0 : q1.AlmacenRegistroId,
                                      BSFraccionamientoId = c.BSFraccionamientoId,
                                      HemocomponenteId = c.HemocomponenteId,
                                      FechaVencimiento = c.FechaVencimiento,
                                      Nombre = d.Nombre,
                                      Valor = q1 == null ? 0 : q1.Stock
                                  });
                 

                    var listaFinal = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          NroBolsa = a.NroBolsa,
                                          NroLote = a.NumeroLoteDonante,
                                          EvaluacionId = a.EvaluacionId,
                                          BSAnalisisId = a.BSAnalisisId,
                                          AlmacenRegistroId = a.AlmacenRegistroId,
                                          BSFraccionamientoId = a.BSFraccionamientoId,
                                          HemocomponenteId = a.HemocomponenteId,
                                          NombreHemocomponente = a.Nombre,
                                          FechaVencimiento = a.FechaVencimiento,
                                          ValorAlmacen = a.Valor
                                      }).ToList().FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ValidarPlasmaAlmacenado."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarCrioAlmacen(List<AlmacenRegistro> almacenRegistro)
        {
            using (var ctx = new ModelBD())
            {
                //using (var transaction = ctx.Database.BeginTransaction())
                //{
                try
                {
                    IRepositorio<BSFraccionamiento> repBSFracc = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);

                    foreach (var item in almacenRegistro)
                    {
                        //INGRESO CRIO
                        if (item.BSFraccionamientoId == 0)
                        {
                            var bsFraccionamiento = new BSFraccionamiento()
                            {
                                BSAnalisisId = (int)item.BSAnalisisId,
                                HemocomponenteId = item.HemocomponenteId,
                                Valor = item.ValorMovimiento,
                                FlagActivo = true,
                                FlagEliminado = false,
                                CreadoPor = item.CreadoPor,
                                FechaCreacion = DateTime.Now,
                                FechaVencimiento = item.FechaVencimiento,
                                RegCrioPrec = true,
                                NroBolsaHemo = item.NroBolsaHemo
                            };

                            repBSFracc.Insert(bsFraccionamiento);

                            item.BSFraccionamientoId = bsFraccionamiento.BSFraccionamientoId;
                        }
                        else
                        {
                            var bsfracc = repBSFracc.GetById(item.BSFraccionamientoId);
                            if (bsfracc != null)
                            {
                                bsfracc.Valor += item.ValorMovimiento;
                                bsfracc.RegCrioPrec = true;
                                bsfracc.ModificadoPor = item.ModificadoPor;
                                bsfracc.FechaModificacion = DateTime.Now;

                                repBSFracc.Update(bsfracc);
                            }
                        }

                        var newAlmacenRegistro = new AlmacenRegistro()
                        {
                            EvaluacionId = item.EvaluacionId,
                            BSAnalisisId = item.BSAnalisisId,
                            AlmacenRegistroId = item.AlmacenRegistroId,
                            AlmacenId = (int)Almacen.Principal,
                            BSFraccionamientoId = item.BSFraccionamientoId,
                            FechaIngreso = DateTime.Now,
                            ValorMovimiento = item.ValorMovimiento,
                            CreadoPor = item.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false,
                            MotivoReingreso = Util.Get<string>("Motivo.Ingreso.CrioPrecipitado"),
                            AlmacenMovimiento = new AlmacenMovimiento()
                            {
                                AlmacenRegistroId = item.AlmacenRegistroId,
                                TipoAlmacenMovimientoId = (int)TipoAlmacenMovimiento.Entrada,
                                Cantidad = item.ValorMovimiento,
                                FechaMovimiento = DateTime.Now,
                                CreadoPor = item.CreadoPor,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = item.CreadoPor,
                                FechaModificacion = DateTime.Now,
                                FlagActivo = true,
                                FlagEliminado = false
                            }
                        };

                        ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacen(newAlmacenRegistro);

                        //ELIMINAR PLASMA
                        var almRegEli = new AlmacenRegistro();

                        almRegEli.EvaluacionId = item.EvaluacionId;
                        almRegEli.BSAnalisisId = item.BSAnalisisId;
                        almRegEli.BSFraccionamientoId = item.BSFraccPlasmaId;
                        almRegEli.AlmacenRegistroId = item.AlmRegPlasmaId;
                        almRegEli.ValorMovimiento = item.Stock;
                        almRegEli.ModificadoPor = item.CreadoPor;
                        almRegEli.FechaModificacion = DateTime.Now;
                        almRegEli.ReceptorId = Util.Get<int>("Codigo.Receptor.Hosp");
                        almRegEli.TipoEliminacionHId = Util.Get<int>("Codigo.TipoEliminacion.Otros");
                        almRegEli.UsuarioEliminaconId = item.UsuarioEliminaconId;
                        almRegEli.FechaEliminacion = DateTime.Now;
                        almRegEli.MotivoEliminacion = Util.Get<string>("Motivo.Eliminacion.Plasma");
                        almRegEli.FlagEliminado = true;

                        almRegEli.AlmacenMovimiento = new AlmacenMovimiento()
                        {
                            AlmacenRegistroId = item.AlmRegPlasmaId,
                            TipoAlmacenMovimientoId = (int)TipoAlmacenMovimiento.Elmininado,
                            Cantidad = item.Stock,
                            FechaMovimiento = DateTime.Now,
                            CreadoPor = item.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false
                        };

                        ServiceManager<AlmacenHemocomponenteSvc>.Provider.RegistrarHemoMovAlmacen(almRegEli);

                        var bsfraccPlasa = repBSFracc.GetById(item.BSFraccPlasmaId);
                        bsfraccPlasa.RegCrioPrec = true;
                        repBSFracc.Update(bsfraccPlasa);

                        var receptorMovimiento = new ReceptorMovimiento()
                        {
                            ReceptorId = almRegEli.ReceptorId,
                            AlmacenMovimientoId = almRegEli.AlmacenMovimiento.AlmacenMovimientoId,
                            CreadoPor = item.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            FlagActivo = true,
                            FlagEliminado = false,
                        };

                        ServiceManager<ReceptorSvc>.Provider.RegistrarReceptorMovimiento(receptorMovimiento);

                    }

                    //transaction.Commit();
                }
                catch (Exception ex)
                {
                    //transaction.Rollback();
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:RegistrarCrioAlmacen."
                          , new object[] { null });
                }
                //}
            }
        }        

        #endregion

        #region Reporte
        public override List<BSAnalisis> ListarTrazabilidadTamizaje(int? anio, int? mes, string nroLote, int? grupoId, int? HemocomponenteId, int? receptorId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);

                    IRepositorio<ReceptorMovimiento> repRecepMovimiento = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<AlmacenMovimiento> repAlmMovimiento = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);

                    var lista = (from a in repRecepMovimiento.Table
                                 join b in repAlmMovimiento.Table on a.AlmacenMovimientoId equals b.AlmacenMovimientoId
                                 join c in repAlmRegistro.Table on b.AlmacenRegistroId equals c.AlmacenRegistroId
                                 join d in repFraccionamiento.Table on c.BSFraccionamientoId equals d.BSFraccionamientoId
                                 join e in repEvaluacion.Table on c.EvaluacionId equals e.EvaluacionId
                                 join f in repAnalisis.Table on c.BSAnalisisId equals f.BSAnalisisId
                                 join g in repPostulante.Table on e.PostulanteId equals g.PostulanteId
                                 join h in repReceptor.Table on a.ReceptorId equals h.ReceptorId
                                 join i in repUsuario.Table on f.UsuarioTamizajeId equals i.UsuarioId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join j in repHemocomponente.Table on d.HemocomponenteId equals j.HemocomponenteId
                                 where a.FlagActivo == true &&
                                 a.FlagEliminado == false && c.FlagActivo == true &&
                                 d.BSAnalisisId == c.BSAnalisisId &&
                                 e.BSAnalisisId == c.BSAnalisisId &&
                                 b.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida &&
                                 (grupoId == null || g.GrupoId == grupoId) &&
                                 //(nroLote == null || a.NumeroLoteCandidato == nroLote) &&
                                 (nroLote == null || e.NumeroLoteDonante == nroLote) &&
                                 (anio == null || f.FechaCreacion.Year == anio) &&
                                 (mes == null || f.FechaCreacion.Month == mes) &&
                                 (HemocomponenteId == null || j.HemocomponenteId == HemocomponenteId) &&
                                 (receptorId == null || a.ReceptorId == receptorId) &&
                                 (string.IsNullOrEmpty(busquedaGeneral) ||
                                  g.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                  g.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  g.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  g.NumeroDocumento.Contains(busquedaGeneral) ||
                                  h.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                  h.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  h.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  h.CodigoReceptor.Contains(busquedaGeneral.ToUpper()) ||
                                  h.CodigoInterno.Contains(busquedaGeneral.ToUpper()) ||
                                  h.NroHistoriaClinica.Contains(busquedaGeneral.ToUpper()) ||
                                  e.NumeroLoteDonante.Contains(busquedaGeneral) ||
                                  e.NumeroLoteCandidato.Contains(busquedaGeneral) ||
                                  f.NroBolsa.Contains(busquedaGeneral) ||
                                  j.Abreviatura.Contains(busquedaGeneral.ToUpper()))
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     BSAnalisisId = c.BSAnalisisId,
                                     a.FechaCreacion,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion,
                                     FechaExtraccion = f.FechaExtraccion,
                                     f.UsuarioTamizajeId,
                                     NombreTam = q1 == null ? "" : q1.Nombres,
                                     ApePatTam = q1 == null ? "" : q1.ApellidoPaterno,
                                     ApeMatTam = q1 == null ? "" : q1.ApellidoMaterno,
                                     NombrePost = g.Nombres,
                                     ApePatPost = g.ApellidoPaterno,
                                     ApeMatPost = g.ApellidoMaterno,
                                     f.FechaTamizaje,
                                     f.TamizajeApto,
                                     //b.NroLote,
                                     e.NumeroLoteDonante,
                                     e.NumeroLoteCandidato,
                                     f.NroBolsa,
                                     NombreRecep = h.Nombres,
                                     ApePatRecep = h.ApellidoPaterno,
                                     ApeMatRecep = h.ApellidoMaterno,
                                     j.Abreviatura,

                                 });

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);


                    var listaFinal = lista.ToList().Select(a => new BSAnalisis()
                    {
                        BSAnalisisId = (int)a.BSAnalisisId,
                        FechaCreacion = a.FechaCreacion,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        CreadoPor = a.CreadoPor,
                        FechaTamizaje = a.FechaTamizaje,
                        FechaExtraccion = a.FechaExtraccion,
                        ModificadoPor = a.ModificadoPor,
                        FechaModificacion = a.FechaModificacion,
                        NroBolsa = a.NroBolsa,
                        NroLote = a.NumeroLoteDonante,
                        TamizajeApto = a.TamizajeApto,
                        NombrePostulante = string.Format("{0} {1} {2}", a.ApePatPost, a.ApeMatPost, a.NombrePost),
                        NombreReceptor = string.Format("{0} {1} {2}", a.ApePatRecep, a.ApeMatRecep, a.NombreRecep),
                        UsuarioTamizaje = new Usuario()
                        {
                            UsuarioId = a.UsuarioTamizajeId == null ? 0 : (int)a.UsuarioTamizajeId,
                            Nombres = a.NombreTam,
                            ApellidoPaterno = a.ApePatTam == null ? "" : a.ApePatTam,
                            ApellidoMaterno = a.ApeMatTam == null ? "" : a.ApeMatTam
                        },
                        AbreviaturaHemo = a.Abreviatura
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarTrazabilidadTamizaje."
                          , new object[] { null });
                }
            }
        }

        public override List<BSAnalisis> ListarHemocomponentesTransfundidos(int? anio, int? mes, string nroLote, int? grupoId, int? HemocomponenteId, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);
					IRepositorio<Consultorio> repConsultorio = new EfRepositorio<Consultorio>(ctx);

                    IRepositorio<ReceptorMovimiento> repRecepMovimiento = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<AlmacenMovimiento> repAlmMovimiento = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);

                    var lista = (from a in repRecepMovimiento.Table
                                 join b in repAlmMovimiento.Table on a.AlmacenMovimientoId equals b.AlmacenMovimientoId
                                 join c in repAlmRegistro.Table on b.AlmacenRegistroId equals c.AlmacenRegistroId
                                 join d in repFraccionamiento.Table on c.BSFraccionamientoId equals d.BSFraccionamientoId
                                 join e in repEvaluacion.Table on c.EvaluacionId equals e.EvaluacionId
                                 join f in repAnalisis.Table on c.BSAnalisisId equals f.BSAnalisisId
                                 join g in repPostulante.Table on e.PostulanteId equals g.PostulanteId
                                 join h in repReceptor.Table on a.ReceptorId equals h.ReceptorId
                                 join i in repUsuario.Table on f.UsuarioTamizajeId equals i.UsuarioId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join j in repHemocomponente.Table on d.HemocomponenteId equals j.HemocomponenteId
								 join k in repConsultorio.Table on b.ConsultorioId equals k.ConsultorioId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                 a.FlagEliminado == false &&
                                 d.BSAnalisisId == c.BSAnalisisId && c.FlagActivo == true &&
                                 e.BSAnalisisId == c.BSAnalisisId &&
                                 b.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida &&
                                 (grupoId == null || g.GrupoId == grupoId) &&
                                 //(nroLote == null || a.NumeroLoteCandidato == nroLote) &&
                                 (nroLote == null || e.NumeroLoteDonante == nroLote) &&
                                 (anio == null || a.FechaCreacion.Year == anio) &&
                                 (mes == null || a.FechaCreacion.Month == mes) &&
                                 (HemocomponenteId == null || j.HemocomponenteId == HemocomponenteId) &&
                                 (a.Devuelto == null || a.Devuelto == false)
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     BSAnalisisId = c.BSAnalisisId,
                                     a.FechaCreacion,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion,
                                     FechaExtraccion = f.FechaExtraccion,
                                     f.UsuarioTamizajeId,
                                     NombreTam = q1 == null ? "" : q1.Nombres,
                                     ApePatTam = q1 == null ? "" : q1.ApellidoPaterno,
                                     ApeMatTam = q1 == null ? "" : q1.ApellidoMaterno,
                                     NombrePost = g.Nombres,
                                     ApePatPost = g.ApellidoPaterno,
                                     ApeMatPost = g.ApellidoMaterno,
                                     f.FechaTamizaje,
                                     f.TamizajeApto,
                                     //b.NroLote,
                                     e.NumeroLoteDonante,
                                     e.NumeroLoteCandidato,
                                     f.NroBolsa,
                                     NombreRecep = h.Nombres,
                                     ApePatRecep = h.ApellidoPaterno,
                                     ApeMatRecep = h.ApellidoMaterno,
                                     j.Abreviatura,

                                     ConsultorioId = q2 == null ? 0 : q2.ConsultorioId,
                                     NombreConsultorio = q2 == null ? "" : q2.Nombre
                                 });

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);
                    
                    var listaFinal = lista.ToList().Select(a => new BSAnalisis()
                    {
                        BSAnalisisId = (int)a.BSAnalisisId,
                        FechaCreacion = a.FechaCreacion,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        CreadoPor = a.CreadoPor,
                        FechaTamizaje = a.FechaTamizaje,
                        FechaExtraccion = a.FechaExtraccion,
                        ModificadoPor = a.ModificadoPor,
                        FechaModificacion = a.FechaModificacion,
                        NroBolsa = a.NroBolsa,
                        NroLote = a.NumeroLoteDonante,
                        TamizajeApto = a.TamizajeApto,
                        NombrePostulante = string.Format("{0} {1} {2}", a.ApePatPost, a.ApeMatPost, a.NombrePost),
                        NombreReceptor = string.Format("{0} {1} {2}", a.ApePatRecep, a.ApeMatRecep, a.NombreRecep),
                        UsuarioTamizaje = new Usuario()
                        {
                            UsuarioId = a.UsuarioTamizajeId == null ? 0 : (int)a.UsuarioTamizajeId,
                            Nombres = a.NombreTam,
                            ApellidoPaterno = a.ApePatTam == null ? "" : a.ApePatTam,
                            ApellidoMaterno = a.ApeMatTam == null ? "" : a.ApeMatTam
                        },
                        AbreviaturaHemo = a.Abreviatura,
                        Consultorio = new Consultorio() { ConsultorioId = a.ConsultorioId, Nombre = a.NombreConsultorio }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarHemocomponentesTransfundidos."
                          , new object[] { null });
                }
            }
        }

        /// <summary>
        /// Recupera el recorrido completo de una donación desde la evaluación y el
        /// fraccionamiento. A diferencia de la trazabilidad de receptor, no inicia en
        /// ReceptorMovimiento: así también incluye componentes aún almacenados o sin
        /// un receptor asignado.
        /// </summary>
        public override List<BSAnalisis> ListarTrazabilidadDonante(string numeroDocumento, string nroLote, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            numeroDocumento = string.IsNullOrWhiteSpace(numeroDocumento) ? null : numeroDocumento.Trim();
            nroLote = string.IsNullOrWhiteSpace(nroLote) ? null : nroLote.Trim();

            using (var ctx = new ModelBD())
            {
                try
                {
                    const string consulta = @"
;WITH Salidas AS (
    SELECT am.AlmacenRegistroId, am.AlmacenMovimientoId, am.FechaMovimiento, am.FechaCreacion, am.CreadoPor,
           ROW_NUMBER() OVER (PARTITION BY am.AlmacenRegistroId ORDER BY ISNULL(am.FechaMovimiento, am.FechaCreacion) DESC, am.AlmacenMovimientoId DESC) AS Orden
    FROM dbo.AlmacenMovimiento am
    WHERE am.FlagActivo = 1 AND am.FlagEliminado = 0 AND am.TipoAlmacenMovimientoId = 2
), ReceptorDeSalida AS (
    SELECT rm.AlmacenMovimientoId, rm.ReceptorId,
           ROW_NUMBER() OVER (PARTITION BY rm.AlmacenMovimientoId ORDER BY rm.ReceptorMovimientoId DESC) AS Orden
    FROM dbo.ReceptorMovimiento rm
    WHERE rm.FlagActivo = 1 AND rm.FlagEliminado = 0
), Compatibilidades AS (
    SELECT pc.BSAnalisisId, pc.HemocomponenteId, pc.ResposableId, pc.FechaCreacion,
           ROW_NUMBER() OVER (PARTITION BY pc.BSAnalisisId, pc.HemocomponenteId ORDER BY pc.FechaCreacion DESC, pc.PruebaCompatibilidadId DESC) AS Orden
    FROM dbo.PruebaCompatibilidad pc
    WHERE pc.FlagActivo = 1 AND pc.FlagEliminado = 0
)
SELECT
    p.PostulanteId, e.EvaluacionId, e.ReceptorId, b.BSAnalisisId,
    p.Nombres AS NombrePostulante, p.ApellidoPaterno AS ApellidoPaternoPostulante, p.ApellidoMaterno AS ApellidoMaternoPostulante,
    e.NumeroLoteDonante, e.NumeroLoteCandidato, e.EstadoEvaluacionId, e.TipoDonacionId, e.TipoDonanteId, e.TipoParentescoId, e.AceptaDonar, e.CodigoEvaluacion,
    b.NroBolsa, b.FechaExtraccion, b.UsuarioExtraccionId, b.FechaTamizaje, b.UsuarioTamizajeId, b.TamizajeApto,
    b.FechaFracciona, b.UsuarioFraccionaId, b.FechaAlmacenado, b.UsuarioAlmacenaId,
    ec.FenotipoRh AS FenotipoRH,
    h.Abreviatura AS AbreviaturaHemo, h.Nombre AS NombreHemocomponente, f.FechaVencimiento,
    ar.Stock AS ValorAlmacen, ar.SelloCalidad AS SelloCalidadAlmacen,
    r.Nombres AS NombreReceptor, r.ApellidoPaterno AS ApellidoPaternoReceptor, r.ApellidoMaterno AS ApellidoMaternoReceptor,
    ISNULL(s.FechaMovimiento, s.FechaCreacion) AS FechaSalida,
    us.Nombres AS NombreSalida, us.ApellidoPaterno AS ApellidoPaternoSalida, us.ApellidoMaterno AS ApellidoMaternoSalida,
    pc.ResposableId AS UsuarioPruebaCompatibilidadId, pc.FechaCreacion AS FechaPruebaCompatibilidad
FROM dbo.Evaluacion e
INNER JOIN dbo.Postulante p ON p.PostulanteId = e.PostulanteId
LEFT JOIN dbo.BSAnalisis b ON b.BSAnalisisId = e.BSAnalisisId AND b.FlagActivo = 1 AND b.FlagEliminado = 0
LEFT JOIN dbo.ExamenComplementario ec ON ec.ExamenComplementarioId = e.ExamenComplementarioId
LEFT JOIN dbo.BSFraccionamiento f ON f.BSAnalisisId = b.BSAnalisisId AND f.FlagActivo = 1 AND f.FlagEliminado = 0 AND f.Valor > 0
LEFT JOIN dbo.Hemocomponente h ON h.HemocomponenteId = f.HemocomponenteId
LEFT JOIN dbo.AlmacenRegistro ar ON ar.BSFraccionamientoId = f.BSFraccionamientoId AND ar.FlagActivo = 1 AND ar.FlagEliminado = 0
LEFT JOIN Salidas s ON s.AlmacenRegistroId = ar.AlmacenRegistroId AND s.Orden = 1
LEFT JOIN ReceptorDeSalida rm ON rm.AlmacenMovimientoId = s.AlmacenMovimientoId AND rm.Orden = 1
LEFT JOIN dbo.Receptor r ON r.ReceptorId = rm.ReceptorId
LEFT JOIN Compatibilidades pc ON pc.BSAnalisisId = b.BSAnalisisId AND pc.HemocomponenteId = f.HemocomponenteId AND pc.Orden = 1
LEFT JOIN dbo.Usuario us ON us.Username = s.CreadoPor
WHERE p.FlagActivo = 1 AND p.FlagEliminado = 0 AND e.FlagActivo = 1 AND e.FlagEliminado = 0
  AND ({0} IS NULL OR p.NumeroDocumento = {0})
  AND ({1} IS NULL OR e.NumeroLoteDonante = {1} OR e.NumeroLoteCandidato = {1})
ORDER BY e.FechaCreacion DESC, f.HemocomponenteId ASC";

                    var filas = ctx.Database.SqlQuery<TrazabilidadDonanteFila>(consulta, numeroDocumento, nroLote).ToList();
                    nroTotalRegistros = filas.Count;

                    var pagina = Math.Max(page, 1);
                    var tamanoPagina = Math.Max(rows, 1);
                    var datosPagina = filas.Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina).ToList();
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);
                    Func<int?, Usuario> obtenerUsuario = id => id.HasValue ? repUsuario.GetById(id.Value) : new Usuario();

                    return datosPagina.Select(a => new BSAnalisis
                    {
                        BSAnalisisId = a.BSAnalisisId ?? 0,
                        EvaluacionId = a.EvaluacionId,
                        PostulanteId = a.PostulanteId,
                        NombrePostulante = string.Format("{0} {1} {2}", a.ApellidoPaternoPostulante, a.ApellidoMaternoPostulante, a.NombrePostulante).Trim(),
                        NroBolsa = a.NroBolsa,
                        FenotipoRH = a.FenotipoRH,
                        AbreviaturaHemo = a.AbreviaturaHemo,
                        NombreHemocomponente = a.NombreHemocomponente,
                        FechaVencimiento = a.FechaVencimiento,
                        ValorAlmacen = a.ValorAlmacen,
                        SelloCalidadAlmacen = a.SelloCalidadAlmacen,
                        UsuarioExtraccion = obtenerUsuario(a.UsuarioExtraccionId),
                        FechaExtraccion = a.FechaExtraccion,
                        UsuarioTamizaje = obtenerUsuario(a.UsuarioTamizajeId),
                        FechaTamizaje = a.FechaTamizaje,
                        TamizajeApto = a.TamizajeApto,
                        UsuarioFracciona = obtenerUsuario(a.UsuarioFraccionaId),
                        FechaFracciona = a.FechaFracciona,
                        UsuarioAlmacena = obtenerUsuario(a.UsuarioAlmacenaId),
                        FechaAlmacenado = a.FechaAlmacenado,
                        NombreReceptor = string.Format("{0} {1} {2}", a.ApellidoPaternoReceptor, a.ApellidoMaternoReceptor, a.NombreReceptor).Trim(),
                        NombreUserSalida = string.Format("{0} {1} {2}", a.ApellidoPaternoSalida, a.ApellidoMaternoSalida, a.NombreSalida).Trim(),
                        FechaHemoSalida = a.FechaSalida,
                        UsuarioPruebaComp = obtenerUsuario(a.UsuarioPruebaCompatibilidadId),
                        FechaPruebaCom = a.FechaPruebaCompatibilidad,
                        Evaluacion = new Evaluacion
                        {
                            EvaluacionId = a.EvaluacionId,
                            PostulanteId = a.PostulanteId,
                            ReceptorId = a.ReceptorId,
                            BSAnalisisId = a.BSAnalisisId,
                            NumeroLoteDonante = a.NumeroLoteDonante,
                            NumeroLoteCandidato = a.NumeroLoteCandidato,
                            EstadoEvaluacionId = a.EstadoEvaluacionId,
                            TipoDonacionId = a.TipoDonacionId,
                            TipoDonanteId = a.TipoDonanteId,
                            TipoParentescoId = a.TipoParentescoId,
                            AceptaDonar = a.AceptaDonar,
                            CodigoEvaluacion = a.CodigoEvaluacion
                        }
                    }).ToList();

#if false
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmacenRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<AlmacenMovimiento> repAlmacenMovimiento = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<ReceptorMovimiento> repReceptorMovimiento = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<PruebaCompatibilidad> repPruebaCompatibilidad = new EfRepositorio<PruebaCompatibilidad>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);

                    var salidas = repAlmacenMovimiento.Table.Where(x =>
                        x.FlagActivo && !x.FlagEliminado &&
                        x.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida);

                    var lista = from evaluacion in repEvaluacion.Table
                                join postulante in repPostulante.Table on evaluacion.PostulanteId equals postulante.PostulanteId
                                join analisis in repAnalisis.Table.Where(x => x.FlagActivo && !x.FlagEliminado)
                                    on evaluacion.BSAnalisisId equals analisis.BSAnalisisId into analisisJoin
                                from analisis in analisisJoin.DefaultIfEmpty()
                                join fraccionamiento in repFraccionamiento.Table.Where(x => x.FlagActivo && !x.FlagEliminado && x.Valor > 0)
                                    on analisis.BSAnalisisId equals fraccionamiento.BSAnalisisId into fraccionamientoJoin
                                from fraccionamiento in fraccionamientoJoin.DefaultIfEmpty()
                                join hemocomponente in repHemocomponente.Table
                                    on fraccionamiento.HemocomponenteId equals hemocomponente.HemocomponenteId into hemocomponenteJoin
                                from hemocomponente in hemocomponenteJoin.DefaultIfEmpty()
                                join almacen in repAlmacenRegistro.Table.Where(x => x.FlagActivo && !x.FlagEliminado)
                                    on fraccionamiento.BSFraccionamientoId equals almacen.BSFraccionamientoId into almacenJoin
                                from almacen in almacenJoin.DefaultIfEmpty()
                                join salida in salidas on almacen.AlmacenRegistroId equals salida.AlmacenRegistroId into salidaJoin
                                from salida in salidaJoin.DefaultIfEmpty()
                                join receptorMovimiento in repReceptorMovimiento.Table.Where(x => x.FlagActivo && !x.FlagEliminado)
                                    on salida.AlmacenMovimientoId equals receptorMovimiento.AlmacenMovimientoId into receptorMovimientoJoin
                                from receptorMovimiento in receptorMovimientoJoin.DefaultIfEmpty()
                                join receptor in repReceptor.Table
                                    on receptorMovimiento.ReceptorId equals receptor.ReceptorId into receptorJoin
                                from receptor in receptorJoin.DefaultIfEmpty()
                                join pruebaCompatibilidad in repPruebaCompatibilidad.Table.Where(x => x.FlagActivo && !x.FlagEliminado)
                                    on new { BSAnalisisId = (int?)analisis.BSAnalisisId, HemocomponenteId = (int?)fraccionamiento.HemocomponenteId }
                                    equals new { pruebaCompatibilidad.BSAnalisisId, pruebaCompatibilidad.HemocomponenteId } into pruebaCompatibilidadJoin
                                from pruebaCompatibilidad in pruebaCompatibilidadJoin.DefaultIfEmpty()
                                join usuarioSalida in repUsuario.Table
                                    on salida.CreadoPor equals usuarioSalida.Username into usuarioSalidaJoin
                                from usuarioSalida in usuarioSalidaJoin.DefaultIfEmpty()
                                where postulante.FlagActivo && !postulante.FlagEliminado &&
                                      evaluacion.FlagActivo && !evaluacion.FlagEliminado &&
                                      (numeroDocumento == null || postulante.NumeroDocumento == numeroDocumento) &&
                                      (nroLote == null || evaluacion.NumeroLoteDonante == nroLote || evaluacion.NumeroLoteCandidato == nroLote)
                                orderby evaluacion.FechaCreacion descending, fraccionamiento.HemocomponenteId ascending
                                select new
                                {
                                    PostulanteId = postulante.PostulanteId,
                                    EvaluacionId = evaluacion.EvaluacionId,
                                    BSAnalisisId = analisis == null ? (int?)null : analisis.BSAnalisisId,
                                    BSFraccionamientoId = fraccionamiento == null ? (int?)null : fraccionamiento.BSFraccionamientoId,
                                    NombrePostulante = postulante.Nombres,
                                    ApellidoPaternoPostulante = postulante.ApellidoPaterno,
                                    ApellidoMaternoPostulante = postulante.ApellidoMaterno,
                                    NumeroLoteDonante = evaluacion.NumeroLoteDonante,
                                    NumeroLoteCandidato = evaluacion.NumeroLoteCandidato,
                                    EstadoEvaluacionId = evaluacion.EstadoEvaluacionId,
                                    TipoDonacionId = evaluacion.TipoDonacionId,
                                    TipoDonanteId = evaluacion.TipoDonanteId,
                                    TipoParentescoId = evaluacion.TipoParentescoId,
                                    AceptaDonar = evaluacion.AceptaDonar,
                                    NroBolsa = analisis == null ? "" : analisis.NroBolsa,
                                    FechaExtraccion = analisis == null ? (DateTime?)null : analisis.FechaExtraccion,
                                    UsuarioExtraccionId = analisis == null ? (int?)null : analisis.UsuarioExtraccionId,
                                    FechaTamizaje = analisis == null ? (DateTime?)null : analisis.FechaTamizaje,
                                    UsuarioTamizajeId = analisis == null ? (int?)null : analisis.UsuarioTamizajeId,
                                    TamizajeApto = analisis == null ? (bool?)null : analisis.TamizajeApto,
                                    FechaFracciona = analisis == null ? (DateTime?)null : analisis.FechaFracciona,
                                    UsuarioFraccionaId = analisis == null ? (int?)null : analisis.UsuarioFraccionaId,
                                    FechaAlmacenado = analisis == null ? (DateTime?)null : analisis.FechaAlmacenado,
                                    UsuarioAlmacenaId = analisis == null ? (int?)null : analisis.UsuarioAlmacenaId,
                                    AbreviaturaHemo = hemocomponente == null ? "" : hemocomponente.Abreviatura,
                                    NombreHemocomponente = hemocomponente == null ? "" : hemocomponente.Nombre,
                                    FechaVencimiento = fraccionamiento == null ? (DateTime?)null : fraccionamiento.FechaVencimiento,
                                    ValorAlmacen = almacen == null ? (decimal?)null : almacen.Stock,
                                    SelloCalidadAlmacen = almacen == null ? "" : almacen.SelloCalidad,
                                    NombreReceptor = receptor == null ? "" : receptor.Nombres,
                                    ApellidoPaternoReceptor = receptor == null ? "" : receptor.ApellidoPaterno,
                                    ApellidoMaternoReceptor = receptor == null ? "" : receptor.ApellidoMaterno,
                                    FechaSalida = salida == null ? (DateTime?)null : (salida.FechaMovimiento ?? salida.FechaCreacion),
                                    NombreSalida = usuarioSalida == null ? "" : usuarioSalida.Nombres,
                                    ApellidoPaternoSalida = usuarioSalida == null ? "" : usuarioSalida.ApellidoPaterno,
                                    ApellidoMaternoSalida = usuarioSalida == null ? "" : usuarioSalida.ApellidoMaterno,
                                    UsuarioPruebaCompatibilidadId = pruebaCompatibilidad == null ? (int?)null : pruebaCompatibilidad.ResposableId,
                                    FechaPruebaCompatibilidad = pruebaCompatibilidad == null ? (DateTime?)null : pruebaCompatibilidad.FechaCreacion
                                };

                    nroTotalRegistros = lista.Count();
                    var pagina = Math.Max(page, 1);
                    var tamanoPagina = Math.Max(rows, 1);
                    var datosPagina = lista.Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina).ToList();

                    Func<int?, Usuario> obtenerUsuario = id => id.HasValue ? repUsuario.GetById(id.Value) : new Usuario();

                    return datosPagina.Select(a => new BSAnalisis
                    {
                        BSAnalisisId = a.BSAnalisisId ?? 0,
                        EvaluacionId = a.EvaluacionId,
                        PostulanteId = a.PostulanteId,
                        NombrePostulante = string.Format("{0} {1} {2}", a.ApellidoPaternoPostulante, a.ApellidoMaternoPostulante, a.NombrePostulante).Trim(),
                        NroBolsa = a.NroBolsa,
                        AbreviaturaHemo = a.AbreviaturaHemo,
                        NombreHemocomponente = a.NombreHemocomponente,
                        FechaVencimiento = a.FechaVencimiento,
                        ValorAlmacen = a.ValorAlmacen,
                        SelloCalidadAlmacen = a.SelloCalidadAlmacen,
                        UsuarioExtraccion = obtenerUsuario(a.UsuarioExtraccionId),
                        FechaExtraccion = a.FechaExtraccion,
                        UsuarioTamizaje = obtenerUsuario(a.UsuarioTamizajeId),
                        FechaTamizaje = a.FechaTamizaje,
                        TamizajeApto = a.TamizajeApto,
                        UsuarioFracciona = obtenerUsuario(a.UsuarioFraccionaId),
                        FechaFracciona = a.FechaFracciona,
                        UsuarioAlmacena = obtenerUsuario(a.UsuarioAlmacenaId),
                        FechaAlmacenado = a.FechaAlmacenado,
                        NombreReceptor = string.Format("{0} {1} {2}", a.ApellidoPaternoReceptor, a.ApellidoMaternoReceptor, a.NombreReceptor).Trim(),
                        NombreUserSalida = string.Format("{0} {1} {2}", a.ApellidoPaternoSalida, a.ApellidoMaternoSalida, a.NombreSalida).Trim(),
                        FechaHemoSalida = a.FechaSalida,
                        UsuarioPruebaComp = obtenerUsuario(a.UsuarioPruebaCompatibilidadId),
                        FechaPruebaCom = a.FechaPruebaCompatibilidad,
                        Evaluacion = new Evaluacion
                        {
                            EvaluacionId = a.EvaluacionId,
                            PostulanteId = a.PostulanteId,
                            BSAnalisisId = a.BSAnalisisId,
                            NumeroLoteDonante = a.NumeroLoteDonante,
                            NumeroLoteCandidato = a.NumeroLoteCandidato,
                            EstadoEvaluacionId = a.EstadoEvaluacionId,
                            TipoDonacionId = a.TipoDonacionId,
                            TipoDonanteId = a.TipoDonanteId,
                            TipoParentescoId = a.TipoParentescoId,
                            AceptaDonar = a.AceptaDonar
                        }
                    }).ToList();
#endif
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                        , "Error en el metodo:ListarTrazabilidadDonante."
                        , new object[] { null });
                }
            }
        }

        private static ProfesionalRecepcionHemo RegistrarProfesionalRecepcionHemo(ModelBD ctx, AlmacenRegistro salida, string nombreUsuario)
        {
            var documento = (salida.DocumentoProfesionalRecepcion ?? String.Empty).Trim();
            if (String.IsNullOrWhiteSpace(documento))
            {
                return null;
            }

            var profesionales = ctx.Set<ProfesionalRecepcionHemo>();
            var profesional = profesionales.FirstOrDefault(x => x.NroDocumento == documento && !x.FlagEliminado);
            if (profesional == null)
            {
                profesional = new ProfesionalRecepcionHemo
                {
                    NroDocumento = documento,
                    TipoDocumentoId = 1,
                    FlagActivo = true,
                    FlagEliminado = false,
                    CreadoPor = nombreUsuario,
                    FechaCreacion = DateTime.Now
                };
                profesionales.Add(profesional);
            }
            else
            {
                profesional.FlagActivo = true;
                profesional.ModificadoPor = nombreUsuario;
                profesional.FechaModificacion = DateTime.Now;
            }

            profesional.Nombres = (salida.NombresProfesionalRecepcion ?? String.Empty).Trim();
            profesional.ApellidoPaterno = (salida.ApellidoPaternoProfesionalRecepcion ?? String.Empty).Trim();
            profesional.ApellidoMaterno = (salida.ApellidoMaternoProfesionalRecepcion ?? String.Empty).Trim();
            profesional.FechaNacimiento = salida.FechaNacimientoProfesionalRecepcion;
            profesional.Sexo = (salida.SexoProfesionalRecepcion ?? String.Empty).Trim();

            return profesional;
        }

        private static DXSAlidaHemo RegistrarDiagnosticoSalidaHemo(ModelBD ctx, AlmacenRegistro salida, string nombreUsuario)
        {
            var descripcion = String.Join(" ", (salida.DiagnosticoSalida ?? String.Empty)
                .Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
            if (String.IsNullOrWhiteSpace(descripcion))
            {
                return null;
            }

            var diagnosticos = ctx.Set<DXSAlidaHemo>();
            DXSAlidaHemo diagnostico = null;

            if (salida.DXSAlidaHemoId.HasValue && salida.DXSAlidaHemoId.Value > 0)
            {
                var seleccionado = diagnosticos.FirstOrDefault(x =>
                    x.DXSAlidaHemoId == salida.DXSAlidaHemoId.Value &&
                    x.FlagActivo &&
                    !x.FlagEliminado);

                if (seleccionado != null &&
                    String.Equals((seleccionado.Descripcion ?? String.Empty).Trim(), descripcion, StringComparison.OrdinalIgnoreCase))
                {
                    return seleccionado;
                }
            }

            diagnostico = diagnosticos.FirstOrDefault(x =>
                !x.FlagEliminado &&
                x.Descripcion == descripcion);

            if (diagnostico != null)
            {
                if (!diagnostico.FlagActivo)
                {
                    diagnostico.FlagActivo = true;
                    diagnostico.ModificadoPor = nombreUsuario;
                    diagnostico.FechaModificacion = DateTime.Now;
                }

                return diagnostico;
            }

            diagnostico = new DXSAlidaHemo
            {
                Descripcion = descripcion,
                FlagActivo = true,
                FlagEliminado = false,
                CreadoPor = nombreUsuario,
                FechaCreacion = DateTime.Now
            };
            ctx.Set<DXSAlidaHemo>().Add(diagnostico);
            return diagnostico;
        }

        public override List<BSAnalisis> ListarTrazabilidadHemocomponentes(int? anio, int? mes, string nroLote, int? grupoId, int? HemocomponenteId, int? receptorId, int? postulanteId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<ExamenComplementario> repExamenComplementario = new EfRepositorio<ExamenComplementario>(ctx);

                    IRepositorio<ReceptorMovimiento> repRecepMovimiento = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<AlmacenMovimiento> repAlmMovimiento = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);

                    IRepositorio<PruebaCompatibilidad> repPruebaComp = new EfRepositorio<PruebaCompatibilidad>(ctx);

                    var lista = (from a in repRecepMovimiento.Table
                                 join b in repAlmMovimiento.Table on a.AlmacenMovimientoId equals b.AlmacenMovimientoId
                                 join c in repAlmRegistro.Table on b.AlmacenRegistroId equals c.AlmacenRegistroId
                                 join d in repFraccionamiento.Table on c.BSFraccionamientoId equals d.BSFraccionamientoId
                                 join e in repEvaluacion.Table on c.EvaluacionId equals e.EvaluacionId
                                 join f in repAnalisis.Table on c.BSAnalisisId equals f.BSAnalisisId
                                 join g in repPostulante.Table on e.PostulanteId equals g.PostulanteId
                                 join grupoPostulante in repGrupo.Table on g.GrupoId equals grupoPostulante.GrupoId into gruposPostulante
                                 from grupo in gruposPostulante.DefaultIfEmpty()
                                 join factorPostulante in repFactor.Table on g.FactorId equals factorPostulante.FactorId into factoresPostulante
                                 from factor in factoresPostulante.DefaultIfEmpty()
                                 join tipoDonacionPostulante in repTipoDonacion.Table on e.TipoDonacionId equals tipoDonacionPostulante.TipoDonacionId into tiposDonacionPostulante
                                 from tipoDonacion in tiposDonacionPostulante.DefaultIfEmpty()
                                 join examenComplementarioPostulante in repExamenComplementario.Table on e.ExamenComplementarioId equals examenComplementarioPostulante.ExamenComplementarioId into examenesComplementarios
                                 from examenComplementario in examenesComplementarios.DefaultIfEmpty()
                                 join h in repReceptor.Table on a.ReceptorId equals h.ReceptorId
                                 join i in repUsuario.Table on f.UsuarioTamizajeId equals i.UsuarioId into p1
                                 from q1 in p1.DefaultIfEmpty()                                 
                                 join j in repHemocomponente.Table on d.HemocomponenteId equals j.HemocomponenteId
                                 join k in repUsuario.Table on b.CreadoPor equals k.Username
                                 join l in repPruebaComp.Table on new { dat1 = (int?)h.ReceptorId, dat2 = (int?)d.HemocomponenteId, dat3 = (int?)f.BSAnalisisId } equals new { dat1 = l.ReceptorId, dat2 = l.HemocomponenteId, dat3 = l.BSAnalisisId } into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                 a.FlagEliminado == false && c.FlagActivo == true &&
                                 d.BSAnalisisId == c.BSAnalisisId &&
                                 e.BSAnalisisId == c.BSAnalisisId &&
                                 b.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida &&
                                 (grupoId == null || g.GrupoId == grupoId) &&
                                 (nroLote == null || e.NumeroLoteDonante == nroLote) &&
                                 (anio == null || a.FechaCreacion.Year == anio) &&
                                 (mes == null || a.FechaCreacion.Month == mes) &&
                                 (HemocomponenteId == null || j.HemocomponenteId == HemocomponenteId) &&
                                 (receptorId == null || h.ReceptorId == receptorId) &&
                                 (postulanteId == null || g.PostulanteId == postulanteId) &&
                                 (a.Devuelto == null || a.Devuelto == false) &&
                                 (string.IsNullOrEmpty(busquedaGeneral) ||
                                  g.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                  g.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  g.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  g.NumeroDocumento.Contains(busquedaGeneral) ||
                                  h.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                  h.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  h.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  h.CodigoReceptor.Contains(busquedaGeneral.ToUpper()) ||
                                  h.CodigoInterno.Contains(busquedaGeneral.ToUpper()) ||
                                  h.NroHistoriaClinica.Contains(busquedaGeneral.ToUpper()) ||
                                  e.NumeroLoteDonante.Contains(busquedaGeneral) ||
                                  e.NumeroLoteCandidato.Contains(busquedaGeneral) ||
                                  f.NroBolsa.Contains(busquedaGeneral) ||
                                  j.Abreviatura.Contains(busquedaGeneral.ToUpper()))
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     BSAnalisisId = c.BSAnalisisId,
                                     a.FechaCreacion,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion,
                                     EvaluacionId = c.EvaluacionId,
                                     PostulanteId = g.PostulanteId,
                                     j.Abreviatura,
                                     NombreHemocomponente = j.Nombre,
                                     d.FechaVencimiento,
                                     ValorAlmacen = c.Stock,
                                     SelloCalidadAlmacen = c.SelloCalidad,
                                     NombrePost = g.Nombres,
                                     ApePatPost = g.ApellidoPaterno,
                                     ApeMatPost = g.ApellidoMaterno,
                                     DocumentoPostulante = g.NumeroDocumento,
                                     SexoPostulante = g.Sexo,
                                     FechaEvaluacionPostulante = e.FechaCreacion,
                                     EstadoEvaluacionPostulante = e.EstadoEvaluacionId,
                                     TipoDonacionPostulante = tipoDonacion == null ? "" : tipoDonacion.Nombre,
                                     GrupoPostulante = grupo == null ? "" : grupo.Nombre,
                                     FactorPostulante = factor == null ? "" : factor.Nombre,
                                     FenotipoRH = examenComplementario == null ? "" : examenComplementario.FenotipoRh,
                                     CodigoEvaluacion = e.CodigoEvaluacion,
                                     f.UsuarioExtraccionId,
                                     f.FechaExtraccion,
                                     f.UsuarioTamizajeId,
                                     f.FechaTamizaje,
                                     f.TamizajeApto,
                                     NombreTam = q1 == null ? "" : q1.Nombres,
                                     ApePatTam = q1 == null ? "" : q1.ApellidoPaterno,
                                     ApeMatTam = q1 == null ? "" : q1.ApellidoMaterno,
                                     f.UsuarioFraccionaId,
                                     f.FechaFracciona,
                                     e.NumeroLoteDonante,
                                     e.NumeroLoteCandidato,
                                     //e.NumeroLoteTemporal,
                                     e.EstadoEvaluacionId,
                                     e.CalificadorId,
                                     e.FechaCalificacion,
                                     f.NroBolsa,
                                     f.UsuarioAlmacenaId,
                                     f.FechaAlmacenado,
                                     NombreRecep = h.Nombres,
                                     ApePatRecep = h.ApellidoPaterno,
                                     ApeMatRecep = h.ApellidoMaterno,
                                     NombreSal = k.Nombres,
                                     ApePatSal = k.ApellidoPaterno,
                                     ApeMatSal = k.ApellidoMaterno,
                                     FechaSalida = b.FechaCreacion,
                                     UserPruebaComp = q2 == null ? default(int?) : q2.ResposableId,
                                     FechaPruebaComp = q2 == null ? default(DateTime?) : q2.FechaCreacion
                                 });

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);


                    var listaFinal = lista.ToList().Select(a => new BSAnalisis()
                    {
                        BSAnalisisId = (int)a.BSAnalisisId,
                        FechaCreacion = a.FechaCreacion,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        CreadoPor = a.CreadoPor,
                        ModificadoPor = a.ModificadoPor,
                        FechaModificacion = a.FechaModificacion,
                        EvaluacionId = a.EvaluacionId,
                        PostulanteId = a.PostulanteId,
                        AbreviaturaHemo = a.Abreviatura,
                        NombreHemocomponente = a.NombreHemocomponente,
                        FechaVencimiento = a.FechaVencimiento,
                        ValorAlmacen = a.ValorAlmacen,
                        SelloCalidadAlmacen = a.SelloCalidadAlmacen,
                        NroBolsa = a.NroBolsa,
                        NombrePostulante = string.Format("{0} {1} {2}", a.ApePatPost, a.ApeMatPost, a.NombrePost),
                        DocumentoPostulante = a.DocumentoPostulante,
                        SexoPostulante = a.SexoPostulante == "M" ? "Masculino" : (a.SexoPostulante == "F" ? "Femenino" : "No registrado"),
                        FechaEvaluacionPostulante = a.FechaEvaluacionPostulante.ToString("dd/MM/yyyy"),
                        EstadoEvaluacionPostulante = a.EstadoEvaluacionPostulante.HasValue ? Util.GetEnumDescription((EstadoEvaluacion)a.EstadoEvaluacionPostulante.Value) : "Pendiente",
                        TipoDonacionPostulante = String.IsNullOrWhiteSpace(a.TipoDonacionPostulante) ? "No registrado" : a.TipoDonacionPostulante,
                        GrupoPostulante = String.Concat(a.GrupoPostulante ?? "", " ", a.FactorPostulante == "POSITIVO" ? "+" : (a.FactorPostulante == "NEGATIVO" ? "-" : a.FactorPostulante ?? "")).Trim(),
                        FenotipoRH = a.FenotipoRH,
                        Evaluacion = new Evaluacion()
                        {
                            EvaluacionId = a.EvaluacionId ?? 0,
                            NumeroLoteCandidato = a.NumeroLoteCandidato,
                            NumeroLoteDonante = a.NumeroLoteDonante,
                            //NumeroLoteTemporal = a.NumeroLoteTemporal,
                            EstadoEvaluacionId = a.EstadoEvaluacionId,
                            CodigoEvaluacion = a.CodigoEvaluacion,
                            Calificador = repUsuario.GetById(a.CalificadorId),
                            FechaCalificacion = a.FechaCalificacion
                        },
                        UsuarioExtraccion = repUsuario.GetById(a.UsuarioExtraccionId),
                        FechaExtraccion = a.FechaExtraccion,
                        UsuarioTamizaje = new Usuario()
                        {
                            UsuarioId = a.UsuarioTamizajeId == null ? 0 : (int)a.UsuarioTamizajeId,
                            Nombres = a.NombreTam,
                            ApellidoPaterno = a.ApePatTam == null ? "" : a.ApePatTam,
                            ApellidoMaterno = a.ApeMatTam == null ? "" : a.ApeMatTam
                        },
                        FechaTamizaje = a.FechaTamizaje,
                        TamizajeApto = a.TamizajeApto,
                        UsuarioFracciona = repUsuario.GetById(a.UsuarioFraccionaId),
                        FechaFracciona = a.FechaFracciona,
                        UsuarioAlmacena = repUsuario.GetById(a.UsuarioAlmacenaId),
                        FechaAlmacenado = a.FechaAlmacenado,
                        NombreReceptor = string.Format("{0} {1} {2}", a.ApePatRecep, a.ApeMatRecep, a.NombreRecep),
                        NombreUserSalida = string.Format("{0} {1} {2}", a.ApePatSal, a.ApeMatSal, a.NombreSal),
                        FechaHemoSalida = a.FechaSalida,
                        UsuarioPruebaComp = (a.UserPruebaComp != null) ? repUsuario.GetById(a.UserPruebaComp) : new Usuario(),
                        FechaPruebaCom = a.FechaPruebaComp
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarHemocomponentesTransfundidos."
                          , new object[] { null });
                }
            }
        }

        public override List<BSAnalisis> ListarReactividadMuestras(int? anio, int? mes, int? dia, int? tipoDonacionId, bool? bMuestra, string tipoPrueba, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<BSAnalisis> repBSAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<ExamenClinico> repExaClinico = new EfRepositorio<ExamenClinico>(ctx);
                    IRepositorio<ExamenComplementario> repExaComplementario = new EfRepositorio<ExamenComplementario>(ctx);

                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<EstadoCivil> repEstadoCivil = new EfRepositorio<EstadoCivil>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repBSAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                 join d in repGrupo.Table on a.GrupoId equals d.GrupoId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join e in repFactor.Table on a.FactorId equals e.FactorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join f in repTipoDonacion.Table on b.TipoDonacionId equals f.TipoDonacionId into p3
                                 from q3 in p3.DefaultIfEmpty()

                                 where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                 b.FlagEliminado == false && c.FlagEliminado == false &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (mes == null || b.FechaCreacion.Month == mes) &&
                                 (dia == null || b.FechaCreacion.Day == dia) &&
                                 (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                 (bMuestra == null || c.TamizajeAntiVIH == bMuestra) && (c.TamizajeAntiVIH != null)
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     a.PostulanteId,
                                     a.GrupoId,
                                     Grupo = q1 == null ? "" : q1.Nombre,
                                     a.FactorId,
                                     Factor = q2 == null ? "" : q2.Nombre,
                                     a.TipoDonacionId,
                                     TipoDonacion = q3 == null ? "" : q3.Nombre,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     b.BSAnalisisId,
                                     Prueba = "AntiVIH",
                                     Resultado = c.TamizajeAntiVIH,
                                     c.TamizajeApto,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     //b.NumeroLoteTemporal
                                 }).Concat(
                        from a in repPostulante.Table
                        join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                        join c in repBSAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                        join d in repGrupo.Table on a.GrupoId equals d.GrupoId into p1
                        from q1 in p1.DefaultIfEmpty()
                        join e in repFactor.Table on a.FactorId equals e.FactorId into p2
                        from q2 in p2.DefaultIfEmpty()
                        join f in repTipoDonacion.Table on b.TipoDonacionId equals f.TipoDonacionId into p3
                        from q3 in p3.DefaultIfEmpty()

                        where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                        b.FlagEliminado == false && c.FlagEliminado == false &&
                        (anio == null || b.FechaCreacion.Year == anio) &&
                        (mes == null || b.FechaCreacion.Month == mes) &&
                        (dia == null || b.FechaCreacion.Day == dia) &&
                        (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                        (bMuestra == null || c.TamizajeAntiHTLV == bMuestra) && (c.TamizajeAntiHTLV != null)
                        select new
                        {
                            b.EvaluacionId,
                            b.FechaCreacion,
                            b.EstadoEvaluacionId,
                            b.ExamenClinicoId,
                            b.ExamenComplementarioId,
                            b.FlagActivo,
                            b.CodigoEvaluacion,
                            a.PostulanteId,
                            a.GrupoId,
                            Grupo = q1 == null ? "" : q1.Nombre,
                            a.FactorId,
                            Factor = q2 == null ? "" : q2.Nombre,
                            a.TipoDonacionId,
                            TipoDonacion = q3 == null ? "" : q3.Nombre,
                            CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                            a.Nombres,
                            a.ApellidoPaterno,
                            a.ApellidoMaterno,
                            PostulanteFlagActivo = a.FlagActivo,
                            a.FlagEliminado,
                            b.BSAnalisisId,
                            Prueba = "AntiHTLV",
                            Resultado = c.TamizajeAntiHTLV,
                            c.TamizajeApto,
                            b.NumeroLoteCandidato,
                            b.NumeroLoteDonante,
                            //b.NumeroLoteTemporal
                        }).Concat(from a in repPostulante.Table
                                  join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                  join c in repBSAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repGrupo.Table on a.GrupoId equals d.GrupoId into p1
                                  from q1 in p1.DefaultIfEmpty()
                                  join e in repFactor.Table on a.FactorId equals e.FactorId into p2
                                  from q2 in p2.DefaultIfEmpty()
                                  join f in repTipoDonacion.Table on b.TipoDonacionId equals f.TipoDonacionId into p3
                                  from q3 in p3.DefaultIfEmpty()

                                  where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                  b.FlagEliminado == false && c.FlagEliminado == false &&
                                  (anio == null || b.FechaCreacion.Year == anio) &&
                                  (mes == null || b.FechaCreacion.Month == mes) &&
                                  (dia == null || b.FechaCreacion.Day == dia) &&
                                  (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                  (bMuestra == null || c.TamizajeAntiVHC == bMuestra) && (c.TamizajeAntiVHC != null)
                                  select new
                                  {
                                      b.EvaluacionId,
                                      b.FechaCreacion,
                                      b.EstadoEvaluacionId,
                                      b.ExamenClinicoId,
                                      b.ExamenComplementarioId,
                                      b.FlagActivo,
                                      b.CodigoEvaluacion,
                                      a.PostulanteId,
                                      a.GrupoId,
                                      Grupo = q1 == null ? "" : q1.Nombre,
                                      a.FactorId,
                                      Factor = q2 == null ? "" : q2.Nombre,
                                      a.TipoDonacionId,
                                      TipoDonacion = q3 == null ? "" : q3.Nombre,
                                      CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                      a.Nombres,
                                      a.ApellidoPaterno,
                                      a.ApellidoMaterno,
                                      PostulanteFlagActivo = a.FlagActivo,
                                      a.FlagEliminado,
                                      b.BSAnalisisId,
                                      Prueba = "AntiVHC",
                                      Resultado = c.TamizajeAntiVHC,
                                      c.TamizajeApto,
                                      b.NumeroLoteCandidato,
                                      b.NumeroLoteDonante,
                                      //b.NumeroLoteTemporal
                                  }).Concat(from a in repPostulante.Table
                                            join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                            join c in repBSAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                            join d in repGrupo.Table on a.GrupoId equals d.GrupoId into p1
                                            from q1 in p1.DefaultIfEmpty()
                                            join e in repFactor.Table on a.FactorId equals e.FactorId into p2
                                            from q2 in p2.DefaultIfEmpty()
                                            join f in repTipoDonacion.Table on b.TipoDonacionId equals f.TipoDonacionId into p3
                                            from q3 in p3.DefaultIfEmpty()

                                            where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                            b.FlagEliminado == false && c.FlagEliminado == false &&
                                            (anio == null || b.FechaCreacion.Year == anio) &&
                                            (mes == null || b.FechaCreacion.Month == mes) &&
                                            (dia == null || b.FechaCreacion.Day == dia) &&
                                            (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                            (bMuestra == null || c.TamizajeAntiChagas == bMuestra) && (c.TamizajeAntiChagas != null)
                                            select new
                                            {
                                                b.EvaluacionId,
                                                b.FechaCreacion,
                                                b.EstadoEvaluacionId,
                                                b.ExamenClinicoId,
                                                b.ExamenComplementarioId,
                                                b.FlagActivo,
                                                b.CodigoEvaluacion,
                                                a.PostulanteId,
                                                a.GrupoId,
                                                Grupo = q1 == null ? "" : q1.Nombre,
                                                a.FactorId,
                                                Factor = q2 == null ? "" : q2.Nombre,
                                                a.TipoDonacionId,
                                                TipoDonacion = q3 == null ? "" : q3.Nombre,
                                                CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                                a.Nombres,
                                                a.ApellidoPaterno,
                                                a.ApellidoMaterno,
                                                PostulanteFlagActivo = a.FlagActivo,
                                                a.FlagEliminado,
                                                b.BSAnalisisId,
                                                Prueba = "AntiCHAGAS",
                                                Resultado = c.TamizajeAntiChagas,
                                                c.TamizajeApto,
                                                b.NumeroLoteCandidato,
                                                b.NumeroLoteDonante,
                                                //b.NumeroLoteTemporal
                                            }).Concat(from a in repPostulante.Table
                                                      join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                                      join c in repBSAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                                      join d in repGrupo.Table on a.GrupoId equals d.GrupoId into p1
                                                      from q1 in p1.DefaultIfEmpty()
                                                      join e in repFactor.Table on a.FactorId equals e.FactorId into p2
                                                      from q2 in p2.DefaultIfEmpty()
                                                      join f in repTipoDonacion.Table on b.TipoDonacionId equals f.TipoDonacionId into p3
                                                      from q3 in p3.DefaultIfEmpty()

                                                      where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                                      b.FlagEliminado == false && c.FlagEliminado == false &&
                                                      (anio == null || b.FechaCreacion.Year == anio) &&
                                                      (mes == null || b.FechaCreacion.Month == mes) &&
                                                      (dia == null || b.FechaCreacion.Day == dia) &&
                                                      (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                                      (bMuestra == null || c.TamizajeAntiCoreVHB == bMuestra) && (c.TamizajeAntiCoreVHB != null)
                                                      select new
                                                      {
                                                          b.EvaluacionId,
                                                          b.FechaCreacion,
                                                          b.EstadoEvaluacionId,
                                                          b.ExamenClinicoId,
                                                          b.ExamenComplementarioId,
                                                          b.FlagActivo,
                                                          b.CodigoEvaluacion,
                                                          a.PostulanteId,
                                                          a.GrupoId,
                                                          Grupo = q1 == null ? "" : q1.Nombre,
                                                          a.FactorId,
                                                          Factor = q2 == null ? "" : q2.Nombre,
                                                          a.TipoDonacionId,
                                                          TipoDonacion = q3 == null ? "" : q3.Nombre,
                                                          CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                                          a.Nombres,
                                                          a.ApellidoPaterno,
                                                          a.ApellidoMaterno,
                                                          PostulanteFlagActivo = a.FlagActivo,
                                                          a.FlagEliminado,
                                                          b.BSAnalisisId,
                                                          Prueba = "AntiCoreVHB",
                                                          Resultado = c.TamizajeAntiCoreVHB,
                                                          c.TamizajeApto,
                                                          b.NumeroLoteCandidato,
                                                          b.NumeroLoteDonante,
                                                          //b.NumeroLoteTemporal
                                                      }).Concat(from a in repPostulante.Table
                                                                join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                                                join c in repBSAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                                                join d in repGrupo.Table on a.GrupoId equals d.GrupoId into p1
                                                                from q1 in p1.DefaultIfEmpty()
                                                                join e in repFactor.Table on a.FactorId equals e.FactorId into p2
                                                                from q2 in p2.DefaultIfEmpty()
                                                                join f in repTipoDonacion.Table on b.TipoDonacionId equals f.TipoDonacionId into p3
                                                                from q3 in p3.DefaultIfEmpty()

                                                                where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                                                b.FlagEliminado == false && c.FlagEliminado == false &&
                                                                (anio == null || b.FechaCreacion.Year == anio) &&
                                                                (mes == null || b.FechaCreacion.Month == mes) &&
                                                                (dia == null || b.FechaCreacion.Day == dia) &&
                                                                (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                                                (bMuestra == null || c.TamizajeSifilis == bMuestra) && (c.TamizajeSifilis != null)
                                                                select new
                                                                {
                                                                    b.EvaluacionId,
                                                                    b.FechaCreacion,
                                                                    b.EstadoEvaluacionId,
                                                                    b.ExamenClinicoId,
                                                                    b.ExamenComplementarioId,
                                                                    b.FlagActivo,
                                                                    b.CodigoEvaluacion,
                                                                    a.PostulanteId,
                                                                    a.GrupoId,
                                                                    Grupo = q1 == null ? "" : q1.Nombre,
                                                                    a.FactorId,
                                                                    Factor = q2 == null ? "" : q2.Nombre,
                                                                    a.TipoDonacionId,
                                                                    TipoDonacion = q3 == null ? "" : q3.Nombre,
                                                                    CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                                                    a.Nombres,
                                                                    a.ApellidoPaterno,
                                                                    a.ApellidoMaterno,
                                                                    PostulanteFlagActivo = a.FlagActivo,
                                                                    a.FlagEliminado,
                                                                    b.BSAnalisisId,
                                                                    Prueba = "Sifilis",
                                                                    Resultado = c.TamizajeSifilis,
                                                                    c.TamizajeApto,
                                                                    b.NumeroLoteCandidato,
                                                                    b.NumeroLoteDonante,
                                                                    //b.NumeroLoteTemporal
                                                                }).Concat(from a in repPostulante.Table
                                                                          join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                                                          join c in repBSAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                                                          join d in repGrupo.Table on a.GrupoId equals d.GrupoId into p1
                                                                          from q1 in p1.DefaultIfEmpty()
                                                                          join e in repFactor.Table on a.FactorId equals e.FactorId into p2
                                                                          from q2 in p2.DefaultIfEmpty()
                                                                          join f in repTipoDonacion.Table on b.TipoDonacionId equals f.TipoDonacionId into p3
                                                                          from q3 in p3.DefaultIfEmpty()

                                                                          where //b.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                                                                          b.FlagEliminado == false && c.FlagEliminado == false &&
                                                                          (anio == null || b.FechaCreacion.Year == anio) &&
                                                                          (mes == null || b.FechaCreacion.Month == mes) &&
                                                                          (dia == null || b.FechaCreacion.Day == dia) &&
                                                                          (tipoDonacionId == null || b.TipoDonacionId == tipoDonacionId) &&
                                                                          (bMuestra == null || c.TamizajeHBSAg == bMuestra) && (c.TamizajeHBSAg != null)
                                                                          select new
                                                                          {
                                                                              b.EvaluacionId,
                                                                              b.FechaCreacion,
                                                                              b.EstadoEvaluacionId,
                                                                              b.ExamenClinicoId,
                                                                              b.ExamenComplementarioId,
                                                                              b.FlagActivo,
                                                                              b.CodigoEvaluacion,
                                                                              a.PostulanteId,
                                                                              a.GrupoId,
                                                                              Grupo = q1 == null ? "" : q1.Nombre,
                                                                              a.FactorId,
                                                                              Factor = q2 == null ? "" : q2.Nombre,
                                                                              a.TipoDonacionId,
                                                                              TipoDonacion = q3 == null ? "" : q3.Nombre,
                                                                              CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                                                              a.Nombres,
                                                                              a.ApellidoPaterno,
                                                                              a.ApellidoMaterno,
                                                                              PostulanteFlagActivo = a.FlagActivo,
                                                                              a.FlagEliminado,
                                                                              b.BSAnalisisId,
                                                                              Prueba = "HBSAg",
                                                                              Resultado = c.TamizajeHBSAg,
                                                                              c.TamizajeApto,
                                                                              b.NumeroLoteCandidato,
                                                                              b.NumeroLoteDonante,
                                                                              //b.NumeroLoteTemporal
                                                                          });

                    if (!string.IsNullOrEmpty(tipoPrueba))
                    {
                        nroTotalRegistros = (from a in lista.Where(o => o.Prueba == tipoPrueba)
                                             select a).Count();
                        lista = lista.Where(o => o.Prueba == tipoPrueba).OrderBy(o => o.FechaCreacion).Skip((page - 1) * rows).Take(rows);
                    }
                    else
                    {
                        nroTotalRegistros = (from a in lista
                                             select a).Count();
                        lista = lista.OrderBy(o => o.FechaCreacion).Skip((page - 1) * rows).Take(rows);
                    }
                    
                    var listaFinal = lista.ToList().Select(m => new BSAnalisis()
                    {
                        EvaluacionId = m.EvaluacionId,
                        FechaCreacion = m.FechaCreacion,
                        PostulanteId = m.PostulanteId,
                        FlagActivo = m.FlagActivo,
                        BSAnalisisId = (int)m.BSAnalisisId,
                        TamizajeApto = m.TamizajeApto,
                        Prueba = m.Prueba,
                        Resultado = m.Resultado,
                        Evaluacion = new Evaluacion()
                        {
                            EstadoEvaluacionId = m.EstadoEvaluacionId,
                            CodigoEvaluacion = m.CodigoEvaluacion,
                            NumeroLoteDonante = m.NumeroLoteDonante,
                            //NumeroLoteTemporal = m.NumeroLoteTemporal,
                            NumeroLoteCandidato = m.NumeroLoteCandidato,
                            TipoDonacionId = m.TipoDonacionId,
                            TipoDonacion = new TipoDonacion()
                            {
                                Nombre = m.TipoDonacion
                            }
                        },
                        Postulante = new Postulante()
                        {
                            PostulanteId = m.PostulanteId,
                            GrupoId = m.GrupoId,
                            Grupo = new Grupo()
                            {
                                Nombre = m.Grupo
                            },
                            FactorId = m.FactorId,
                            Factor = new Factor()
                            {
                                Nombre = m.Factor
                            },
                            CodigoPostulante = m.CodigoPostulante,
                            Nombres = m.Nombres,
                            ApellidoPaterno = m.ApellidoPaterno,
                            ApellidoMaterno = m.ApellidoMaterno,
                            FlagActivo = m.PostulanteFlagActivo,
                            FlagEliminado = m.FlagEliminado,
                        }
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarReactividadMuestras."
                          , new object[] { null });
                }
            }
        }

        public override List<BSAnalisis> ListarUnidadesDespachadas(int? anio, int? mes, int? dia, int? hemocomponenteId, int? tipoEntregaId, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);

                    IRepositorio<ReceptorMovimiento> repRecepMovimiento = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<AlmacenMovimiento> repAlmMovimiento = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);

                    var lista = (from a in repRecepMovimiento.Table
                                 join b in repAlmMovimiento.Table on a.AlmacenMovimientoId equals b.AlmacenMovimientoId
                                 join c in repAlmRegistro.Table on b.AlmacenRegistroId equals c.AlmacenRegistroId
                                 join d in repFraccionamiento.Table on c.BSFraccionamientoId equals d.BSFraccionamientoId
                                 join e in repEvaluacion.Table on c.EvaluacionId equals e.EvaluacionId
                                 join f in repAnalisis.Table on c.BSAnalisisId equals f.BSAnalisisId
                                 join g in repPostulante.Table on e.PostulanteId equals g.PostulanteId
                                 join h in repReceptor.Table on a.ReceptorId equals h.ReceptorId
                                 join i in repUsuario.Table on f.UsuarioTamizajeId equals i.UsuarioId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join j in repHemocomponente.Table on d.HemocomponenteId equals j.HemocomponenteId
                                 where a.FlagActivo == true &&
                                 a.FlagEliminado == false && c.FlagActivo == true &&
                                 d.BSAnalisisId == c.BSAnalisisId &&
                                 e.BSAnalisisId == c.BSAnalisisId &&
                                 b.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida &&
                                 (tipoEntregaId == null || b.TipoEntregaId == tipoEntregaId) &&
                                 (anio == null || a.FechaCreacion.Year == anio) &&
                                 (mes == null || a.FechaCreacion.Month == mes) &&
                                 (dia == null || b.FechaCreacion.Day == dia) &&
                                 (hemocomponenteId == null || j.HemocomponenteId == hemocomponenteId) &&
                                 (a.Devuelto == null || a.Devuelto == false)
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     BSAnalisisId = c.BSAnalisisId,
                                     a.FechaCreacion,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion,
                                     FechaExtraccion = f.FechaExtraccion,
                                     f.UsuarioTamizajeId,
                                     NombreTam = q1 == null ? "" : q1.Nombres,
                                     ApePatTam = q1 == null ? "" : q1.ApellidoPaterno,
                                     ApeMatTam = q1 == null ? "" : q1.ApellidoMaterno,
                                     NombrePost = g.Nombres,
                                     ApePatPost = g.ApellidoPaterno,
                                     ApeMatPost = g.ApellidoMaterno,
                                     f.FechaTamizaje,
                                     f.TamizajeApto,
                                     //b.NroLote,
                                     e.NumeroLoteDonante,
                                     e.NumeroLoteCandidato,
                                     f.NroBolsa,
                                     NombreRecep = h.Nombres,
                                     ApePatRecep = h.ApellidoPaterno,
                                     ApeMatRecep = h.ApellidoMaterno,
                                     j.Abreviatura,
                                     j.Nombre,
                                     j.Vigencia,
                                     b.TipoEntregaId,
                                     d.FechaVencimiento
                                 });

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);


                    var listaFinal = lista.ToList().Select(a => new BSAnalisis()
                    {
                        BSAnalisisId = (int)a.BSAnalisisId,
                        FechaCreacion = a.FechaCreacion,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        CreadoPor = a.CreadoPor,
                        FechaTamizaje = a.FechaTamizaje,
                        FechaExtraccion = a.FechaExtraccion,
                        ModificadoPor = a.ModificadoPor,
                        FechaModificacion = a.FechaModificacion,
                        NroBolsa = a.NroBolsa,
                        NroLote = a.NumeroLoteDonante,
                        TamizajeApto = a.TamizajeApto,
                        NombrePostulante = string.Format("{0} {1} {2}", a.ApePatPost, a.ApeMatPost, a.NombrePost),
                        NombreReceptor = string.Format("{0} {1} {2}", a.ApePatRecep, a.ApeMatRecep, a.NombreRecep),
                        UsuarioTamizaje = new Usuario()
                        {
                            UsuarioId = a.UsuarioTamizajeId == null ? 0 : (int)a.UsuarioTamizajeId,
                            Nombres = a.NombreTam,
                            ApellidoPaterno = a.ApePatTam == null ? "" : a.ApePatTam,
                            ApellidoMaterno = a.ApeMatTam == null ? "" : a.ApeMatTam
                        },
                        Hemocomponente = new Hemocomponente()
                        {
                            Nombre = a.Nombre,
                            Abreviatura = a.Abreviatura,
                            Vigencia = a.Vigencia,
                            FechaVencimiento = a.FechaVencimiento,
                            TipoEntregaId = a.TipoEntregaId
                        }

                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarUnidadesDespachadas."
                          , new object[] { null });
                }
            }
        }

        public override List<BSFraccionamiento> ListarUnidadesEliminadas(int? anio, int? mes, int? grupoId, int? factorId, int? tipoEliminacionId, int? hemocomponenteId, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Usuario> repUsuario = new EfRepositorio<Usuario>(ctx);

                    IRepositorio<ReceptorMovimiento> repRecepMovimiento = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<AlmacenMovimiento> repAlmMovimiento = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);

                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

                    IRepositorio<TipoEliminacionH> repTipoEH = new EfRepositorio<TipoEliminacionH>(ctx);

                    var lista = (from a in repRecepMovimiento.Table
                                 join b in repAlmMovimiento.Table on a.AlmacenMovimientoId equals b.AlmacenMovimientoId
                                 join c in repAlmRegistro.Table on b.AlmacenRegistroId equals c.AlmacenRegistroId
                                 join d in repFraccionamiento.Table on c.BSFraccionamientoId equals d.BSFraccionamientoId
                                 join e in repEvaluacion.Table on c.EvaluacionId equals e.EvaluacionId
                                 join f in repAnalisis.Table on c.BSAnalisisId equals f.BSAnalisisId
                                 join g in repPostulante.Table on e.PostulanteId equals g.PostulanteId
                                 join h in repReceptor.Table on a.ReceptorId equals h.ReceptorId
                                 join i in repUsuario.Table on f.UsuarioTamizajeId equals i.UsuarioId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join j in repHemocomponente.Table on d.HemocomponenteId equals j.HemocomponenteId
                                 join k in repGrupo.Table on g.GrupoId equals k.GrupoId
                                 join l in repFactor.Table on g.FactorId equals l.FactorId
                                 join m in repTipoEH.Table on c.TipoEliminacionHId equals m.TipoEliminacionHId
                                 where a.FlagActivo == true &&
                                 a.FlagEliminado == false && c.FlagActivo == true &&
                                 d.BSAnalisisId == c.BSAnalisisId &&
                                 e.BSAnalisisId == c.BSAnalisisId &&
                                 b.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Elmininado &&
                                 (grupoId == null || g.GrupoId == grupoId) &&
                                 (factorId == null || g.FactorId == factorId) &&
                                 (anio == null || a.FechaCreacion.Year == anio) &&
                                 (mes == null || a.FechaCreacion.Month == mes) &&
                                 (hemocomponenteId == null || j.HemocomponenteId == hemocomponenteId) &&
                                 (tipoEliminacionId == null || c.TipoEliminacionHId == tipoEliminacionId)
                                 select new
                                 {
                                     d.BSFraccionamientoId,
                                     BSAnalisisId = (int)c.BSAnalisisId,
                                     a.FechaCreacion,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion,
                                     FechaExtraccion = f.FechaExtraccion,
                                     f.UsuarioTamizajeId,
                                     NombreTam = q1 == null ? "" : q1.Nombres,
                                     ApePatTam = q1 == null ? "" : q1.ApellidoPaterno,
                                     ApeMatTam = q1 == null ? "" : q1.ApellidoMaterno,
                                     NombrePost = g.Nombres,
                                     ApePatPost = g.ApellidoPaterno,
                                     ApeMatPost = g.ApellidoMaterno,
                                     f.FechaTamizaje,
                                     f.TamizajeApto,
                                     e.NumeroLoteDonante,
                                     e.NumeroLoteCandidato,
                                     f.NroBolsa,
                                     NombreRecep = h.Nombres,
                                     ApePatRecep = h.ApellidoPaterno,
                                     ApeMatRecep = h.ApellidoMaterno,
                                     j.Abreviatura,
                                     j.Nombre,
                                     j.Vigencia,
                                     d.FechaVencimiento,
                                     Grupo = k.Nombre,
                                     Factor = l.Nombre,
                                     TipoEliminacion = m.Nombre,
                                     c.FechaEliminacion,
                                     c.UsuarioEliminaconId,
                                     c.MotivoEliminacion
                                 }).Concat(from a in repRecepMovimiento.Table
                                           join d in repFraccionamiento.Table on a.BSFraccionamientoId equals d.BSFraccionamientoId
                                           join f in repAnalisis.Table on d.BSAnalisisId equals f.BSAnalisisId
                                           join e in repEvaluacion.Table on f.BSAnalisisId equals e.BSAnalisisId
                                           join g in repPostulante.Table on e.PostulanteId equals g.PostulanteId
                                           join h in repReceptor.Table on a.ReceptorId equals h.ReceptorId
                                           join i in repUsuario.Table on f.UsuarioTamizajeId equals i.UsuarioId into p1
                                           from q1 in p1.DefaultIfEmpty()
                                           join j in repHemocomponente.Table on d.HemocomponenteId equals j.HemocomponenteId
                                           join k in repGrupo.Table on g.GrupoId equals k.GrupoId
                                           join l in repFactor.Table on g.FactorId equals l.FactorId
                                           join m in repTipoEH.Table on d.TipoEliminacionHId equals m.TipoEliminacionHId
                                           where a.FlagActivo == true &&
                                           a.FlagEliminado == false && d.FlagEliminado == true &&
                                           d.TipoEliminacionHId != null &&
                                           (grupoId == null || g.GrupoId == grupoId) &&
                                           (factorId == null || g.FactorId == factorId) &&
                                           (anio == null || a.FechaCreacion.Year == anio) &&
                                           (mes == null || a.FechaCreacion.Month == mes) &&
                                           (hemocomponenteId == null || j.HemocomponenteId == hemocomponenteId) &&
                                           (tipoEliminacionId == null || d.TipoEliminacionHId == tipoEliminacionId)
                                           select new
                                           {
                                               d.BSFraccionamientoId,
                                               BSAnalisisId = f.BSAnalisisId,
                                               a.FechaCreacion,
                                               FlagActivo = a.FlagActivo,
                                               FlagEliminado = a.FlagEliminado,
                                               CreadoPor = a.CreadoPor,
                                               ModificadoPor = a.ModificadoPor,
                                               FechaModificacion = a.FechaModificacion,
                                               FechaExtraccion = f.FechaExtraccion,
                                               f.UsuarioTamizajeId,
                                               NombreTam = q1 == null ? "" : q1.Nombres,
                                               ApePatTam = q1 == null ? "" : q1.ApellidoPaterno,
                                               ApeMatTam = q1 == null ? "" : q1.ApellidoMaterno,
                                               NombrePost = g.Nombres,
                                               ApePatPost = g.ApellidoPaterno,
                                               ApeMatPost = g.ApellidoMaterno,
                                               f.FechaTamizaje,
                                               f.TamizajeApto,
                                               e.NumeroLoteDonante,
                                               e.NumeroLoteCandidato,
                                               f.NroBolsa,
                                               NombreRecep = h.Nombres,
                                               ApePatRecep = h.ApellidoPaterno,
                                               ApeMatRecep = h.ApellidoMaterno,
                                               j.Abreviatura,
                                               j.Nombre,
                                               j.Vigencia,
                                               d.FechaVencimiento,
                                               Grupo = k.Nombre,
                                               Factor = l.Nombre,
                                               TipoEliminacion = m.Nombre,
                                               d.FechaEliminacion,
                                               d.UsuarioEliminaconId,
                                               d.MotivoEliminacion
                                           });

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.OrderBy(o => o.BSFraccionamientoId).Skip((page - 1) * rows).Take(rows);


                    var listaFinal = lista.ToList().Select(a => new BSFraccionamiento()
                    {
                        BSFraccionamientoId = a.BSFraccionamientoId,
                        BSAnalisisId = (int)a.BSAnalisisId,
                        FechaCreacion = a.FechaCreacion,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        CreadoPor = a.CreadoPor,
                        FechaExtraccion = a.FechaExtraccion,
                        ModificadoPor = a.ModificadoPor,
                        FechaModificacion = a.FechaModificacion,
                        NroBolsa = a.NroBolsa,
                        NroLote = a.NumeroLoteDonante,
                        TamizajeApto = a.TamizajeApto,
                        GrupoSanguineo = a.Grupo,
                        Factor = a.Factor,
                        NombrePostulante = string.Format("{0} {1} {2}", a.ApePatPost, a.ApeMatPost, a.NombrePost),
                        NombreReceptor = string.Format("{0} {1} {2}", a.ApePatRecep, a.ApeMatRecep, a.NombreRecep),
                        Hemocomponente = new Hemocomponente()
                        {
                            Nombre = a.Nombre,
                            Abreviatura = a.Abreviatura,
                            Vigencia = a.Vigencia,
                            FechaVencimiento = a.FechaVencimiento
                        },
                        UsuarioEliminacion = repUsuario.GetById(a.UsuarioEliminaconId),
                        FechaEliminacion = a.FechaEliminacion,
                        TipoEliminacion = a.TipoEliminacion,
                        MotivoEliminacion = a.MotivoEliminacion

                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ListarUnidadesEliminadas."
                          , new object[] { null });
                }
            }
        }
        #endregion

        #region Modificar Lote Donane
        public override List<Evaluacion> ListarEvaluacionDonante(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, DateTime? fecha, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);                    
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);

                    var lista = (from a in repPostulante.Table
                                 join b in repEvaluacion.Table on a.PostulanteId equals b.PostulanteId
                                 join c in repAnalisis.Table on b.BSAnalisisId equals c.BSAnalisisId
                                 join d in repGrupo.Table on a.GrupoId equals d.GrupoId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 join e in repFactor.Table on a.FactorId equals e.FactorId into p4
                                 from q4 in p4.DefaultIfEmpty()
                                 where b.PeriodoFicha == periodo &&
                                 (nombreCompleto == null || (a.Nombres + " " + a.ApellidoPaterno + " " + a.ApellidoMaterno + a.NumeroDocumento + a.CodigoPostulante).Contains(nombreCompleto)) &&
                                 (estadoEvaluacionId == null || b.EstadoEvaluacionId == estadoEvaluacionId) && b.FlagEliminado == false &&
                                 (anio == null || b.FechaCreacion.Year == anio) &&
                                 (string.IsNullOrEmpty(busquedaGeneral) ||
                                  a.Nombres.Contains(busquedaGeneral.ToUpper()) ||
                                  a.ApellidoPaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  a.ApellidoMaterno.Contains(busquedaGeneral.ToUpper()) ||
                                  a.NumeroDocumento.Contains(busquedaGeneral) ||
                                  a.CodigoPostulante.Contains(busquedaGeneral) ||
                                  c.NroBolsa.Contains(busquedaGeneral.ToUpper()) ||
                                  c.CodigoFabBolsa.Contains(busquedaGeneral.ToUpper()) ||
                                  b.NroLoteBolsa.Contains(busquedaGeneral) ||
                                  b.NumeroLoteCandidato == busquedaGeneral ||
                                  b.NumeroLoteDonante == busquedaGeneral) &&
                                 ((b.NumeroLoteCandidato == numeroLote || numeroLote == null) ||
                                 (b.NumeroLoteDonante == numeroLote || numeroLote == null)) && 
                                 (b.FechaNumeroLoteCandidato != null) && (fecha == null || b.FechaNumeroLoteCandidato == fecha)
                                 orderby b.NumeroLoteDonante descending
                                 select new
                                 {
                                     b.EvaluacionId,
                                     b.FechaCreacion,
                                     b.FechaModificacion,
                                     b.EstadoEvaluacionId,
                                     b.ExamenClinicoId,
                                     b.ExamenComplementarioId,
                                     b.FlagActivo,
                                     b.CodigoEvaluacion,
                                     b.NumeroLoteCandidato,
                                     b.NumeroLoteDonante,
                                     b.TipoEvaluacionId,
                                     a.PostulanteId,
                                     CodigoPostulante = b.CodigoPostulante == null ? a.CodigoPostulante : b.CodigoPostulante,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     PostulanteFlagActivo = a.FlagActivo,
                                     a.FlagEliminado,
                                     b.BSAnalisisId,                                    
                                     b.FechaNumeroLoteCandidato,
                                     c.NroBolsa,
                                     c.CodigoFabBolsa,
                                     b.NroLoteBolsa,
                                     c.TamizajeApto,
                                     GrupoSanguineo = q3 == null ? "" : q3.Nombre,
                                     Factor = q4 == null ? "" : q4.Nombre,
                                 });

                    nroTotalRegistros = (from a in lista
                                         select a).Count();

                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = lista.ToList().Select(a => new Evaluacion()
                    {
                        EvaluacionId = a.EvaluacionId,
                        PostulanteId = a.PostulanteId,
                        CodigoPostulante = a.CodigoPostulante,
                        NombreCompleto = a.ApellidoPaterno.ToUpper() + " " + a.ApellidoMaterno.ToUpper() + " " + a.Nombres.ToUpper(),
                        FechaCreacion = a.FechaCreacion,                        
                        EstadoEvaluacionId = a.EstadoEvaluacionId,
                        CodigoEvaluacion = a.CodigoEvaluacion,
                        BSAnalisisId = a.BSAnalisisId,
                        NroBolsa = a.NroBolsa,
                        NroLoteBolsa = a.NroLoteBolsa,
                        CodigoFabBolsa = a.CodigoFabBolsa,
                        NumeroLoteCandidato = a.NumeroLoteCandidato,
                        NumeroLoteDonante = a.NumeroLoteDonante,
                        TamizajeApto = a.TamizajeApto,
                        FlagActivo = a.FlagActivo,
                        FlagEliminado = a.FlagEliminado,
                        NombreGrupo = a.GrupoSanguineo,
                        NombreFactor = a.Factor
                    }).ToList();                    

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarEvaluacionDonante."
                          , new object[] { null });
                }
            }
        }
        public override bool ValidarHemoAlmacenado(int evaluacionId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);

                    var lista1 = (from a in repEvaluacion.Table
                                  join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                  join c in repFraccionamiento.Table on b.BSAnalisisId equals c.BSAnalisisId
                                  join d in repHemocomponente.Table on c.HemocomponenteId equals d.HemocomponenteId
                                  join e in repAlmRegistro.Table on c.BSFraccionamientoId equals e.BSFraccionamientoId
                                  where a.EvaluacionId == evaluacionId && e.FlagActivo == true && e.FlagEliminado == false
                                  select new
                                  {
                                      e.AlmacenRegistroId
                                  });                  

                    var listaFinal = (from a in lista1.ToList()
                                      select new AlmacenRegistro()
                                      {
                                          AlmacenRegistroId = a.AlmacenRegistroId
                                      }).ToList();

                    return listaFinal.Count > 0 ? false : true;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:ValidarHemoAlmacenado."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarEvaluacionLote(int evaluacionId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> rep = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<CorrelativoLoteDonante> repC = new EfRepositorio<CorrelativoLoteDonante>(ctx);

                    var evaluacion = rep.GetById(evaluacionId);
                    var annio = evaluacion.FechaNumeroLoteCandidato.Value.Year;
                    var nroLote = Convert.ToInt32(evaluacion.NumeroLoteDonante);

                    evaluacion.BSAnalisisId = null;
                    evaluacion.NumeroLoteDonante = null;
                    evaluacion.FechaNumeroLoteCandidato = null;
                    rep.Update(evaluacion);

                    var correlativoLote = repC.Table.Where(o => o.Fecha.Year == annio && o.Valor == nroLote).FirstOrDefault();
                    if (correlativoLote != null)
                        repC.Delete(correlativoLote);

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorBSAnalisis
                          , "Error en el metodo:EliminarEvaluacionLote."
                          , new object[] { null });
                }
            }
        }
        #endregion

        public override void CargarFreaccionamientoINT(List<CSVInterface> CargaFraccionamiento)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    foreach (var item in CargaFraccionamiento)
                    {
                        object[] parameters = { item.CodDonante, item.Usuario, item.HemoId, item.Volumen };

                        ctx.Database.ExecuteSqlCommand("[sp_CargaFraccInterface] {0}, {1}, {2}, {3}", parameters);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:CargarFreaccionamientoINT."
                          , new object[] { null });
                }
            }
        }
    }
}
