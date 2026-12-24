using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class ReceptorProvider : ReceptorSvc
    {
        public override List<Receptor> ListarReceptor(string query)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    var termino = string.IsNullOrWhiteSpace(query) ? null : query.Trim().ToUpper();


                    var lista = (from a in repReceptor.Table
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       (termino == null ||
                                        (a.NroHistoriaClinica ?? "").Contains(termino) ||
                                        (a.CodigoReceptor ?? "").Contains(termino) ||
                                        (a.CodigoInterno ?? "").Contains(termino) ||
                                        (a.NroDocumento ?? "").Contains(termino) ||
                                        (a.Nombres ?? "").Contains(termino) ||
                                        (a.ApellidoPaterno ?? "").Contains(termino) ||
                                        (a.ApellidoMaterno ?? "").Contains(termino))

                                 orderby a.Nombres + a.ApellidoPaterno + a.ApellidoMaterno ascending
                                 select a).ToList();

                   

                    return lista;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ListarReceptor."
                          , new object[] { null });
                }
            }
        }
        public override List<Receptor> ListarReceptorPruebaCompatibilidad(int? receptorId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Consultorio> repConsultorio = new EfRepositorio<Consultorio>(ctx);
                    var termino = string.IsNullOrWhiteSpace(busquedaGeneral) ? null : busquedaGeneral.Trim().ToUpper();

                    var lista = (from a in repReceptor.Table
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       (receptorId == null || a.ReceptorId == receptorId) &&
                                       (termino == null ||
                                        (a.NroDocumento ?? "").Contains(termino) ||
                                        (a.CodigoReceptor ?? "").Contains(termino) ||
                                        (a.CodigoInterno ?? "").Contains(termino) ||
                                        (a.NroHistoriaClinica ?? "").Contains(termino) ||
                                        (a.Nombres ?? "").Contains(termino) ||
                                        (a.ApellidoPaterno ?? "").Contains(termino) ||
                                        (a.ApellidoMaterno ?? "").Contains(termino) ||
                                        ((a.Nombres ?? "") + " " + (a.ApellidoPaterno ?? "") + " " + (a.ApellidoMaterno ?? "")).Contains(termino) ||
                                        ((a.ApellidoPaterno ?? "") + " " + (a.ApellidoMaterno ?? "") + " " + (a.Nombres ?? "")).Contains(termino))
                                 orderby a.Nombres + a.ApellidoPaterno + a.ApellidoMaterno ascending
                                 select new
                                 {
                                     a.ReceptorId,
                                     a.GrupoId,
                                     a.FactorId,
                                     a.CodigoReceptor,
                                     a.CodigoInterno,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.NroHistoriaClinica,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     a.CreadoPor,
                                     a.FechaCreacion,
                                     a.ModificadoPor,
                                     a.FechaModificacion,
                                     a.TipoDocumentoId,
                                     a.NroDocumento,
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Receptor()
                                      {
                                          ReceptorId = a.ReceptorId,
                                          CodigoReceptor = a.CodigoReceptor,
                                          CodigoInterno = a.CodigoInterno,
                                          NroDocumento = a.NroDocumento,
                                          Nombres = a.Nombres,
                                          ApellidoPaterno = a.ApellidoPaterno,
                                          ApellidoMaterno = a.ApellidoMaterno,
                                          NroHistoriaClinica = a.NroHistoriaClinica,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          FechaCreacion = a.FechaCreacion
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ListarReceptorPruebaCompatibilidad."
                          , new object[] { null });
                }
            }
        }
        public override List<Receptor> ListarReceptor(string codigo, string codigoInterno, string nombres, string histClinica, int? idMedico, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Medico> rep2 = new EfRepositorio<Medico>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    var terminoGeneral = string.IsNullOrWhiteSpace(busquedaGeneral) ? null : busquedaGeneral.Trim().ToUpper();
                    var terminoNombres = string.IsNullOrWhiteSpace(nombres) ? null : nombres.Trim().ToUpper();
                    var terminoHistoria = string.IsNullOrWhiteSpace(histClinica) ? null : histClinica.Trim().ToUpper();
                    var terminoCodigo = string.IsNullOrWhiteSpace(codigo) ? null : codigo.Trim().ToUpper();
                    var terminoCodigoInterno = string.IsNullOrWhiteSpace(codigoInterno) ? null : codigoInterno.Trim().ToUpper();

                    var lista = (from a in rep.Table
                                 join g in repGrupo.Table on a.GrupoId equals g.GrupoId into grupos
                                 from grupo in grupos.DefaultIfEmpty()
                                 join f in repFactor.Table on a.FactorId equals f.FactorId into factores
                                 from factor in factores.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       (terminoGeneral == null ||
                                        (a.NroDocumento ?? "").Contains(terminoGeneral) ||
                                        (a.CodigoReceptor ?? "").Contains(terminoGeneral) ||
                                        (a.CodigoInterno ?? "").Contains(terminoGeneral) ||
                                        (a.NroHistoriaClinica ?? "").Contains(terminoGeneral) ||
                                        (a.Nombres ?? "").Contains(terminoGeneral) ||
                                        (a.ApellidoPaterno ?? "").Contains(terminoGeneral) ||
                                        (a.ApellidoMaterno ?? "").Contains(terminoGeneral) ||
                                        ((a.Nombres ?? "") + " " + (a.ApellidoPaterno ?? "") + " " + (a.ApellidoMaterno ?? "")).Contains(terminoGeneral) ||
                                        ((a.ApellidoPaterno ?? "") + " " + (a.ApellidoMaterno ?? "") + " " + (a.Nombres ?? "")).Contains(terminoGeneral)) &&
                                       (terminoNombres == null || ((a.Nombres ?? "") + " " + (a.ApellidoPaterno ?? "") + " " + (a.ApellidoMaterno ?? "")).Contains(terminoNombres)) &&
                                       (terminoHistoria == null || (a.NroHistoriaClinica ?? "").Contains(terminoHistoria))
                                       && (terminoCodigo == null || (a.CodigoReceptor ?? "").Contains(terminoCodigo))
                                       && (terminoCodigoInterno == null || (a.CodigoInterno ?? "").Contains(terminoCodigoInterno))
                                 orderby a.ApellidoPaterno, a.ApellidoMaterno, a.Nombres ascending
                                 select new
                                 {
                                     a.ReceptorId,
                                     a.CodigoReceptor,
                                     a.CodigoInterno,
                                     a.NroDocumento,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.Sexo,
                                     a.FechaNacimiento,
                                     a.TipoDocumentoId,
                                     a.NroHistoriaClinica,
                                     GrupoNombre = grupo == null ? "" : grupo.Nombre,
                                     FactorNombre = factor == null ? "" : factor.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Receptor()
                                      {
                                          ReceptorId = a.ReceptorId,
                                          CodigoReceptor = a.CodigoReceptor,
                                          CodigoInterno = a.CodigoInterno,
                                          NroDocumento = a.NroDocumento,
                                          Nombres = a.Nombres,
                                          ApellidoPaterno = a.ApellidoPaterno,
                                          ApellidoMaterno = a.ApellidoMaterno,
                                          Sexo = a.Sexo,
                                          FechaNacimiento = a.FechaNacimiento,
                                          TipoDocumentoId = a.TipoDocumentoId,
                                          NroHistoriaClinica = a.NroHistoriaClinica,
                                          GrupoFactor = string.IsNullOrWhiteSpace(a.GrupoNombre)
                                              ? a.FactorNombre
                                              : (string.IsNullOrWhiteSpace(a.FactorNombre) ? a.GrupoNombre : a.GrupoNombre + " " + a.FactorNombre),
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ListarReceptor."
                          , new object[] { null });
                }
            }
        }
        public override Receptor ObtenerReceptor(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<TipoDocumento> rep3 = new EfRepositorio<TipoDocumento>(ctx);
                    IRepositorio<Factor> rep4 = new EfRepositorio<Factor>(ctx);
                    IRepositorio<Grupo> rep5 = new EfRepositorio<Grupo>(ctx);

                    var lista = (from a in rep.Table
                                 join c in rep3.Table on a.TipoDocumentoId equals c.TipoDocumentoId into p0
                                 from q0 in p0.DefaultIfEmpty()
                                 where a.ReceptorId == id
                                 select new
                                 {
                                     a.ReceptorId,
                                     a.CodigoReceptor,
                                     a.CodigoInterno,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.TipoDocumentoId,
                                     a.NroDocumento,
                                     a.NroHistoriaClinica,
                                     a.FactorId,
                                     a.GrupoId,
                                     a.Sexo,
                                     a.FlagActivo,
                                     a.FlagEliminado
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Receptor()
                                      {
                                          ReceptorId = a.ReceptorId,
                                          CodigoReceptor = a.CodigoReceptor,
                                          CodigoInterno = a.CodigoInterno,
                                          Nombres = a.Nombres,
                                          ApellidoPaterno = a.ApellidoPaterno,
                                          ApellidoMaterno = a.ApellidoMaterno,
                                          FechaNacimiento = a.FechaNacimiento,
                                          TipoDocumentoId = a.TipoDocumentoId,
                                          NroDocumento = a.NroDocumento,
                                          NroHistoriaClinica = a.NroHistoriaClinica,
                                          FactorId = a.FactorId,
                                          GrupoId = a.GrupoId,
                                          Sexo = a.Sexo,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ObtenerReceptor."
                          , new object[] { null });
                }
            }
        }
        public override Receptor ObtenerReceptorHospital()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<TipoDocumento> rep3 = new EfRepositorio<TipoDocumento>(ctx);
                    IRepositorio<Factor> rep4 = new EfRepositorio<Factor>(ctx);
                    IRepositorio<Grupo> rep5 = new EfRepositorio<Grupo>(ctx);

                    var id = Util.Get<int>("Codigo.Receptor.Hosp");

                    var lista = (from a in rep.Table
                                 where a.ReceptorId == id
                                 select new
                                 {
                                     a.ReceptorId,
                                     a.CodigoReceptor,
                                     a.CodigoInterno,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.TipoDocumentoId,
                                     a.NroDocumento,
                                     a.NroHistoriaClinica,
                                     a.FactorId,
                                     a.GrupoId
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Receptor()
                                      {
                                          ReceptorId = a.ReceptorId,
                                          CodigoReceptor = a.CodigoReceptor,
                                          CodigoInterno = a.CodigoInterno,
                                          Nombres = a.Nombres,
                                          ApellidoPaterno = a.ApellidoPaterno,
                                          ApellidoMaterno = a.ApellidoMaterno,
                                          FechaNacimiento = a.FechaNacimiento,
                                          TipoDocumentoId = a.TipoDocumentoId,
                                          NroDocumento = a.NroDocumento,
                                          NroHistoriaClinica = a.NroHistoriaClinica,
                                          FactorId = a.FactorId,
                                          GrupoId = a.GrupoId
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ObtenerReceptorHospital."
                          , new object[] { null });
                }
            }
        }
        public override Receptor ObtenerReceptorSalida(string nroBolsaHemo)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<ReceptorMovimiento> rep1 = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<AlmacenMovimiento> rep2 = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<AlmacenRegistro> rep3 = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<BSFraccionamiento> rep4 = new EfRepositorio<BSFraccionamiento>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep1.Table on a.ReceptorId equals b.ReceptorId
                                 join c in rep2.Table on b.AlmacenMovimientoId equals c.AlmacenMovimientoId
                                 join d in rep3.Table on c.AlmacenRegistroId equals d.AlmacenRegistroId
                                 join e in rep4.Table on new { d.BSFraccionamientoId, BSAnalisisId = (int)d.BSAnalisisId } equals new { e.BSFraccionamientoId, e.BSAnalisisId }
                                 where e.NroBolsaHemo == nroBolsaHemo && c.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida &&
                                       (b.Devuelto == false || b.Devuelto == null)
                                 select new
                                 {
                                     a.ReceptorId,
                                     a.CodigoReceptor,
                                     a.CodigoInterno,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.FechaNacimiento,
                                     a.TipoDocumentoId,
                                     a.NroDocumento,
                                     a.NroHistoriaClinica,
                                     a.FactorId,
                                     a.GrupoId
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Receptor()
                                      {
                                          ReceptorId = a.ReceptorId,
                                          CodigoReceptor = a.CodigoReceptor,
                                          CodigoInterno = a.CodigoInterno,
                                          Nombres = a.Nombres,
                                          ApellidoPaterno = a.ApellidoPaterno,
                                          ApellidoMaterno = a.ApellidoMaterno,
                                          FechaNacimiento = a.FechaNacimiento,
                                          TipoDocumentoId = a.TipoDocumentoId,
                                          NroDocumento = a.NroDocumento,
                                          NroHistoriaClinica = a.NroHistoriaClinica,
                                          FactorId = a.FactorId,
                                          GrupoId = a.GrupoId
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ObtenerReceptorSalida."
                          , new object[] { null });
                }
            }
        }
        public override Receptor ObtenerReceptorInstitucion(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);

                    var lista = (from a in rep.Table
                                 where a.InstitucionId == id
                                 select new
                                 {
                                     a.ReceptorId,
                                     a.Nombres,
                                     a.FlagActivo,
                                     a.FlagEliminado
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Receptor()
                                      {
                                          ReceptorId = a.ReceptorId,
                                          Nombres = a.Nombres,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ObtenerReceptorInstitucion."
                          , new object[] { null });
                }
            }
        }
        public override Receptor ValidarReceptor(int? tipoDocumento, string numeroDocumento)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);
                    //IRepositorio<TipoDocumento> rep3 = new EfRepositorio<TipoDocumento>(ctx);
                    //IRepositorio<Factor> rep4 = new EfRepositorio<Factor>(ctx);
                    //IRepositorio<Grupo> rep5 = new EfRepositorio<Grupo>(ctx);

                    var receptor = (from a in rep.Table
                                 where //a.TipoDocumentoId == tipoDocumento &&
                                 a.NroDocumento==numeroDocumento && a.FlagActivo == true
                                 select a).FirstOrDefault();
                    return receptor;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ValidarReceptor."
                          , new object[] { null });
                }
            }
        }
        public override ReceptorConsultorio ObtenerReceptorConsultorio(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<ReceptorConsultorio> rep = new EfRepositorio<ReceptorConsultorio>(ctx);
                    IRepositorio<Factor> rep4 = new EfRepositorio<Factor>(ctx);
                    IRepositorio<Grupo> rep5 = new EfRepositorio<Grupo>(ctx);

                    var lista = (from a in rep.Table
                                 where a.ReceptorConsultorioId == id
                                 select new
                                 {
                                     a.ReceptorConsultorioId,
                                     a.ReceptorId,
                                     a.ProcedenciaId,
                                     a.MedicoId,
                                     a.FechaConsulta,
                                     a.ConsultorioId,
                                     a.Diagnostico,
                                     a.Donante,
                                     a.Unidad,
                                     a.NroCama,
                                     a.FlagActivo,
                                     a.FlagEliminado
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new ReceptorConsultorio()
                                      {
                                          ReceptorConsultorioId = a.ReceptorConsultorioId,
                                          ReceptorId = a.ReceptorId,
                                          MedicoId = a.MedicoId,
                                          ConsultorioId = a.ConsultorioId,
                                          ProcedenciaId = a.ProcedenciaId,
                                          Diagnostico = a.Diagnostico,
                                          Donante = a.Donante,
                                          FechaConsulta = a.FechaConsulta,
                                          Unidad = a.Unidad,
                                          NroCama = a.NroCama,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ObtenerReceptorConsultorio."
                          , new object[] { null });
                }
            }
        }
        public override List<ReceptorConsultorio> ListarConsultaInterna(int id, int page, int rows, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<ReceptorConsultorio> rep = new EfRepositorio<ReceptorConsultorio>(ctx);
                    IRepositorio<Medico> rep1 = new EfRepositorio<Medico>(ctx);
                    IRepositorio<Consultorio> rep2 = new EfRepositorio<Consultorio>(ctx);
                    IRepositorio<Procedencia> rep3 = new EfRepositorio<Procedencia>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep1.Table on a.MedicoId equals b.MedicoId into p0
                                 from q0 in p0.DefaultIfEmpty()
                                 join c in rep2.Table on a.ConsultorioId equals c.ConsultorioId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join d in rep3.Table on a.ProcedenciaId equals d.ProcedenciaId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       a.ReceptorId == id                                       
                                 orderby a.FechaCreacion ascending
                                 select new
                                 {
                                     a.ReceptorConsultorioId,
                                     a.ReceptorId,
                                     a.FechaConsulta,
                                     a.NroCama,
                                     MedicoId = q0 == null ? 0 : q0.MedicoId,
                                     NombreMedico = q0 == null ? null : q0.Nombres,
                                     ApePatMedico = q0 == null ? null : q0.ApellidoPaterno,
                                     ApeMatMedico = q0 == null ? null : q0.ApellidoMaterno,
                                     ConsultorioId = q1 == null ? 0 : q1.ConsultorioId,
                                     NombreConsultorio = q1 == null ? null : q1.Nombre,
                                     ProcedenciaId = q2 == null ? 0 : q2.ProcedenciaId,
                                     NombreProcedencia = q2 == null ? null : q2.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new ReceptorConsultorio()
                                      {
                                          ReceptorConsultorioId = a.ReceptorConsultorioId,
                                          ReceptorId = a.ReceptorId,
                                          NroCama = a.NroCama,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          FechaConsulta = a.FechaConsulta,
                                          Medico = new Medico()
                                          {
                                              MedicoId = a.MedicoId,
                                              Nombres = a.ApePatMedico + " " + a.ApeMatMedico + ", " + a.NombreMedico
                                          },
                                          Consultorio = new Consultorio()
                                          {
                                              ConsultorioId = a.ConsultorioId,
                                              Nombre = a.NombreConsultorio
                                          },
                                          Procedencia = new Procedencia()
                                          {
                                              ProcedenciaId = a.ProcedenciaId,
                                              Nombre = a.NombreProcedencia
                                          }
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ListarConsultaInterna."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarReceptor(Receptor Receptor)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    var recepId = 0;
                    var creadP = "";
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);

                    if (Receptor.ReceptorId == 0)
                    {
                        rep.Insert(Receptor);
                        recepId = Receptor.ReceptorId;
                        creadP = Receptor.CreadoPor;
                    }
                    else
                    {
                        var Receptor2 = rep.GetById(Receptor.ReceptorId);
                        Receptor2.Nombres = Receptor.Nombres;
                        Receptor2.ApellidoPaterno = Receptor.ApellidoPaterno;
                        Receptor2.ApellidoMaterno = Receptor.ApellidoMaterno;
                        Receptor2.FechaNacimiento = Receptor.FechaNacimiento;
                        Receptor2.TipoDocumentoId = Receptor.TipoDocumentoId;
                        Receptor2.NroDocumento = Receptor.NroDocumento;
                        Receptor2.FactorId = Receptor.FactorId;
                        Receptor2.Sexo = Receptor.Sexo;
                        Receptor2.GrupoId = Receptor.GrupoId;
                        Receptor2.NroHistoriaClinica = Receptor.NroHistoriaClinica;
                        Receptor2.CodigoInterno = Receptor.CodigoInterno;
                        Receptor2.FechaModificacion = Receptor.FechaModificacion;
                        Receptor2.ModificadoPor = Receptor.ModificadoPor;
                        Receptor2.FechaNacimiento = Receptor.FechaNacimiento;
                        rep.Update(Receptor2);
                        recepId = Receptor.ReceptorId;
                        creadP = Receptor.ModificadoPor;
                    }

                    var drc = Receptor.ReceptorConsultorio;
                    if (drc != null){

                        IRepositorio<ReceptorConsultorio> repC = new EfRepositorio<ReceptorConsultorio>(ctx);

                        drc.CreadoPor = creadP;
                        drc.FlagActivo = true;
                        drc.FlagEliminado = false;
                        drc.FechaCreacion = DateTime.Now;
                        drc.ReceptorId = recepId;

                        if (drc.FechaConsPend == null)
                            drc.FechaConsulta = DateTime.Now;
                        else
                            drc.FechaConsulta = drc.FechaConsPend.Value;

                        repC.Insert(drc);

                        var receptor = rep.GetById(recepId);
                        receptor.ReceptorConsultorioId = drc.ReceptorConsultorioId;
                        rep.Update(receptor);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:RegistrarReceptor."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarReceptorConsultorio(ReceptorConsultorio receptorConsultorio)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> repRecep = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<ReceptorConsultorio> rep = new EfRepositorio<ReceptorConsultorio>(ctx);

                    if (receptorConsultorio.ReceptorConsultorioId == 0)
                    {
                        if (receptorConsultorio.FechaConsPend == null)
                            receptorConsultorio.FechaConsulta = DateTime.Now;
                        else
                            receptorConsultorio.FechaConsulta = receptorConsultorio.FechaConsPend.Value;

                        rep.Insert(receptorConsultorio);

                        var receptor = repRecep.GetById(receptorConsultorio.ReceptorId);
                        receptor.ReceptorConsultorioId = receptorConsultorio.ReceptorConsultorioId;
                        repRecep.Update(receptor);

                    }
                    else
                    {
                        var ReceptorConsultorio2 = rep.GetById(receptorConsultorio.ReceptorConsultorioId);
                        ReceptorConsultorio2.MedicoId = receptorConsultorio.MedicoId;
                        ReceptorConsultorio2.ConsultorioId = receptorConsultorio.ConsultorioId;
                        ReceptorConsultorio2.ProcedenciaId = receptorConsultorio.ProcedenciaId;
                        ReceptorConsultorio2.Diagnostico = receptorConsultorio.Diagnostico;
                        ReceptorConsultorio2.Donante = receptorConsultorio.Donante;
                        ReceptorConsultorio2.Unidad = receptorConsultorio.Unidad;
                        ReceptorConsultorio2.NroCama = receptorConsultorio.NroCama;
                        if (receptorConsultorio.FechaConsPend != null)
                            ReceptorConsultorio2.FechaConsulta = receptorConsultorio.FechaConsPend.Value;
                        ReceptorConsultorio2.ModificadoPor = receptorConsultorio.ModificadoPor;
                        ReceptorConsultorio2.FechaModificacion = receptorConsultorio.FechaModificacion;
                        rep.Update(ReceptorConsultorio2);
                    }
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:RegistrarReceptorConsultorio."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarReceptor(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);

                    var obj = rep.GetById(id);
                    obj.FlagActivo = false;
                    obj.FlagEliminado = true;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    ctx.SaveChanges();
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:EliminarReceptor."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoReceptor(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);

                    var obj = rep.GetById(id);

                    obj.FlagActivo = estado;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:CambiarEstadoReceptor."
                          , new object[] { null });
                }

            }
        }
        public override bool ValidarCodigoReceptor(string codigo, int idReceptor)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);

                    var flg = (from a in rep.Table
                               where a.CodigoReceptor == codigo
                                && (a.FlagEliminado == false)
                               && (a.ReceptorId != idReceptor || idReceptor == 0)
                               select a).Count() != 0;

                    return flg;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ValidarCodigoReceptor."
                          , new object[] { null });
                }
            }
        }
        public override List<Receptor> FiltrarReceptor(string query)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Receptor> rep = new EfRepositorio<Receptor>(ctx);
                    var termino = string.IsNullOrWhiteSpace(query) ? string.Empty : query.Trim().ToUpper();

                    if (termino.Length < 3)
                    {
                        return new List<Receptor>();
                    }

                    var lista = (from a in rep.Table
                                 where ((a.NroDocumento ?? "").Contains(termino) ||
                                 (a.NroHistoriaClinica ?? "").Contains(termino) ||
                                 (a.CodigoInterno ?? "").Contains(termino) ||
                                 (a.CodigoReceptor ?? "").Contains(termino) ||
                                 (a.ApellidoMaterno ?? "").Contains(termino) ||
                                 (a.ApellidoPaterno ?? "").Contains(termino) ||
                                 (a.Nombres ?? "").Contains(termino)) && a.FlagActivo == true && a.FlagEliminado == false
                                 orderby (a.ApellidoPaterno + a.ApellidoMaterno + a.Nombres) ascending
                                 select new
                                 {
                                     a.ReceptorId,
                                     a.CodigoReceptor,
                                     a.CodigoInterno,
                                     a.NroDocumento,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.NroHistoriaClinica,
                                     a.Sexo,
                                     a.FechaNacimiento,
                                     a.FlagActivo,
                                     a.FlagEliminado
                                 }).Take(12).ToList();

                    var listaFinal = (from a in lista.ToList()
                                      select new Receptor()
                                      {
                                          ReceptorId = a.ReceptorId,
                                          CodigoReceptor = a.CodigoReceptor,
                                          CodigoInterno = a.CodigoInterno,
                                          NroDocumento = a.NroDocumento,
                                          Nombres = a.Nombres,
                                          ApellidoPaterno = a.ApellidoPaterno,
                                          ApellidoMaterno = a.ApellidoMaterno,
                                          Sexo = a.Sexo,
                                          FechaNacimiento = a.FechaNacimiento,
                                          NroHistoriaClinica = a.NroHistoriaClinica == null ? "-" : a.NroHistoriaClinica,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:FiltrarReceptor."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarReceptorMovimiento(ReceptorMovimiento receptorMovimiento)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<ReceptorMovimiento> rep = new EfRepositorio<ReceptorMovimiento>(ctx);

                    rep.Insert(receptorMovimiento);

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:RegistrarReceptorMovimiento."
                          , new object[] { null });
                }
            }
        }
        public override void DevolucionReceptorMovimiento(int receptorId, int almacenRegId, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {                   

                    IRepositorio<ReceptorMovimiento> repRecepMovimiento = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<AlmacenMovimiento> repAlmMovimiento = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);

                    var dato = (from a in repRecepMovimiento.Table
                                 join b in repAlmMovimiento.Table on a.AlmacenMovimientoId equals b.AlmacenMovimientoId
                                 join c in repAlmRegistro.Table on b.AlmacenRegistroId equals c.AlmacenRegistroId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       (a.Devuelto == null || a.Devuelto == false) &&
                                       c.FlagActivo == true &&
                                       c.FlagEliminado == false &&
                                       b.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida &&                                       
                                       a.ReceptorId == receptorId &&
                                       c.AlmacenRegistroId == almacenRegId
                                    orderby a.FechaCreacion ascending
                                 select new
                                 {
                                     a.ReceptorMovimientoId,
                                 }).FirstOrDefault();

                    if (dato != null)
                    {
                        var recepMov = repRecepMovimiento.GetById(dato.ReceptorMovimientoId);
                        recepMov.Devuelto = true;
                        recepMov.ModificadoPor = usuario;
                        recepMov.FechaModificacion = DateTime.Now;
                        repRecepMovimiento.Update(recepMov);
                    }

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:DevolucionReceptorMovimiento."
                          , new object[] { null });
                }
            }
        }
        public override List<ReceptorMovimiento> ListarHistoricoSalida(int id, int page, int rows, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<ReceptorMovimiento> repReceptorMov = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<AlmacenMovimiento> repAlmacenMov = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmacenReg = new EfRepositorio<AlmacenRegistro>(ctx);                    
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<ExamenComplementario> repExamenComplementario = new EfRepositorio<ExamenComplementario>(ctx);

                    var lista = (from a in repReceptorMov.Table
                                 join b in repAlmacenMov.Table on a.AlmacenMovimientoId equals b.AlmacenMovimientoId
                                 join c in repAlmacenReg.Table on b.AlmacenRegistroId equals c.AlmacenRegistroId
                                 // La salida debe conservar el vínculo exacto de la unidad almacenada.
                                 // BSAnalisis puede agrupar más de una evaluación, mientras que
                                 // AlmacenRegistro.EvaluacionId identifica al donante real de esta unidad.
                                 join d in repFraccionamiento.Table on c.BSFraccionamientoId equals d.BSFraccionamientoId
                                 join e in repAnalisis.Table on c.BSAnalisisId equals e.BSAnalisisId
                                 join f in repHemocomponente.Table on d.HemocomponenteId equals f.HemocomponenteId
                                 join g in repEvaluacion.Table on c.EvaluacionId equals g.EvaluacionId
                                 join h in repPostulante.Table on g.PostulanteId equals h.PostulanteId
                                 join i in repGrupo.Table on h.GrupoId equals i.GrupoId into grupoPostulante
                                 from grupo in grupoPostulante.DefaultIfEmpty()
                                 join j in repFactor.Table on h.FactorId equals j.FactorId into factorPostulante
                                 from factor in factorPostulante.DefaultIfEmpty()
                                 join k in repTipoDonacion.Table on g.TipoDonacionId equals k.TipoDonacionId into tipoDonacionPostulante
                                 from tipoDonacion in tipoDonacionPostulante.DefaultIfEmpty()
                                 join examenComplementarioPostulante in repExamenComplementario.Table on g.ExamenComplementarioId equals examenComplementarioPostulante.ExamenComplementarioId into examenesComplementarios
                                 from examenComplementario in examenesComplementarios.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       d.FlagActivo == true &&
                                       d.FlagEliminado == false &&
                                       (a.Devuelto == null || a.Devuelto == false) &&
                                       a.ReceptorId == id &&
                                       b.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida &&
                                       d.BSAnalisisId == c.BSAnalisisId
                                 orderby a.FechaCreacion ascending
                                 select new
                                 {
                                     a.ReceptorMovimientoId,
                                     b.FechaMovimiento,
                                     //e.NroLote,
                                     g.NumeroLoteDonante,
                                     e.NroBolsa,
                                     HemoComponente = f.Nombre,
                                     b.Cantidad,
                                     g.EvaluacionId,
                                     g.CodigoEvaluacion,
                                     g.PostulanteId,
                                     h.Nombres,
                                     h.ApellidoPaterno,
                                     h.ApellidoMaterno,
                                     h.NumeroDocumento,
                                     h.Sexo,
                                     FechaEvaluacion = g.FechaCreacion,
                                     g.EstadoEvaluacionId,
                                     GrupoPostulante = grupo == null ? "" : grupo.Nombre,
                                     FactorPostulante = factor == null ? "" : factor.Nombre,
                                     TipoDonacionPostulante = tipoDonacion == null ? "" : tipoDonacion.Nombre,
                                     FenotipoRH = examenComplementario == null ? "" : examenComplementario.FenotipoRh,
                                     a.FlagActivo,
                                     a.FlagEliminado
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new ReceptorMovimiento()
                                      {
                                          ReceptorMovimientoId = a.ReceptorMovimientoId,
                                          FechaMovimiento = a.FechaMovimiento.HasValue ? a.FechaMovimiento.Value.ToString("dd/MM/yyyy") : string.Empty,
                                          NroLote = "Lote " + a.NumeroLoteDonante,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          HemoComponente = a.HemoComponente,
                                          Cantidad = a.Cantidad,
                                          EvaluacionId = a.EvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          PostulanteId = a.PostulanteId,
                                          NombrePostulante = string.Format("{0} {1} {2}", a.Nombres, a.ApellidoPaterno, a.ApellidoMaterno).ToUpper(),
                                          DocumentoPostulante = a.NumeroDocumento,
                                          SexoPostulante = a.Sexo == "M" ? "Masculino" : (a.Sexo == "F" ? "Femenino" : "No registrado"),
                                          FechaEvaluacionPostulante = a.FechaEvaluacion.ToString("dd/MM/yyyy"),
                                          EstadoEvaluacionPostulante = a.EstadoEvaluacionId.HasValue ? Util.GetEnumDescription((EstadoEvaluacion)a.EstadoEvaluacionId.Value) : "Pendiente",
                                          TipoDonacionPostulante = String.IsNullOrWhiteSpace(a.TipoDonacionPostulante) ? "No registrado" : a.TipoDonacionPostulante,
                                          GrupoPostulante = String.Concat(a.GrupoPostulante ?? "", " ", a.FactorPostulante == "POSITIVO" ? "+" : (a.FactorPostulante == "NEGATIVO" ? "-" : a.FactorPostulante ?? "")).Trim(),
                                          FenotipoRH = a.FenotipoRH
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ListarHistoricoSalida."
                          , new object[] { null });
                }
            }
        }
        public override List<ReceptorMovimiento> ListarHistoricoDevolucion(int id, int page, int rows, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);                    
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Grupo> repGrupo = new EfRepositorio<Grupo>(ctx);
                    IRepositorio<Factor> repFactor = new EfRepositorio<Factor>(ctx);
                    IRepositorio<TipoDonacion> repTipoDonacion = new EfRepositorio<TipoDonacion>(ctx);
                    IRepositorio<ExamenComplementario> repExamenComplementario = new EfRepositorio<ExamenComplementario>(ctx);

                    var lista = (from a in repEvaluacion.Table
                                 join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                 join c in repPostulante.Table on a.PostulanteId equals c.PostulanteId                             
                                 join d in repGrupo.Table on c.GrupoId equals d.GrupoId into grupoPostulante
                                 from grupo in grupoPostulante.DefaultIfEmpty()
                                 join e in repFactor.Table on c.FactorId equals e.FactorId into factorPostulante
                                 from factor in factorPostulante.DefaultIfEmpty()
                                 join f in repTipoDonacion.Table on a.TipoDonacionId equals f.TipoDonacionId into tipoDonacionPostulante
                                 from tipoDonacion in tipoDonacionPostulante.DefaultIfEmpty()
                                 join examenComplementarioPostulante in repExamenComplementario.Table on a.ExamenComplementarioId equals examenComplementarioPostulante.ExamenComplementarioId into examenesComplementarios
                                 from examenComplementario in examenesComplementarios.DefaultIfEmpty()
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       c.FlagActivo == true &&
                                       c.FlagEliminado == false &&
                                       a.ReceptorId == id &&
                                       b.FechaExtraccion != null
                                 orderby b.FechaCreacion ascending
                                 select new
                                 {
                                     a.EvaluacionId,
                                     a.CodigoEvaluacion,
                                     b.FechaExtraccion,
                                     //b.NroLote,
                                     a.NumeroLoteDonante,
                                     b.NroBolsa,
                                     a.PostulanteId,
                                     c.Nombres,
                                     c.ApellidoPaterno,
                                     c.ApellidoMaterno,
                                     c.NumeroDocumento,
                                     c.Sexo,
                                     FechaEvaluacion = a.FechaCreacion,
                                     a.EstadoEvaluacionId,
                                     GrupoPostulante = grupo == null ? "" : grupo.Nombre,
                                     FactorPostulante = factor == null ? "" : factor.Nombre,
                                     TipoDonacionPostulante = tipoDonacion == null ? "" : tipoDonacion.Nombre,
                                     FenotipoRH = examenComplementario == null ? "" : examenComplementario.FenotipoRh,
                                     b.TamizajeApto
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new ReceptorMovimiento()
                                      {
                                          ReceptorMovimientoId = a.EvaluacionId,
                                          EvaluacionId = a.EvaluacionId,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          FechaMovimiento = a.FechaExtraccion == null ? "" : a.FechaExtraccion.Value.ToString("dd/MM/yyyy"),
                                          NroLote = "Lote " + a.NumeroLoteDonante,
                                          NroBolsa = a.NroBolsa,
                                          NombrePostulante = string.Format("{0} {1} {2}", a.Nombres, a.ApellidoPaterno, a.ApellidoMaterno).ToUpper(),
                                          TamizajeAptoStr = a.TamizajeApto.HasValue ? (a.TamizajeApto.Value == true ? "APTO" : "NO APTO") : "NO APTO",
                                          PostulanteId = a.PostulanteId,
                                          DocumentoPostulante = a.NumeroDocumento,
                                          SexoPostulante = a.Sexo == "M" ? "Masculino" : (a.Sexo == "F" ? "Femenino" : "No registrado"),
                                          FechaEvaluacionPostulante = a.FechaEvaluacion.ToString("dd/MM/yyyy"),
                                          EstadoEvaluacionPostulante = a.EstadoEvaluacionId.HasValue ? Util.GetEnumDescription((EstadoEvaluacion)a.EstadoEvaluacionId.Value) : "Pendiente",
                                          TipoDonacionPostulante = String.IsNullOrWhiteSpace(a.TipoDonacionPostulante) ? "No registrado" : a.TipoDonacionPostulante,
                                          GrupoPostulante = String.Concat(a.GrupoPostulante ?? "", " ", a.FactorPostulante == "POSITIVO" ? "+" : (a.FactorPostulante == "NEGATIVO" ? "-" : a.FactorPostulante ?? "")).Trim(),
                                          FenotipoRH = a.FenotipoRH
                                      }).ToList();

                    

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ListarHistoricoDevolucion."
                          , new object[] { null });
                }
            }
        }
        public override List<ReceptorMovimiento> ListarRepSalidaReceptor(int? anio, int? mes, int? receptorId, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<ReceptorMovimiento> repRecepMovimiento = new EfRepositorio<ReceptorMovimiento>(ctx);
                    IRepositorio<AlmacenMovimiento> repAlmMovimiento = new EfRepositorio<AlmacenMovimiento>(ctx);
                    IRepositorio<AlmacenRegistro> repAlmRegistro = new EfRepositorio<AlmacenRegistro>(ctx);
                    IRepositorio<BSFraccionamiento> repFraccionamiento = new EfRepositorio<BSFraccionamiento>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Hemocomponente> repHemocomponente = new EfRepositorio<Hemocomponente>(ctx);
                    IRepositorio<Correlativo> repCorrelativo = new EfRepositorio<Correlativo>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);

                    var lista = (from a in repRecepMovimiento.Table
                                 join b in repAlmMovimiento.Table on a.AlmacenMovimientoId equals b.AlmacenMovimientoId
                                 join c in repAlmRegistro.Table on b.AlmacenRegistroId equals c.AlmacenRegistroId
                                 join d in repFraccionamiento.Table on c.BSAnalisisId equals d.BSAnalisisId
                                 join e in repAnalisis.Table on d.BSAnalisisId equals e.BSAnalisisId
                                 join f in repHemocomponente.Table on d.HemocomponenteId equals f.HemocomponenteId
                                 join g in repCorrelativo.Table on f.CorrelativoId equals g.CorrelativoId
                                 join h in repReceptor.Table on a.ReceptorId equals h.ReceptorId
                                 join i in repEvaluacion.Table on e.BSAnalisisId equals i.BSAnalisisId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       d.FlagActivo == true &&
                                       d.FlagEliminado == false &&
                                       b.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida &&
                                       d.BSFraccionamientoId == c.BSFraccionamientoId &&
                                       (receptorId == null || a.ReceptorId == receptorId) &&
                                       (anio == null || b.FechaMovimiento.Value.Year == anio) &&
                                       (mes == null || b.FechaMovimiento.Value.Month == mes)
                                 orderby a.FechaCreacion ascending
                                 select new
                                 {
                                     a.ReceptorId,
                                     h.CodigoInterno,
                                     h.CodigoReceptor,
                                     h.Nombres,
                                     h.ApellidoPaterno,
                                     h.ApellidoMaterno,
                                     b.FechaMovimiento,
                                     //e.NroLote,
                                     i.NumeroLoteDonante,
                                     e.NroBolsa,
                                     NroBolsaHemo = d.NroBolsaHemo,
                                     f.Nombre,
                                     f.Abreviatura,
                                     f.Vigencia,
                                     b.Cantidad,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     g.CorrelativoId,
                                     g.Prefijo,
                                     g.Ceros,
                                     g.Valor,
                                     Consultorio = (from x in ctx.Set<ReceptorConsultorio>()
                                                    join z in ctx.Set<Consultorio>() on x.ConsultorioId equals z.ConsultorioId
                                                    where x.ReceptorId == a.ReceptorId
                                                    select z).FirstOrDefault()==null ? "" :
                                                    (from x in ctx.Set<ReceptorConsultorio>()
                                                     join z in ctx.Set<Consultorio>() on x.ConsultorioId equals z.ConsultorioId
                                                     where x.ReceptorId == a.ReceptorId
                                                     orderby x.ReceptorConsultorioId descending
                                                     select z).FirstOrDefault().Nombre
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new ReceptorMovimiento()
                                      {
                                          FechaMovimiento = a.FechaMovimiento.HasValue ? a.FechaMovimiento.Value.ToString("dd/MM/yyyy") : string.Empty,
                                          NroLote = a.NumeroLoteDonante,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          HemoComponente = a.Nombre,
                                          Cantidad = a.Cantidad,
                                          NroBolsaHemo = a.NroBolsaHemo,
                                          Consultorio = a.Consultorio,
                                          Hemocomponente = new Hemocomponente()
                                          {
                                              Nombre = a.Nombre,
                                              Abreviatura = a.Abreviatura,
                                              Vigencia = a.Vigencia,
                                              Correlativo = new Correlativo()
                                              {
                                                  CorrelativoId = a.CorrelativoId,
                                                  Prefijo = a.Prefijo,
                                                  Ceros = a.Ceros,
                                                  Valor = a.Valor
                                              }
                                          },
                                          Receptor = new Receptor()
                                          {
                                              ReceptorId = (int)a.ReceptorId,
                                              CodigoReceptor = a.CodigoReceptor,
                                              CodigoInterno = a.CodigoInterno,
                                              Nombres = a.Nombres,
                                              ApellidoPaterno = a.ApellidoPaterno,
                                              ApellidoMaterno = a.ApellidoMaterno
                                          }
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ListarRepSalidaReceptor."
                          , new object[] { null });
                }
            }
        }
        public override List<ReceptorMovimiento> ListarRepDevolucionReceptor(int? anio, int? mes, int? receptorId, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);

                    var lista = (from a in repEvaluacion.Table
                                 join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId
                                 join c in repPostulante.Table on a.PostulanteId equals c.PostulanteId
                                 join d in repReceptor.Table on a.ReceptorId equals d.ReceptorId
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       c.FlagActivo == true &&
                                       c.FlagEliminado == false &&
                                       b.Almacenado == true &&
                                       (receptorId == null || a.ReceptorId == receptorId) &&
                                       (anio == null || b.FechaAlmacenado.Value.Year == anio) &&
                                       (mes == null || b.FechaAlmacenado.Value.Month == mes)
                                 orderby b.FechaCreacion ascending
                                 select new
                                 {
                                     a.ReceptorId,
                                     b.FechaAlmacenado,
                                     //b.NroLote,
                                     a.NumeroLoteDonante,
                                     a.NumeroLoteCandidato,
                                     b.NroBolsa,
                                     NombrePost = c.Nombres,
                                     ApePatPost = c.ApellidoPaterno,
                                     ApeMatPost = c.ApellidoMaterno,
                                     d.CodigoInterno,
                                     d.CodigoReceptor,
                                     NombreRecep = d.Nombres,
                                     ApePatRecep = d.ApellidoPaterno,
                                     ApeMatRecep = d.ApellidoMaterno

                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new ReceptorMovimiento()
                                      {
                                          FechaMovimiento = a.FechaAlmacenado.HasValue ? a.FechaAlmacenado.Value.ToString("dd/MM/yyyy") : string.Empty,
                                          NroLote = a.NumeroLoteDonante,
                                          NroBolsa = a.NroBolsa,
                                          NombrePostulante = string.Format("{0} {1} {2}", a.NombrePost, a.ApePatPost, a.ApeMatPost).ToUpper(),
                                          Receptor = new Receptor()
                                          {
                                              ReceptorId = (int)a.ReceptorId,
                                              CodigoReceptor = a.CodigoReceptor,
                                              CodigoInterno = a.CodigoInterno,
                                              Nombres = a.NombreRecep,
                                              ApellidoPaterno = a.ApePatRecep,
                                              ApellidoMaterno = a.ApeMatRecep
                                          }
                                      }).ToList();



                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:ListarRepDevolucionReceptor."
                          , new object[] { null });
                }
            }
        }
        public override List<Evaluacion> ListarDonantes(int id, int page, int rows, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Evaluacion> repEvaluacion = new EfRepositorio<Evaluacion>(ctx);
                    IRepositorio<BSAnalisis> repAnalisis = new EfRepositorio<BSAnalisis>(ctx);
                    IRepositorio<Receptor> repReceptor = new EfRepositorio<Receptor>(ctx);
                    IRepositorio<Postulante> repPostulante = new EfRepositorio<Postulante>(ctx);


                    var lista = (from a in repEvaluacion.Table
                                 join b in repAnalisis.Table on a.BSAnalisisId equals b.BSAnalisisId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join c in repReceptor.Table on a.ReceptorId equals c.ReceptorId into p2
                                 from q2 in p2.DefaultIfEmpty()
                                 join d in repPostulante.Table on a.PostulanteId equals d.PostulanteId into p3
                                 from q3 in p3.DefaultIfEmpty()
                                 orderby a.FechaCreacion descending
                                 where a.FlagActivo == true &&
                                       a.FlagEliminado == false &&
                                       a.ReceptorId == id
                                 orderby a.FechaCreacion descending
                                 select new
                                 {
                                     a.EvaluacionId,
                                     a.CodigoEvaluacion,
                                     a.NumeroLoteDonante,
                                     a.NumeroLoteCandidato,
                                     a.PostulanteId,
                                     a.ReceptorId,
                                     a.EstadoEvaluacionId,
                                     a.FechaCreacion,
                                     q1.TamizajeApto,
                                     q1.FechaExtraccion,
                                     q3.Nombres,
                                     q3.ApellidoPaterno,
                                     q3.ApellidoMaterno,
                                     q3.NumeroDocumento
                                 });

                    nroTotalRegistros = lista.Count();
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new Evaluacion()
                                      {
                                          EvaluacionId = a.EvaluacionId,
                                          NumeroLoteCandidato = a.NumeroLoteCandidato,
                                          NumeroLoteDonante = a.NumeroLoteDonante,
                                          TamizajeApto = a.TamizajeApto,
                                          EstadoEvaluacionId = a.EstadoEvaluacionId,
                                          FechaCreacion = a.FechaCreacion,
                                          CodigoEvaluacion = a.CodigoEvaluacion,
                                          BSAnalisis = new BSAnalisis { FechaExtraccion = a.FechaExtraccion },
                                          Postulante = new Postulante
                                          {
                                              Nombres = a.Nombres,
                                              ApellidoPaterno = a.ApellidoPaterno,
                                              ApellidoMaterno = a.ApellidoMaterno,
                                              NumeroDocumento = a.NumeroDocumento
                                          }
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:ListarHistoricoDonacion."
                          , new object[] { null });
                }
            }
        }

        public override void CambioReceptor(int receptorId, string newReceptor)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                   
                    object[] parameters = { receptorId, newReceptor };

                    ctx.Database.ExecuteSqlCommand("[sp_ActualizaCambioReceptor] {0}, {1}", parameters);

                   
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:CambioReceptor."
                          , new object[] { null });
                }
            }
        }

        public override FindReceptor DatosReceptor(int tipoDocumento, string nroDoc)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    object[] parameters = { tipoDocumento, nroDoc };

                    var data = ctx.Database.SqlQuery<FindReceptor>("[ObtenerDatosReceptorxDNI] {0}, {1}", parameters).ToList();

                    if (data.Count != 0)
                        return data.FirstOrDefault();
                    else
                        return null;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:FiltrarPostulante."
                          , new object[] { null });
                }
            }
        }
    }
}
