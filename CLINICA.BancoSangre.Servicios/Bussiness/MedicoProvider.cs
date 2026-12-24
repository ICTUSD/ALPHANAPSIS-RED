using CLINICA.BancoSangre.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Utilitarios;
using CLINICA.BancoSangre.Datos;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class MedicoProvider : MedicoSvc
    {
        public override void CambiarEstadoMedico(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Medico> rep = new EfRepositorio<Medico>(ctx);

                    var obj = rep.GetById(id);

                    obj.FlagActivo = estado;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;                   

                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorMedico
                          , "Error en el metodo:CambiarEstadoMedico."
                          , new object[] { null });
                }

            }
        }

        public override void EliminaMedico(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Medico> rep = new EfRepositorio<Medico>(ctx);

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
                    throw new ClinicaException(ExceptionIds.ErrorMedico
                          , "Error en el metodo:EliminaMedico."
                          , new object[] { null });
                }

            }
        }

        public override List<Medico> ListarMedicos()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Medico> rep = new EfRepositorio<Medico>(ctx);

                    var lista = (from a in rep.Table
                                 where a.FlagEliminado == false
                                 orderby a.ApellidoPaterno ascending
                                 select new
                                 {
                                     a.MedicoId,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Medico
                                      {
                                          MedicoId = a.MedicoId,
                                          Nombres = a.Nombres,
                                          ApellidoPaterno = a.ApellidoPaterno,
                                          ApellidoMaterno = a.ApellidoMaterno
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorMedico
                          , "Error en el metodo:ListarMedicos."
                          , new object[] { null });
                }
            }
        }

        public override List<Medico> ListarMedicos(string codigo, string codigoInterno, string nombre, int? idEspecialidad, int? idCargo, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Medico> rep = new EfRepositorio<Medico>(ctx);
                    IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);
                    IRepositorio<Especialidad> repEspecialidad = new EfRepositorio<Especialidad>(ctx);

                    var lista = (from a in rep.Table
                                 join d in repCargo.Table on a.CargoId equals d.CargoId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join e in repEspecialidad.Table on a.EspecialidadId equals e.EspecialidadId into p0
                                 from q0 in p0.DefaultIfEmpty()
                                 where (a.FlagActivo == estado || !estado.HasValue)
                                 && a.FlagEliminado == false
                                 && (string.IsNullOrEmpty(nombre) && string.IsNullOrEmpty(codigo) && string.IsNullOrEmpty(codigoInterno)
                                        || (!string.IsNullOrEmpty(nombre) && (
                                            a.Nombres.ToUpper().Contains(nombre.ToUpper())
                                            || a.ApellidoPaterno.ToUpper().Contains(nombre.ToUpper())
                                            || a.ApellidoMaterno.ToUpper().Contains(nombre.ToUpper())))
                                        || (!string.IsNullOrEmpty(codigoInterno) && a.CodigoInterno != null && a.CodigoInterno.ToUpper().Contains(codigoInterno.ToUpper()))
                                        || (!string.IsNullOrEmpty(codigo) && (
                                            (a.NroDocumento != null && a.NroDocumento.ToUpper().Contains(codigo.ToUpper()))
                                            || (a.NroColegiatura != null && a.NroColegiatura.ToUpper().Contains(codigo.ToUpper()))
                                            || a.MedicoId.ToString().Contains(codigo)))
                                    )
                                 && (idCargo == null || a.CargoId == idCargo)
                                 && (idEspecialidad == null || a.EspecialidadId == idEspecialidad)

                                 orderby a.ApellidoPaterno, a.ApellidoMaterno, a.Nombres descending
                                 select new
                                 {
                                     a.MedicoId,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.NroDocumento,
                                     a.CodigoInterno,
                                     a.NroColegiatura,
                                     a.CorreoElectronico,
                                     a.FlagActivo,
                                     CargoId = q1 == null ? 0 : q1.CargoId,
                                     NombreCargo = q1 == null ? null : q1.Nombre,
                                     EspecialidadId = q0 == null ? 0 : q0.EspecialidadId,
                                     NombreEspecialidad = q0 == null ? null : q0.Nombre
                                 });

                    nroTotalRegistros = (from a in lista
                                         select a.MedicoId).Distinct().Count();



                    var listaGrp = (from a in lista.ToList()
                                    group a by new
                                    {
                                        a.MedicoId,
                                        a.Nombres,
                                        a.ApellidoPaterno,
                                        a.ApellidoMaterno,
                                        a.NroDocumento,
                                        a.CodigoInterno,
                                        a.NroColegiatura,
                                        a.FlagActivo,
                                        a.CorreoElectronico,
                                        a.CargoId,
                                        a.NombreCargo,
                                        a.EspecialidadId,
                                        a.NombreEspecialidad
                                    } into grp
                                    select new Medico
                                    {
                                        MedicoId = grp.Key.MedicoId,
                                        Nombres = grp.Key.Nombres,
                                        ApellidoPaterno = grp.Key.ApellidoPaterno,
                                        ApellidoMaterno = grp.Key.ApellidoMaterno,
                                        NroDocumento = grp.Key.NroDocumento,
                                        CodigoInterno = grp.Key.CodigoInterno,
                                        NroColegiatura = grp.Key.NroColegiatura,
                                        CargoId = grp.Key.CargoId,
                                        FlagActivo = grp.Key.FlagActivo,
                                        CorreoElectronico = grp.Key.CorreoElectronico,
                                        CargoNombre = grp.Key.NombreCargo,
                                        Especialidad = new Especialidad()
                                        {
                                            EspecialidadId = grp.Key.EspecialidadId,
                                            Nombre = grp.Key.NombreEspecialidad
                                        }
                                    }).ToList();

                    listaGrp = listaGrp.Skip((page - 1) * rows).Take(rows).ToList();

                    return listaGrp;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorMedico
                          , "Error en el metodo:ListarMedicos."
                          , new object[] { null });
                }
            }
        }

        public override Medico ObtenerMedico(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<Medico> rep = new EfRepositorio<Medico>(ctx);

                    var obj = rep.GetById(id);                    

                    return obj;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorMedico
                          , "Error en el metodo:ObtenerMedico."
                          , new object[] { null });
                }
            }
        }

        public override int RegistrarMedico(Medico objMedico)
        {
            int? cargoIdOld = null;
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Medico> rep = new EfRepositorio<Medico>(ctx);

                    var objMedicoExiste = (from a in rep.Table
                                            where  (a.MedicoId == objMedico.MedicoId)
                                            select a).FirstOrDefault();

                    if (objMedico.MedicoId == 0 && objMedicoExiste == null)
                    {
                        ctx.Set<Medico>().Add(objMedico);                        
                    }
                    else
                    {
                        objMedico.MedicoId = objMedico.MedicoId == 0 ? objMedicoExiste.MedicoId : objMedico.MedicoId;

                        var obj = rep.GetById(objMedico.MedicoId);
                        cargoIdOld = obj.CargoId;
                        obj.ModificadoPor = objMedico.ModificadoPor;
                        obj.FechaModificacion = objMedico.FechaModificacion;
                        obj.Nombres = objMedico.Nombres;
                        obj.ApellidoPaterno = objMedico.ApellidoPaterno;
                        obj.ApellidoMaterno = objMedico.ApellidoMaterno;
                        obj.CorreoElectronico = objMedico.CorreoElectronico;
                        obj.CodigoInterno = objMedico.CodigoInterno;
                        obj.NroColegiatura = objMedico.NroColegiatura;
                        obj.CargoId = objMedico.CargoId;
                        obj.NroDocumento = objMedico.NroDocumento;
                        obj.TipoDocumentoId = objMedico.TipoDocumentoId;
                        obj.Sexo = objMedico.Sexo;
                        obj.FechaNacimiento = objMedico.FechaNacimiento;
                        obj.FlagEliminado = false;
                        obj.FlagActivo = true;
                        obj.EspecialidadId = objMedico.EspecialidadId;                        
                    }

                    ctx.SaveChanges();
                    return objMedico.MedicoId;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorMedico
                          , "Error en el metodo:RegistrarMedico."
                          , new object[] { null });
                }
            }
        }

        public override bool ValidarCodigoMedico(string codigo, int idMedico)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<Medico> rep = new EfRepositorio<Medico>(ctx);

                    var flg = (from a in rep.Table
                               where (a.FlagEliminado == false)
                               && (a.MedicoId != idMedico || idMedico == 0)
                               select a).Count() != 0;

                    return flg;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorMedico
                          , "Error en el metodo:ValidarCodigoMedico."
                          , new object[] { null });
                }
            }
        }

        public override bool ValidarCorreoMedico(string correo, int idMedico)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<Medico> rep = new EfRepositorio<Medico>(ctx);

                    var flg = (from a in rep.Table
                               where (a.MedicoId != idMedico || idMedico == 0)
                               && (a.FlagEliminado == false)
                               && (a.CorreoElectronico.ToUpper() == correo.ToUpper())
                               select a).Count() != 0;

                    return flg;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorMedico
                          , "Error en el metodo:ValidarCorreoMedico."
                          , new object[] { null });
                }
            }
        }

        public override FindMedico DatosMedico(int tipoDocumento, string nroDoc)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    object[] parameters = { tipoDocumento, nroDoc };

                    var data = ctx.Database.SqlQuery<FindMedico>("[ObtenerDatosMedicoxDNI] {0}, {1}", parameters).ToList();

                    if (data.Count != 0)
                        return data.FirstOrDefault();
                    else
                        return null;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorPostulante
                          , "Error en el metodo:DatosMedico."
                          , new object[] { null });
                }
            }
        }

        public override List<Medico> FiltrarMedico(string query)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Medico> rep = new EfRepositorio<Medico>(ctx);
                    var lista = (from a in rep.Table
                                 where ((a.NroColegiatura.Contains(query)) ||
                                 (a.CodigoInterno.Contains(query)) ||
                                 (a.NroDocumento.Contains(query)) ||
                                 (a.ApellidoMaterno.Contains(query)) ||
                                 (a.ApellidoPaterno.Contains(query)) ||
                                 (a.Nombres.Contains(query))) && a.FlagActivo == true && a.FlagEliminado == false
                                 orderby (a.ApellidoPaterno + a.ApellidoMaterno + a.Nombres) ascending
                                 select new
                                 {
                                     a.MedicoId,
                                     a.CodigoInterno,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.NroDocumento,
                                     a.NroColegiatura,
                                     a.Sexo,
                                     a.FlagActivo,
                                     a.FlagEliminado
                                 }).ToList();

                    var listaFinal = (from a in lista.ToList()
                                      select new Medico()
                                      {
                                          MedicoId = a.MedicoId,
                                          CodigoInterno = a.CodigoInterno,
                                          Nombres = a.Nombres,
                                          ApellidoPaterno = a.ApellidoPaterno,
                                          ApellidoMaterno = a.ApellidoMaterno,
                                          Sexo = a.Sexo,
                                          NroColegiatura = a.NroColegiatura,
                                          NroDocumento = a.NroDocumento,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorReceptor
                          , "Error en el metodo:FiltrarMedico."
                          , new object[] { null });
                }
            }
        }
    }
}
