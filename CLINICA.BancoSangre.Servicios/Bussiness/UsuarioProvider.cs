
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
    public class UsuarioProvider : UsuarioSvc
    {
        public override void CambiarContrasena(int id, string password, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

                    var obj = rep.GetById(id);

                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    obj.Password = password;
                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:CambiarContrasena."
                          , new object[] { null });
                }

            }
        }

        public override List<Usuario> ListarUsuarios(string codigo, string nombre, int? idEspecialidad, int? idCargo, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
                    IRepositorio<UsuarioPerfil> repUsuarioPerfil = new EfRepositorio<UsuarioPerfil>(ctx);
                    IRepositorio<Perfil> repPerfil = new EfRepositorio<Perfil>(ctx);
                    IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);
                    IRepositorio<Especialidad> repEspecialidad = new EfRepositorio<Especialidad>(ctx);

                    var lista = (from a in rep.Table
                                 join d in repCargo.Table on a.CargoId equals d.CargoId
                                 join e in repEspecialidad.Table on a.EspecialidadId equals e.EspecialidadId into p0
                                 from q0 in p0.DefaultIfEmpty()
                                 join p in repUsuarioPerfil.Table on a.UsuarioId equals p.UsuarioId into p1
                                 from q1 in p1.DefaultIfEmpty()
                                 join c in repPerfil.Table on q1.PerfilId equals c.PerfilId into p2
                                 from q2 in p2.DefaultIfEmpty()

                                 where (a.FlagActivo == estado || !estado.HasValue)
                                 && a.FlagEliminado == false
                                 && (q1 == null || q1.FlagEliminado == false)
                                 && (string.IsNullOrEmpty(nombre) && string.IsNullOrEmpty(codigo)
                                        || (!string.IsNullOrEmpty(nombre) && (
                                            a.Nombres.ToUpper().Contains(nombre.ToUpper())
                                            || a.ApellidoPaterno.ToUpper().Contains(nombre.ToUpper())
                                            || a.ApellidoMaterno.ToUpper().Contains(nombre.ToUpper())
                                            || (a.Username != null && a.Username.ToUpper().Contains(nombre.ToUpper()))
                                            || (a.UsuarioInterface != null && a.UsuarioInterface.ToUpper().Contains(nombre.ToUpper()))))
                                        || (!string.IsNullOrEmpty(codigo) && a.Codigo.ToUpper().Contains(codigo.ToUpper()))
                                    )
                                 && (idCargo == null || a.CargoId == idCargo)
                                 && (idEspecialidad == null || a.EspecialidadId == idEspecialidad)

                                 orderby a.ApellidoPaterno, a.ApellidoMaterno, a.Nombres descending
                                 select new
                                 {
                                     a.UsuarioId,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.Codigo,
                                     a.CorreoElectronico,
                                     a.FechaIngreso,
                                     a.FechaCese,
                                     a.UsuarioInterface,
                                     PerfilNombre = q2 == null ? "" : q2.Nombre,
                                     a.FlagActivo,
                                     a.Username,
                                     d.CargoId,
                                     NombreCargo = d.Nombre,
                                     EspecialidadId = q0 == null ? 0 : q0.EspecialidadId,
                                     NombreEspecialidad = q0 == null ? null : q0.Nombre
                                 });

                    nroTotalRegistros = (from a in lista
                                         select a.UsuarioId).Distinct().Count();



                    var listaGrp = (from a in lista.ToList()
                                    group a by new
                                    {
                                        a.UsuarioId,
                                        a.Nombres,
                                        a.ApellidoPaterno,
                                        a.ApellidoMaterno,
                                        a.Codigo,
                                        a.FechaIngreso,
                                        a.FechaCese,
                                        a.Username,
                                        a.FlagActivo,
                                        a.CorreoElectronico,
                                        a.CargoId,
                                        a.NombreCargo,
                                        a.EspecialidadId,
                                        a.NombreEspecialidad,
                                        a.UsuarioInterface
                                    } into grp
                                    select new Usuario
                                    {
                                        UsuarioId = grp.Key.UsuarioId,
                                        Nombres = grp.Key.Nombres,
                                        ApellidoPaterno = grp.Key.ApellidoPaterno,
                                        ApellidoMaterno = grp.Key.ApellidoMaterno,
                                        Codigo = grp.Key.Codigo,
                                        FechaIngreso = grp.Key.FechaIngreso,
                                        FechaCese = grp.Key.FechaCese,
                                        CargoId = grp.Key.CargoId,
                                        FlagActivo = grp.Key.FlagActivo,
                                        CorreoElectronico = grp.Key.CorreoElectronico,
                                        Username = grp.Key.Username,
                                        CargoNombre = grp.Key.NombreCargo,
                                        PerfilesCadena = string.Join(", ", grp.Select(i => i.PerfilNombre)),
                                        UsuarioInterface = grp.Key.UsuarioInterface,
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
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarUsuarios."
                          , new object[] { null });
                }
            }
        }
        public override int RegistrarUsuario(Usuario objUsuario)
        {
            int? cargoIdOld = null;
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
                    IRepositorio<UsuarioPerfil> repPerfiles = new EfRepositorio<UsuarioPerfil>(ctx);

                    var objUsuarioExiste = (from a in rep.Table
                                            where a.Codigo.ToUpper() == objUsuario.Codigo
                                            && (a.UsuarioId != objUsuario.UsuarioId || objUsuario.UsuarioId == 0)
                                            select a).FirstOrDefault();

                    if (objUsuario.UsuarioId == 0 && objUsuarioExiste == null)
                    {
                        ctx.Set<Usuario>().Add(objUsuario);

                        var obj = rep.GetById(objUsuario.UsuarioId);

                        if (obj.FechaCese != null)
                        {
                            if (obj.FechaCese > DateTime.Now)
                            {
                                obj.FlagActivo = true;
                            }

                            if (obj.FechaCese <= DateTime.Now)
                            {
                                obj.FlagActivo = false;
                            }
                        }
                    }
                    else
                    {
                        objUsuario.UsuarioId = objUsuario.UsuarioId == 0 ? objUsuarioExiste.UsuarioId : objUsuario.UsuarioId;

                        var obj = rep.GetById(objUsuario.UsuarioId);
                        cargoIdOld = obj.CargoId;
                        obj.ModificadoPor = objUsuario.ModificadoPor;
                        obj.FechaModificacion = objUsuario.FechaModificacion;
                        obj.Nombres = objUsuario.Nombres;
                        obj.ApellidoPaterno = objUsuario.ApellidoPaterno;
                        obj.ApellidoMaterno = objUsuario.ApellidoMaterno;
                        obj.CorreoElectronico = objUsuario.CorreoElectronico;
                        obj.FechaIngreso = objUsuario.FechaIngreso;
                        obj.FechaCese = objUsuario.FechaCese;
                        obj.CargoId = objUsuario.CargoId;
                        obj.Codigo = objUsuario.Codigo;
                        obj.Username = objUsuario.Username;
                        obj.UsuarioInterface = objUsuario.UsuarioInterface;
                        obj.FlagEliminado = false;
                        obj.FlagActivo = true;
                        obj.UsuarioAplicacion = objUsuario.UsuarioAplicacion;
                        obj.EspecialidadId = objUsuario.EspecialidadId;
                        if (obj.FechaCese != null)
                        {
                            if (obj.FechaCese > DateTime.Now)
                            {
                                obj.FlagActivo = true;
                            }

                            if (obj.FechaCese <= DateTime.Now)
                            {
                                obj.FlagActivo = false;
                            }
                        }
                    }





                    ctx.SaveChanges();
                    return objUsuario.UsuarioId;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarUsuario."
                          , new object[] { null });
                }
            }
        }
        public override bool ValidarCodigoUsuario(string codigo, int idUsuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

                    var flg = (from a in rep.Table
                               where a.Codigo.ToUpper() == codigo
                                && (a.FlagEliminado == false)
                               && (a.UsuarioId != idUsuario || idUsuario == 0)
                               select a).Count() != 0;

                    return flg;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ValidarCodigoUsuario."
                          , new object[] { null });
                }
            }
        }
        public override bool ValidarCorreoUsuario(string correo, int idUsuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

                    var flg = (from a in rep.Table
                               where (a.UsuarioId != idUsuario || idUsuario == 0)
                               && (a.FlagEliminado == false)

                               //&& (string.IsNullOrEmpty(correo) || a.CorreoElectronico.ToUpper().Contains(correo.ToUpper()))
                               && (a.CorreoElectronico.ToUpper() == correo.ToUpper())
                               select a).Count() != 0;

                    return flg;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ValidarCorreoUsuario."
                          , new object[] { null });
                }
            }
        }
        public override Usuario AutenticarUsuario(string username, string password)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
                    //IRepositorio<UsuarioPerfil> repUsuarioPerfil = new EfRepositorio<UsuarioPerfil>(ctx);
                    //IRepositorio<Perfil> repPerfil = new EfRepositorio<Perfil>(ctx);

                    var lista = (from a in rep.Table
                                     //join p in repUsuarioPerfil.Table on a.UsuarioId equals p.UsuarioId
                                     //join c in repPerfil.Table on p.PerfilId equals c.PerfilId
                                 where (a.FlagActivo == true)
                                 && a.FlagEliminado == false
                                 //&& p.FlagEliminado == false
                                 //&& p.FlagActivo == true
                                 && (a.Username.ToUpper() == username.Trim().ToUpper())
                                 && (a.Password ==   password)
                                 select new
                                 {
                                     a.UsuarioId,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno,
                                     a.Codigo,
                                     a.CorreoElectronico,
                                     a.FechaIngreso,
                                     a.FechaCese,
                                     //PerfilNombre = c.Nombre,
                                     //PerfilId = c.PerfilId,
                                     a.FlagActivo,
                                     a.Username,
                                     a.UsuarioInterface
                                 });

                    var usuario = (from a in lista.ToList()
                                   group a by new
                                   {
                                       a.UsuarioId,
                                       a.Nombres,
                                       a.ApellidoPaterno,
                                       a.ApellidoMaterno,
                                       a.Codigo,
                                       a.FechaIngreso,
                                       a.FechaCese,
                                       a.Username,
                                       a.FlagActivo,
                                       a.CorreoElectronico,
                                       a.UsuarioInterface
                                   } into grp
                                   select new Usuario
                                   {
                                       UsuarioId = grp.Key.UsuarioId,
                                       Nombres = grp.Key.Nombres,
                                       ApellidoPaterno = grp.Key.ApellidoPaterno,
                                       ApellidoMaterno = grp.Key.ApellidoMaterno,
                                       Codigo = grp.Key.Codigo,
                                       FechaIngreso = grp.Key.FechaIngreso,
                                       FechaCese = grp.Key.FechaCese,
                                       FlagActivo = grp.Key.FlagActivo,
                                       CorreoElectronico = grp.Key.CorreoElectronico,
                                       Username = grp.Key.Username,
                                       UsuarioInterface = grp.Key.UsuarioInterface
                                   }).ToList().FirstOrDefault();
                    return usuario;
                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:AutenticarUsuario."
                          , new object[] { null });
                }
            }
        }
        public override bool ValidarUserName(string username, int idUsuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

                    var flg = (from a in rep.Table
                               where (a.UsuarioId != idUsuario || idUsuario == 0)
                               && (a.Username.ToUpper() == username.ToUpper())
                                && (a.FlagEliminado == false)
                               select a).Count() != 0;

                    return flg;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ValidarUserName."
                          , new object[] { null });
                }
            }
        }
        public override Usuario ObtenerUsuario(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
                    IRepositorio<UsuarioPerfil> repPerfil = new EfRepositorio<UsuarioPerfil>(ctx);

                    var obj = rep.GetById(id);

                    obj.ListaIdsPerfiles = (from a in repPerfil.Table
                                            where a.UsuarioId == id
                                            && a.FlagActivo == true
                                            select a.PerfilId).ToList();

                    return obj;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ObtenerUsuario."
                          , new object[] { null });
                }
            }
        }
        public override Usuario ObtenerUsuario(string username)
        {
            using (var ctx = new ModelBD())
            {
                try
                {

                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
                    IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);
                    IRepositorio<UsuarioPerfil> repPerfil = new EfRepositorio<UsuarioPerfil>(ctx);

                    var obj = (from a in rep.Table
                               join d in repCargo.Table on a.CargoId equals d.CargoId
                               where a.Username.ToUpper() == username.ToUpper()
                               orderby a.FlagActivo descending
                               select new
                               {
                                   a.UsuarioId,
                                   a.Nombres,
                                   a.ApellidoPaterno,
                                   a.ApellidoMaterno,
                                   a.Codigo,
                                   //AreaNombre = x.Nombre,
                                   CargoNombre = d.Nombre,
                                   a.FlagActivo,
                                   a.Username,
                                   a.FechaIngreso,
                                   a.FechaCese,
                                   a.UsuarioInterface
                               }).FirstOrDefault();


                    if (obj != null)
                    {

                        var objFinal = new Usuario
                        {
                            UsuarioId = obj.UsuarioId,
                            Nombres = obj.Nombres,
                            ApellidoPaterno = obj.ApellidoPaterno,
                            ApellidoMaterno = obj.ApellidoMaterno,
                            Codigo = obj.Codigo,
                            //AreaNombre = obj.AreaNombre,
                            CargoNombre = obj.CargoNombre,
                            FlagActivo = obj.FlagActivo,
                            Username = obj.Username,
                            FechaCese = obj.FechaCese,
                            FechaIngreso = obj.FechaIngreso,
                            UsuarioInterface = obj.UsuarioInterface
                        };


                        objFinal.ListaPerfiles = (from a in repPerfil.Table
                                                  where a.UsuarioId == obj.UsuarioId
                                                  && a.FlagActivo == true
                                                  select a.Perfil).ToList();

                        return objFinal;
                    }

                    return null;

                }
                catch (Exception ex)
                {

                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ObtenerUsuario."
                          , new object[] { null });
                }
            }
        }
        public override void EliminaUsuario(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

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
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:EliminaUsuario."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoUsuario(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

                    var obj = rep.GetById(id);

                    obj.FlagActivo = estado;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;

                    if (obj.FlagActivo == true)
                    {
                        obj.FechaIngreso = null;
                        obj.FechaCese = null;
                    }
                    else
                    {
                        obj.FechaCese = DateTime.Now;
                    }

                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:CambiarEstadoUsuario."
                          , new object[] { null });
                }

            }
        }
        public override List<Perfil> ListarPerfil()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Perfil> repPerfil = new EfRepositorio<Perfil>(ctx);

                    var lista = (from a in repPerfil.Table
                                 where a.FlagActivo == true
                                 && a.FlagEliminado == false
                                 orderby a.Nombre descending
                                 select new
                                 {
                                     a.PerfilId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     a.CreadoPor,
                                     a.FechaCreacion,
                                     a.ModificadoPor,
                                     a.FechaModificacion
                                 }).ToList().Select(a => new Perfil()
                                 {
                                     PerfilId = a.PerfilId,
                                     Nombre = a.Nombre,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     FechaCreacion = a.FechaCreacion,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion
                                 }).ToList();




                    return lista;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarPerfil."
                          , new object[] { null });
                }
            }
        }
        public override List<Cargo> ListarCargos()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Cargo> repPerfil = new EfRepositorio<Cargo>(ctx);

                    var lista = (from a in repPerfil.Table
                                 where a.FlagActivo == true
                                 && a.FlagEliminado == false
                                 orderby a.Nombre descending
                                 select new
                                 {
                                     a.CargoId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     a.CreadoPor,
                                     a.FechaCreacion,
                                     a.ModificadoPor,
                                     a.FechaModificacion
                                 }).ToList().Select(a => new Cargo()
                                 {
                                     CargoId = a.CargoId,
                                     Nombre = a.Nombre,
                                     FlagActivo = a.FlagActivo,
                                     FlagEliminado = a.FlagEliminado,
                                     CreadoPor = a.CreadoPor,
                                     FechaCreacion = a.FechaCreacion,
                                     ModificadoPor = a.ModificadoPor,
                                     FechaModificacion = a.FechaModificacion
                                 }).ToList();




                    return lista;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarPerfil."
                          , new object[] { null });
                }
            }
        }
        public override List<Usuario> ListarUsuariosMedico()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
                    IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);
                    var CardoMedico = (int)(Util.Get<int>("Cargo.Medico"));

                    var lista = (from a in rep.Table
                                 join d in repCargo.Table on a.CargoId equals d.CargoId
                                 where a.FlagEliminado == false
                                    && a.CargoId == CardoMedico
                                 orderby a.ApellidoPaterno ascending
                                 select new
                                 {
                                     a.UsuarioId,
                                     a.Nombres,
                                     a.ApellidoPaterno,
                                     a.ApellidoMaterno
                                 });

                    var listaFinal = (from a in lista.ToList()
                                      select new Usuario
                                      {
                                          UsuarioId = a.UsuarioId,
                                          Nombres = a.Nombres,
                                          ApellidoPaterno = a.ApellidoPaterno,
                                          ApellidoMaterno = a.ApellidoMaterno
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarUsuariosMedico."
                          , new object[] { null });
                }
            }
        }

        //public override List<Usuario> ListarUsuariosAutorizados(int? idGrupo, string nombreApellidos, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<Autorizacion> aut = new EfRepositorio<Autorizacion>(ctx);
        //            IRepositorio<GrupoTrabajo> repGT = new EfRepositorio<GrupoTrabajo>(ctx);

        //            var lista = (from a in rep.Table
        //                         join b in aut.Table on a.UsuarioId equals b.UsuarioId
        //                         join c in repGT.Table on a.GrupoTrabajoId equals c.GrupoTrabajoId
        //                         where
        //                         a.FlagActivo == true
        //                         && a.FlagEliminado == false
        //                         && b.FlagActivo == true
        //                         && b.FlagEliminado == false
        //                         && c.FlagActivo == true
        //                         && c.FlagEliminado == false
        //                         && (idGrupo == null || c.GrupoTrabajoId == idGrupo)
        //                         && (nombreApellidos == null || (a.Nombres + a.ApellidoPaterno + a.ApellidoMaterno).Contains(nombreApellidos))
        //                         orderby a.ApellidoPaterno + a.ApellidoMaterno + a.Nombres ascending
        //                         select new
        //                         {
        //                             a.UsuarioId,
        //                             a.Nombres,
        //                             a.ApellidoPaterno,
        //                             a.ApellidoMaterno,
        //                             a.Codigo,
        //                             a.CorreoElectronico,
        //                             a.FechaIngreso,
        //                             a.FechaCese,
        //                             a.CargoId,
        //                             a.FlagActivo,
        //                             a.Username,
        //                             c.GrupoTrabajoId,
        //                             NombreGrupoTrabajo = c.Nombre
        //                         });

        //            nroTotalRegistros = (from a in lista
        //                                 select a.UsuarioId).Distinct().Count();



        //            var listaGrp = (from grp in lista.ToList()
        //                            select new Usuario
        //                            {
        //                                UsuarioId = grp.UsuarioId,
        //                                Nombres = grp.Nombres,
        //                                ApellidoPaterno = grp.ApellidoPaterno,
        //                                ApellidoMaterno = grp.ApellidoMaterno,
        //                                Codigo = grp.Codigo,
        //                                FechaIngreso = grp.FechaIngreso,
        //                                FechaCese = grp.FechaCese,
        //                                CargoId = grp.CargoId,
        //                                FlagActivo = grp.FlagActivo,
        //                                CorreoElectronico = grp.CorreoElectronico,
        //                                Username = grp.Username,
        //                                NombreGrupoTrabajo = grp.NombreGrupoTrabajo,
        //                                GrupoTrabajoId = grp.GrupoTrabajoId
        //                            }).ToList();

        //            listaGrp = listaGrp.Skip((page - 1) * rows).Take(rows).ToList();

        //            return listaGrp;

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ListarUsuariosAutorizados."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override List<Usuario> ListaGrupoTrabajoBase(int? grupoTrabajoId, int? perfilId, int? cargoId)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<GrupoTrabajo> pro = new EfRepositorio<GrupoTrabajo>(ctx);
        //            IRepositorio<Usuario> usu = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<UsuarioPerfil> repUsuarioPerfil = new EfRepositorio<UsuarioPerfil>(ctx);
        //            IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);

        //            IRepositorio<GrupoTrabajoUsuario> grt = new EfRepositorio<GrupoTrabajoUsuario>(ctx);

        //            var lista = (from c in usu.Table
        //                         join a in grt.Table on new { GrupoTrabajoId = grupoTrabajoId, c.UsuarioId } equals new { a.GrupoTrabajoId, UsuarioId = a.UsuarioId == null ? 0 : (int)a.UsuarioId } into p2
        //                         from q2 in p2.DefaultIfEmpty()
        //                             //join c in usu.Table on b.GrupoTrabajoId equals c.GrupoTrabajoId into p2
        //                             //from q2 in p2.DefaultIfEmpty()
        //                         join d in repUsuarioPerfil.Table on c.UsuarioId equals d.UsuarioId into p3
        //                         from q3 in p3.DefaultIfEmpty()
        //                         join e in repCargo.Table on c.CargoId equals e.CargoId into p4
        //                         from q4 in p4.DefaultIfEmpty()

        //                         join f in usu.Table on q2.UsuarioPadreId equals f.UsuarioId into p5
        //                         from q5 in p5.DefaultIfEmpty()
        //                         where
        //                         (q2.FlagEliminado == null || q2.FlagEliminado == false)
        //                         && (c.FlagEliminado == false)
        //                         && (perfilId == null || q3.PerfilId == perfilId)
        //                         && (cargoId == null || q4.CargoId == cargoId)
        //                         && (c.GrupoTrabajoId != null)
        //                         orderby c.Nombres, c.ApellidoPaterno, c.ApellidoMaterno ascending

        //                         select new
        //                         {
        //                             GrupoTrabajoId = c.GrupoTrabajoId,
        //                             UsuarioId = c.UsuarioId,
        //                             Nombres = c.Nombres,
        //                             ApellidoPaterno = c.ApellidoPaterno,
        //                             ApellidoMaterno = c.ApellidoMaterno,
        //                             Codigo = c.Codigo,
        //                             CorreoElectronico = c.CorreoElectronico,
        //                             FechaIngreso = c.FechaIngreso,
        //                             FechaCese = c.FechaCese,
        //                             CargoId = c.CargoId,
        //                             Username = c.Username,
        //                             CargoNombre = q4 == null ? null : q4.Nombre,
        //                             GrupoTrabajoUsuarioId = q2 == null ? 0 : q2.GrupoTrabajoUsuarioId,
        //                             UsuarioPadreId = q2 == null ? null : q2.UsuarioPadreId,
        //                             Principal = q2 == null ? null : q2.Principal,
        //                             Secundario = q2 == null ? null : q2.Secundario,
        //                             NombresPadre = q5 == null ? null : q5.Nombres,
        //                             ApellidoPaternoPadre = q5 == null ? null : q5.ApellidoPaterno,
        //                             ApellidoMaternoPadre = q5 == null ? null : q5.ApellidoMaterno
        //                         });


        //            var listaFinal = (from a in lista.ToList()
        //                              select new Usuario
        //                              {
        //                                  UsuarioId = a.UsuarioId,
        //                                  Nombres = a.Nombres,
        //                                  ApellidoPaterno = a.ApellidoPaterno,
        //                                  ApellidoMaterno = a.ApellidoMaterno,
        //                                  Codigo = a.Codigo,
        //                                  FechaIngreso = a.FechaIngreso,
        //                                  FechaCese = a.FechaCese,
        //                                  CargoId = a.CargoId,
        //                                  CargoNombre = a.CargoNombre,
        //                                  CorreoElectronico = a.CorreoElectronico,
        //                                  Username = a.Username,
        //                                  GrupoTrabajoId = a.GrupoTrabajoId,
        //                                  Principal = a.Principal,
        //                                  Secundario = a.Secundario,
        //                                  Orden = a.GrupoTrabajoUsuarioId,
        //                                  Jefe = string.Format("{0} {1}, {2}", a.NombresPadre, a.ApellidoPaternoPadre, a.ApellidoMaternoPadre)
        //                              }).ToList();

        //            return listaFinal;


        //        }
        //        catch (Exception ex)
        //        {

        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorGrupoTrabajo
        //                  , "Error en el metodo:ListaGrupoTrabajo."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override List<Usuario> ListaGrupoTrabajoColaboradores(int? grupoTrabajoId, int? perfilId)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<GrupoTrabajo> pro = new EfRepositorio<GrupoTrabajo>(ctx);
        //            IRepositorio<Usuario> usu = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<UsuarioPerfil> repUsuarioPerfil = new EfRepositorio<UsuarioPerfil>(ctx);
        //            IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);

        //            IRepositorio<GrupoTrabajoUsuario> grt = new EfRepositorio<GrupoTrabajoUsuario>(ctx);

        //            var lista = (from c in usu.Table
        //                         join a in grt.Table on new { GrupoTrabajoId = grupoTrabajoId, c.UsuarioId } equals new { a.GrupoTrabajoId, UsuarioId = a.UsuarioId == null ? 0 : (int)a.UsuarioId } into p2
        //                         from q2 in p2.DefaultIfEmpty()
        //                         join d in repUsuarioPerfil.Table on c.UsuarioId equals d.UsuarioId into p3
        //                         from q3 in p3.DefaultIfEmpty()
        //                         join e in repCargo.Table on c.CargoId equals e.CargoId into p4
        //                         from q4 in p4.DefaultIfEmpty()
        //                         join f in usu.Table on q2.UsuarioPadreId equals f.UsuarioId into p5
        //                         from q5 in p5.DefaultIfEmpty()
        //                         join g in repUsuarioPerfil.Table on c.UsuarioId equals g.UsuarioId into p6
        //                         from q6 in p6.DefaultIfEmpty()
        //                         where
        //                         (q2.FlagEliminado == null || q2.FlagEliminado == false)
        //                         && c.FlagEliminado == false
        //                         && c.FlagActivo == true
        //                         && q6.PerfilId == perfilId
        //                         && q6.FlagActivo == true
        //                         && q6.FlagEliminado == false
        //                         && (c.GrupoTrabajoId == grupoTrabajoId)
        //                         orderby c.Nombres, c.ApellidoPaterno, c.ApellidoMaterno ascending

        //                         select new
        //                         {
        //                             GrupoTrabajoId = c.GrupoTrabajoId,
        //                             UsuarioId = c.UsuarioId,
        //                             Nombres = c.Nombres,
        //                             ApellidoPaterno = c.ApellidoPaterno,
        //                             ApellidoMaterno = c.ApellidoMaterno,
        //                             Codigo = c.Codigo,
        //                             CorreoElectronico = c.CorreoElectronico,
        //                             FechaIngreso = c.FechaIngreso,
        //                             FechaCese = c.FechaCese,
        //                             CargoId = c.CargoId,
        //                             Username = c.Username,
        //                             CargoNombre = q4 == null ? null : q4.Nombre,
        //                             GrupoTrabajoUsuarioId = q2 == null ? 0 : q2.GrupoTrabajoUsuarioId,
        //                             UsuarioPadreId = q2 == null ? null : q2.UsuarioPadreId,
        //                             Principal = q2 == null ? null : q2.Principal,
        //                             Secundario = q2 == null ? null : q2.Secundario,
        //                             NombresPadre = q5 == null ? null : q5.Nombres,
        //                             ApellidoPaternoPadre = q5 == null ? null : q5.ApellidoPaterno,
        //                             ApellidoMaternoPadre = q5 == null ? null : q5.ApellidoMaterno
        //                         });


        //            var listaFinal = (from a in lista.ToList()
        //                              group a by new
        //                              {
        //                                  a.UsuarioId,
        //                                  a.Nombres,
        //                                  a.ApellidoPaterno,
        //                                  a.ApellidoMaterno,
        //                                  a.Codigo,
        //                                  a.FechaIngreso,
        //                                  a.FechaCese,
        //                                  a.CargoId,
        //                                  a.CargoNombre,
        //                                  a.CorreoElectronico,
        //                                  a.Username,
        //                                  a.GrupoTrabajoId,
        //                                  a.Principal,
        //                                  a.Secundario,
        //                                  Jefe = string.Format("{0} {1}, {2}", a.NombresPadre, a.ApellidoPaternoPadre, a.ApellidoMaternoPadre),
        //                                  JefeId = a.UsuarioPadreId
        //                              } into gpr

        //                              select new Usuario
        //                              {
        //                                  UsuarioId = gpr.Key.UsuarioId,
        //                                  Nombres = gpr.Key.Nombres,
        //                                  ApellidoPaterno = gpr.Key.ApellidoPaterno,
        //                                  ApellidoMaterno = gpr.Key.ApellidoMaterno,
        //                                  Codigo = gpr.Key.Codigo,
        //                                  FechaIngreso = gpr.Key.FechaIngreso,
        //                                  FechaCese = gpr.Key.FechaCese,
        //                                  CargoId = gpr.Key.CargoId,
        //                                  CargoNombre = gpr.Key.CargoNombre,
        //                                  CorreoElectronico = gpr.Key.CorreoElectronico,
        //                                  Username = gpr.Key.Username,
        //                                  GrupoTrabajoId = gpr.Key.GrupoTrabajoId,
        //                                  Principal = gpr.Key.Principal,
        //                                  Secundario = gpr.Key.Secundario,
        //                                  Jefe = gpr.Key.Jefe,
        //                                  JefeId = gpr.Key.JefeId
        //                                  //PerfilesCadena = string.Join(", ", gpr.Select(i => i.PerfilNombre))
        //                              }).ToList();

        //            return listaFinal;


        //        }
        //        catch (Exception ex)
        //        {

        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorGrupoTrabajo
        //                  , "Error en el metodo:ListaGrupoTrabajoColaboradores."
        //                  , new object[] { null });
        //        }
        //    }
        //}
        //public override List<Usuario> ListarUsuarios()
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);


        //            var lista = (from a in rep.Table
        //                         orderby a.ApellidoPaterno, a.ApellidoMaterno, a.Nombres descending
        //                         select new
        //                         {
        //                             a.UsuarioId,
        //                             a.Codigo,
        //                             a.Username,
        //                             a.GrupoTrabajoId,
        //                             a.CargoId,
        //                             a.FlagActivo,
        //                             a.FlagEliminado,
        //                             a.CorreoElectronico
        //                         });


        //            var listaFinal = (from a in lista.ToList()
        //                              select new Usuario
        //                              {
        //                                  UsuarioId = a.UsuarioId,
        //                                  Codigo = a.Codigo,
        //                                  FlagActivo = a.FlagActivo,
        //                                  Username = a.Username,
        //                                  CargoId = a.CargoId,
        //                                  GrupoTrabajoId = a.GrupoTrabajoId,
        //                                  FlagEliminado = a.FlagEliminado,
        //                                  CorreoElectronico = a.CorreoElectronico
        //                              }).ToList();

        //            return listaFinal;

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ListarUsuarios."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override List<Usuario> ListaUsuariosGerente()
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<Perfil> repPerfil = new EfRepositorio<Perfil>(ctx);
        //            IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);

        //            var lista = (from a in rep.Table
        //                         join d in repCargo.Table on a.CargoId equals d.CargoId
        //                         where a.FlagEliminado == false
        //                            && a.CargoId == Util.Get<int>("Cargo.GrupoTrabajo.Base")
        //                         orderby a.NombreCompleto ascending
        //                         select new
        //                         {
        //                             a.UsuarioId,
        //                             a.Nombres,
        //                             a.ApellidoPaterno,
        //                             a.ApellidoMaterno,
        //                             a.Codigo,
        //                             a.CorreoElectronico,
        //                             //a.AreaId,
        //                             a.FechaIngreso,
        //                             a.FechaCese,
        //                             a.CargoId,
        //                             CargoNombre = d.Nombre,
        //                             a.FlagActivo
        //                         });

        //            var listaFinal = (from a in lista.ToList()
        //                              select new Usuario
        //                              {
        //                                  UsuarioId = a.UsuarioId,
        //                                  Nombres = a.Nombres,
        //                                  ApellidoPaterno = a.ApellidoPaterno,
        //                                  ApellidoMaterno = a.ApellidoMaterno,
        //                                  Codigo = a.Codigo,
        //                                  FechaIngreso = a.FechaIngreso,
        //                                  FechaCese = a.FechaCese,
        //                                  CargoId = a.CargoId,
        //                                  CargoNombre = a.CargoNombre,
        //                                  FlagActivo = a.FlagActivo,
        //                                  CorreoElectronico = a.CorreoElectronico
        //                              }).ToList();

        //            return listaFinal;

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ListarUsuarios."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override List<Usuario> ListaUsuarios(string nombre)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
        //            //IRepositorio<Area> repArea = new EfRepositorio<Area>(ctx);
        //            IRepositorio<Perfil> repPerfil = new EfRepositorio<Perfil>(ctx);
        //            IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);

        //            var lista = (from a in rep.Table
        //                             //join b in repArea.Table on a.AreaId equals b.AreaId
        //                             //join c in repPerfil.Table on a.PerfilId equals c.PerfilId
        //                         join d in repCargo.Table on a.CargoId equals d.CargoId
        //                         where a.FlagEliminado == false
        //                            && (a.Nombres + a.ApellidoPaterno + a.ApellidoMaterno).Contains(nombre)
        //                         orderby a.ApellidoPaterno, a.ApellidoMaterno, a.Nombres descending
        //                         select new
        //                         {
        //                             a.UsuarioId,
        //                             a.Nombres,
        //                             a.ApellidoPaterno,
        //                             a.ApellidoMaterno,
        //                             a.Codigo,
        //                             a.CorreoElectronico,
        //                             //a.AreaId,
        //                             a.FechaIngreso,
        //                             a.FechaCese,
        //                             //AreaNombre = b.Nombre,
        //                             //a.PerfilId,
        //                             //PerfilNombre = c.Nombre,
        //                             a.CargoId,
        //                             CargoNombre = d.Nombre,
        //                             a.FlagActivo
        //                         });

        //            var listaFinal = (from a in lista.ToList()
        //                              select new Usuario
        //                              {
        //                                  UsuarioId = a.UsuarioId,
        //                                  Nombres = a.Nombres,
        //                                  ApellidoPaterno = a.ApellidoPaterno,
        //                                  ApellidoMaterno = a.ApellidoMaterno,
        //                                  Codigo = a.Codigo,
        //                                  //AreaId = a.AreaId,
        //                                  FechaIngreso = a.FechaIngreso,
        //                                  FechaCese = a.FechaCese,
        //                                  //AreaNombre = a.AreaNombre,
        //                                  CargoId = a.CargoId,
        //                                  CargoNombre = a.CargoNombre,
        //                                  //PerfilId = a.PerfilId,
        //                                  //PerfilNombre = a.PerfilNombre,
        //                                  FlagActivo = a.FlagActivo,
        //                                  CorreoElectronico = a.CorreoElectronico
        //                              }).ToList();

        //            return listaFinal;

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ListarUsuarios."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override int RegistrarUsuario(Usuario objUsuario, List<int> idsPerfil)
        //{
        //    var flgNuevaArea = false;
        //    int? cargoIdOld = null;
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<UsuarioPerfil> repPerfiles = new EfRepositorio<UsuarioPerfil>(ctx);
        //            IRepositorio<GrupoTrabajoUsuario> repGrupo = new EfRepositorio<GrupoTrabajoUsuario>(ctx);
        //            //IRepositorio<UsuarioArea> repArea = new EfRepositorio<UsuarioArea>(ctx);

        //            var objUsuarioExiste = (from a in rep.Table
        //                                    where a.Codigo.ToUpper() == objUsuario.Codigo
        //                                    && (a.UsuarioId != objUsuario.UsuarioId || objUsuario.UsuarioId == 0)
        //                                    select a).FirstOrDefault();

        //            if (objUsuario.UsuarioId == 0 && objUsuarioExiste == null)
        //            {
        //                ctx.Set<Usuario>().Add(objUsuario);
        //                //flgNuevaArea = true;

        //                var obj = rep.GetById(objUsuario.UsuarioId);

        //                if (obj.FechaCese != null)
        //                {
        //                    if (obj.FechaCese > DateTime.Now)
        //                    {
        //                        obj.FlagActivo = true;
        //                    }

        //                    if (obj.FechaCese <= DateTime.Now)
        //                    {
        //                        obj.FlagActivo = false;
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                objUsuario.UsuarioId = objUsuario.UsuarioId == 0 ? objUsuarioExiste.UsuarioId : objUsuario.UsuarioId;

        //                var obj = rep.GetById(objUsuario.UsuarioId);
        //                //flgNuevaArea = objUsuario.AreaId != obj.AreaId;
        //                cargoIdOld = obj.CargoId;
        //                obj.ModificadoPor = objUsuario.ModificadoPor;
        //                obj.FechaModificacion = objUsuario.FechaModificacion;
        //                obj.Nombres = objUsuario.Nombres;
        //                obj.ApellidoPaterno = objUsuario.ApellidoPaterno;
        //                obj.ApellidoMaterno = objUsuario.ApellidoMaterno;
        //                obj.CorreoElectronico = objUsuario.CorreoElectronico;
        //                obj.FechaIngreso = objUsuario.FechaIngreso;
        //                obj.FechaCese = objUsuario.FechaCese;
        //                obj.CargoId = objUsuario.CargoId;
        //                obj.Codigo = objUsuario.Codigo;
        //                obj.GrupoTrabajoId = objUsuario.GrupoTrabajoId;
        //                obj.Username = objUsuario.Username;
        //                obj.FlagEliminado = false;
        //                obj.FlagActivo = true;

        //                if (obj.FechaCese != null)
        //                {
        //                    if (obj.FechaCese > DateTime.Now)
        //                    {
        //                        obj.FlagActivo = true;
        //                    }

        //                    if (obj.FechaCese <= DateTime.Now)
        //                    {
        //                        obj.FlagActivo = false;
        //                    }
        //                }

        //                //if (flgNuevaArea)
        //                //{
        //                //    var objAreaActual = (from a in ctx.Set<UsuarioArea>()
        //                //                         where a.FlagActivo == true
        //                //                         orderby a.FechaCreacion descending
        //                //                         select a).FirstOrDefault();

        //                //    if (objAreaActual != null)
        //                //    {
        //                //        objAreaActual.FechaModificacion = DateTime.Now;
        //                //        objAreaActual.ModificadoPor = objUsuario.ModificadoPor;
        //                //        objAreaActual.FlagActivo = false;
        //                //        objAreaActual.FlagEliminado = true;
        //                //    }
        //                //}

        //                #region   GRUPO DE TRABAJO
        //                if (cargoIdOld != objUsuario.CargoId)
        //                {
        //                    var grupoTrabajoUsuario = repGrupo.Table.Where(m => m.GrupoTrabajoId == objUsuario.GrupoTrabajoId);
        //                    foreach (var item in grupoTrabajoUsuario)
        //                    {
        //                        item.UsuarioPadreId = null;
        //                        item.Principal = false;
        //                        item.Secundario = false;
        //                        item.FechaModificacion = DateTime.Now;
        //                        item.ModificadoPor = objUsuario.ModificadoPor;
        //                        item.Principal = false;
        //                        item.Secundario = false;
        //                    }
        //                }
        //                #endregion

        //            }

        //            //TODO: REVISAR

        //            #region AREA

        //            //if (flgNuevaArea)
        //            //{
        //            //    ctx.Set<UsuarioArea>().Add(new UsuarioArea
        //            //    {
        //            //        AreaId = objUsuario.AreaId,
        //            //        UsuarioId = objUsuario.UsuarioId,
        //            //        FlagActivo = true,
        //            //        CreadoPor = string.IsNullOrEmpty(objUsuario.ModificadoPor) ? objUsuario.CreadoPor : objUsuario.ModificadoPor,
        //            //        FechaCreacion = DateTime.Now
        //            //    });
        //            //}
        //            #endregion

        //            #region PERFILES
        //            var listaPerfilesRegistrados = (from a in repPerfiles.Table
        //                                            where a.UsuarioId == objUsuario.UsuarioId
        //                                            select a).ToList();

        //            //ELIMINAR PERFILES DEL USUARIO
        //            var perfilesxEliminar = (from a in listaPerfilesRegistrados
        //                                     where a.FlagActivo == true
        //                                     && !idsPerfil.Contains(a.PerfilId)
        //                                     select a).ToList();

        //            foreach (var objUsuarioPerfil in perfilesxEliminar)
        //            {
        //                objUsuarioPerfil.FlagActivo = false;
        //                objUsuarioPerfil.FlagEliminado = true;
        //                objUsuarioPerfil.ModificadoPor = objUsuario.ModificadoPor;
        //                objUsuarioPerfil.FechaModificacion = DateTime.Now;
        //            }

        //            //ACTIVAR PERFILES QUE HABIAN SIDO ELIMINADOS
        //            var perfilesxActivar = (from a in listaPerfilesRegistrados
        //                                    where a.FlagActivo == false
        //                                    && idsPerfil.Contains(a.PerfilId)
        //                                    select a).ToList();

        //            foreach (var objUsuarioPerfil in perfilesxActivar)
        //            {
        //                objUsuarioPerfil.FlagActivo = true;
        //                objUsuarioPerfil.FlagEliminado = false;
        //                objUsuarioPerfil.ModificadoPor = objUsuario.ModificadoPor;
        //                objUsuarioPerfil.FechaModificacion = DateTime.Now;
        //            }

        //            //REGISTRAR PERFILES NUEVOS
        //            var idsPerfilesSinRegistrar = from p in idsPerfil
        //                                          where !listaPerfilesRegistrados.Any(x => x.PerfilId == p)
        //                                          select p;

        //            foreach (var idPerfil in idsPerfilesSinRegistrar)
        //            {
        //                ctx.Set<UsuarioPerfil>().Add(new UsuarioPerfil
        //                {
        //                    UsuarioId = objUsuario.UsuarioId,
        //                    PerfilId = idPerfil,
        //                    FlagActivo = true,
        //                    FlagEliminado = false,
        //                    CreadoPor = objUsuario.CreadoPor,
        //                    FechaCreacion = DateTime.Now
        //                });

        //            }
        //            #endregion

        //            ctx.SaveChanges();
        //            return objUsuario.UsuarioId;
        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:RegistrarUsuario."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override void EliminaUsuario(int id, string usuario)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

        //            var obj = rep.GetById(id);
        //            obj.FlagActivo = false;
        //            obj.FlagEliminado = true;
        //            obj.ModificadoPor = usuario;
        //            obj.FechaModificacion = DateTime.Now;
        //            ctx.SaveChanges();
        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:EliminaUsuario."
        //                  , new object[] { null });
        //        }

        //    }
        //}

        //public override Usuario ObtenerUsuario(int id)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {

        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<UsuarioPerfil> repPerfil = new EfRepositorio<UsuarioPerfil>(ctx);

        //            var obj = rep.GetById(id);

        //            obj.ListaIdsPerfiles = (from a in repPerfil.Table
        //                                    where a.UsuarioId == id
        //                                    && a.FlagActivo == true
        //                                    select a.PerfilId).ToList();

        //            return obj;

        //        }
        //        catch (Exception ex)
        //        {

        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ObtenerUsuario."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override void CambiarEstadoUsuario(int id, bool estado, string usuario)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

        //            var obj = rep.GetById(id);

        //            obj.FlagActivo = estado;
        //            obj.ModificadoPor = usuario;
        //            obj.FechaModificacion = DateTime.Now;

        //            if (obj.FlagActivo == true)
        //            {
        //                obj.FechaIngreso = null;
        //                obj.FechaCese = null;
        //            }
        //            else
        //            {
        //                obj.FechaCese = DateTime.Now;
        //            }

        //            rep.Update(obj);
        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:CambiarEstadoUsuario."
        //                  , new object[] { null });
        //        }

        //    }
        //}

        //public override List<Usuario> ListaUsuarioProyecto(int proyectoId)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<ProyectoUsuario> prj = new EfRepositorio<ProyectoUsuario>(ctx);

        //            var lista = (from a in rep.Table
        //                         join c in prj.Table on a.UsuarioId equals c.UsuarioId
        //                         where c.FlagEliminado == false
        //                         && c.ProyectoId == proyectoId
        //                         orderby a.ApellidoPaterno + a.ApellidoMaterno + a.Nombres
        //                         select new
        //                         {
        //                             UsuarioId = a.UsuarioId,
        //                             Nombres = a.Nombres,
        //                             ApellidoPaterno = a.ApellidoPaterno,
        //                             ApellidoMaterno = a.ApellidoMaterno,
        //                             Codigo = a.Codigo
        //                         });


        //            var listaFinal = (from a in lista.ToList()
        //                              select new Usuario
        //                              {
        //                                  UsuarioId = a.UsuarioId,
        //                                  Nombres = a.Nombres,
        //                                  ApellidoPaterno = a.ApellidoPaterno,
        //                                  ApellidoMaterno = a.ApellidoMaterno,
        //                                  Codigo = a.Codigo
        //                              }).ToList();

        //            return listaFinal;

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUnidad
        //                  , "Error en el metodo:ListaUsuarioProyecto."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override List<Usuario> ListaUsuarioGrupoTrabajo(int? grupoTrabajoId, int? perfilId)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<GrupoTrabajo> pro = new EfRepositorio<GrupoTrabajo>(ctx);
        //            IRepositorio<Usuario> usu = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<UsuarioPerfil> repUsuarioPerfil = new EfRepositorio<UsuarioPerfil>(ctx);
        //            IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);
        //            IRepositorio<GrupoTrabajoUsuario> grt = new EfRepositorio<GrupoTrabajoUsuario>(ctx);

        //            var lista = (from c in usu.Table
        //                         join a in grt.Table on new { GrupoTrabajoId = grupoTrabajoId, c.UsuarioId } equals new { a.GrupoTrabajoId, UsuarioId = a.UsuarioId == null ? 0 : (int)a.UsuarioId } into p2
        //                         from q2 in p2.DefaultIfEmpty()
        //                         join e in repCargo.Table on c.CargoId equals e.CargoId into p4
        //                         from q4 in p4.DefaultIfEmpty()
        //                         join f in usu.Table on q2.UsuarioPadreId equals f.UsuarioId into p5
        //                         from q5 in p5.DefaultIfEmpty()
        //                         join g in repUsuarioPerfil.Table on c.UsuarioId equals g.UsuarioId into p6
        //                         from q6 in p6.DefaultIfEmpty()
        //                         where
        //                         (q2.FlagEliminado == null || q2.FlagEliminado == false)
        //                         && c.GrupoTrabajoId == grupoTrabajoId
        //                         //&& c.CargoId != cargoId
        //                         && q6.PerfilId == perfilId
        //                         && q6.FlagActivo == true
        //                         && q6.FlagEliminado == false
        //                         && c.FlagEliminado == false
        //                         orderby c.Nombres, c.ApellidoPaterno, c.ApellidoMaterno ascending
        //                         select new
        //                         {
        //                             GrupoTrabajoId = c.GrupoTrabajoId,
        //                             UsuarioId = c.UsuarioId,
        //                             Nombres = c.Nombres,
        //                             ApellidoPaterno = c.ApellidoPaterno,
        //                             ApellidoMaterno = c.ApellidoMaterno,
        //                             Codigo = c.Codigo,
        //                             CorreoElectronico = c.CorreoElectronico,
        //                             FechaIngreso = c.FechaIngreso,
        //                             FechaCese = c.FechaCese,
        //                             CargoId = c.CargoId,
        //                             Username = c.Username,
        //                             CargoNombre = q4 == null ? null : q4.Nombre,
        //                             UsuarioPadreId = q2 == null ? null : q2.UsuarioPadreId,
        //                             Principal = q2 == null ? null : q2.Principal,
        //                             Secundario = q2 == null ? null : q2.Secundario,
        //                             NombresPadre = q5 == null ? null : q5.Nombres,
        //                             ApellidoPaternoPadre = q5 == null ? null : q5.ApellidoPaterno,
        //                             ApellidoMaternoPadre = q5 == null ? null : q5.ApellidoMaterno
        //                         });


        //            var listaFinal = (from a in lista.ToList()
        //                              group a by new
        //                              {
        //                                  a.UsuarioId,
        //                                  a.Nombres,
        //                                  a.ApellidoPaterno,
        //                                  a.ApellidoMaterno,
        //                                  a.Codigo,
        //                                  a.FechaIngreso,
        //                                  a.FechaCese,
        //                                  a.CargoId,
        //                                  a.CargoNombre,
        //                                  a.CorreoElectronico,
        //                                  a.Username,
        //                                  a.GrupoTrabajoId,
        //                                  a.Principal,
        //                                  a.Secundario,
        //                                  Jefe = string.Format("{0} {1}, {2}", a.ApellidoPaternoPadre, a.ApellidoMaternoPadre, a.NombresPadre)
        //                              } into gpr

        //                              select new Usuario
        //                              {
        //                                  UsuarioId = gpr.Key.UsuarioId,
        //                                  Nombres = gpr.Key.Nombres,
        //                                  ApellidoPaterno = gpr.Key.ApellidoPaterno,
        //                                  ApellidoMaterno = gpr.Key.ApellidoMaterno,
        //                                  Codigo = gpr.Key.Codigo,
        //                                  FechaIngreso = gpr.Key.FechaIngreso,
        //                                  FechaCese = gpr.Key.FechaCese,
        //                                  CargoId = gpr.Key.CargoId,
        //                                  CargoNombre = gpr.Key.CargoNombre,
        //                                  CorreoElectronico = gpr.Key.CorreoElectronico,
        //                                  Username = gpr.Key.Username,
        //                                  GrupoTrabajoId = gpr.Key.GrupoTrabajoId,
        //                                  Principal = gpr.Key.Principal,
        //                                  Secundario = gpr.Key.Secundario,
        //                                  Jefe = gpr.Key.Jefe
        //                                  //PerfilesCadena = string.Join(", ", gpr.Select(i => i.PerfilNombre))
        //                              }).ToList();

        //            return listaFinal;

        //        }
        //        catch (Exception ex)
        //        {

        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorGrupoTrabajo
        //                  , "Error en el metodo:ListaUsuarioGrupoTrabajo."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override List<Usuario> RegistroMasivoUsuarios(string strXml)
        //{
        //    try
        //    {
        //        var lista = new List<Usuario>();
        //        var manager = new SQLManager();


        //        using (var conexion = new SqlConnection(Settings.CadenaConexion))
        //        {
        //            conexion.Open();

        //            SqlCommand comando;

        //            comando = new SqlCommand("USP_REGISTRAR_MASIVO_USUARIOS", conexion);
        //            comando.CommandType = CommandType.StoredProcedure;
        //            comando.CommandTimeout = 0;

        //            comando.Parameters.Add(new SqlParameter() { ParameterName = "@lista_XML", SqlDbType = SqlDbType.NText, Value = strXml, Direction = ParameterDirection.Input });

        //            var cont = 0;
        //            using (comando)
        //            {
        //                using (SqlDataReader rdr = comando.ExecuteReader())
        //                {
        //                    if (rdr.HasRows)
        //                    {
        //                        while (rdr.Read())
        //                        {
        //                            cont = cont + 1;
        //                            lista.Add(new Usuario()
        //                            {
        //                                UsuarioId = int.Parse(rdr["UsuarioId"].ToString()),
        //                                Username = rdr["Username"].ToString(),
        //                            });
        //                        }
        //                        rdr.Close();
        //                    }
        //                }

        //            }
        //            conexion.Close();
        //        }

        //        return lista;
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionManager.Instance.ManageException(ex);
        //        throw new CosapiException(ExceptionIds.ErrorUsuario
        //              , "Error en el metodo:RegistroMasivoUsuarios(string strXml)."
        //              , new object[] { null });
        //    }
        //}

        //public override Usuario ObtenerUsuario(string username)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {

        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<Cargo> repCargo = new EfRepositorio<Cargo>(ctx);
        //            //IRepositorio<Area> repArea = new EfRepositorio<Area>(ctx);
        //            IRepositorio<UsuarioPerfil> repPerfil = new EfRepositorio<UsuarioPerfil>(ctx);

        //            var obj = (from a in rep.Table
        //                           //join x in repArea.Table on a.AreaId equals x.AreaId
        //                       join d in repCargo.Table on a.CargoId equals d.CargoId
        //                       where a.Username.ToUpper() == username.ToUpper()
        //                       orderby a.FlagActivo descending
        //                       select new
        //                       {
        //                           a.UsuarioId,
        //                           a.Nombres,
        //                           a.ApellidoPaterno,
        //                           a.ApellidoMaterno,
        //                           a.Codigo,
        //                           //AreaNombre = x.Nombre,
        //                           CargoNombre = d.Nombre,
        //                           a.FlagActivo,
        //                           a.Username,
        //                           a.FechaIngreso,
        //                           a.FechaCese,
        //                       }).FirstOrDefault();


        //            if (obj != null)
        //            {

        //                var objFinal = new Usuario
        //                {
        //                    UsuarioId = obj.UsuarioId,
        //                    Nombres = obj.Nombres,
        //                    ApellidoPaterno = obj.ApellidoPaterno,
        //                    ApellidoMaterno = obj.ApellidoMaterno,
        //                    Codigo = obj.Codigo,
        //                    //AreaNombre = obj.AreaNombre,
        //                    CargoNombre = obj.CargoNombre,
        //                    FlagActivo = obj.FlagActivo,
        //                    Username = obj.Username,
        //                    FechaCese = obj.FechaCese,
        //                    FechaIngreso = obj.FechaIngreso
        //                };


        //                objFinal.ListaPerfiles = (from a in repPerfil.Table
        //                                          where a.UsuarioId == obj.UsuarioId
        //                                          && a.FlagActivo == true
        //                                          select a.Perfil).ToList();

        //                return objFinal;
        //            }

        //            return null;

        //        }
        //        catch (Exception ex)
        //        {

        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ObtenerUsuario."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override bool ValidarCodigoUsuario(string codigo, int idUsuario)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {

        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

        //            var flg = (from a in rep.Table
        //                       where a.Codigo.ToUpper() == codigo
        //                        && (a.FlagEliminado == false)
        //                       && (a.UsuarioId != idUsuario || idUsuario == 0)
        //                       select a).Count() != 0;

        //            return flg;

        //        }
        //        catch (Exception ex)
        //        {

        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ValidarCodigoUsuario."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override bool ValidarCorreoUsuario(string correo, int idUsuario)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {

        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

        //            var flg = (from a in rep.Table
        //                       where (a.UsuarioId != idUsuario || idUsuario == 0)
        //                       && (a.FlagEliminado == false)

        //                       //&& (string.IsNullOrEmpty(correo) || a.CorreoElectronico.ToUpper().Contains(correo.ToUpper()))
        //                       && (a.CorreoElectronico.ToUpper() == correo.ToUpper())
        //                       select a).Count() != 0;

        //            return flg;

        //        }
        //        catch (Exception ex)
        //        {

        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ValidarCorreoUsuario."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override bool ValidarUserName(string username, int idUsuario)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {

        //            IRepositorio<Usuario> rep = new EfRepositorio<Usuario>(ctx);

        //            var flg = (from a in rep.Table
        //                       where (a.UsuarioId != idUsuario || idUsuario == 0)
        //                       && (a.Username.ToUpper() == username.ToUpper())
        //                        && (a.FlagEliminado == false)
        //                       select a).Count() != 0;

        //            return flg;

        //        }
        //        catch (Exception ex)
        //        {

        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ValidarUserName."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override List<Usuario> ListarUsuariosAprobadores()
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Periodo> per = new EfRepositorio<Periodo>(ctx);
        //            IRepositorio<Registro> reg = new EfRepositorio<Registro>(ctx);
        //            IRepositorio<Usuario> usu = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<UsuarioPerfil> upe = new EfRepositorio<UsuarioPerfil>(ctx);
        //            IRepositorio<GrupoTrabajoUsuario> grt = new EfRepositorio<GrupoTrabajoUsuario>(ctx);
        //            IRepositorio<Usuario> jefe = new EfRepositorio<Usuario>(ctx);

        //            //var lista = (from a in per.Table
        //            //             join b in reg.Table on a.PeriodoId equals b.PeriodoId
        //            //             join c in usu.Table on b.UsuarioId equals c.UsuarioId
        //            //             join d in grt.Table on c.UsuarioId equals d.UsuarioId
        //            //             join e in jefe.Table on d.UsuarioPadreId equals e.UsuarioId
        //            //             where
        //            //             e.FlagActivo == true &&
        //            //             e.FlagEliminado == false &&
        //            //             d.UsuarioPadreId != null
        //            //             //b.EstadoRegistroHoraId == (int)EstadoRegistroHoras.Vencido
        //            //             select new
        //            //             {
        //            //                 a.PeriodoId,
        //            //                 a.FechaInicio,
        //            //                 a.FechaFin,
        //            //                 a.NroSemana,
        //            //                 a.Anio,
        //            //                 b.RegistroId,
        //            //                 b.UsuarioId,
        //            //                 b.EstadoRegistroHoraId,
        //            //                 TotalPendientesAprobar = b.EstadoRegistroHoraId == (int)EstadoRegistroHoras.PendienteAprobación ? 1 : 0,
        //            //                 c.Nombres,
        //            //                 c.ApellidoPaterno,
        //            //                 c.ApellidoMaterno,
        //            //                 c.CorreoElectronico,
        //            //                 JefeId = d.UsuarioPadreId,
        //            //                 Jefe = e.Nombres + " " + e.ApellidoPaterno + " " + e.ApellidoMaterno,
        //            //                 JefeCorreoElectronico = e.CorreoElectronico
        //            //             });


        //            var lista = (from a in usu.Table
        //                         join b in upe.Table on a.UsuarioId equals b.UsuarioId
        //                         where b.PerfilId == (int)Perfiles.Aprobador &&
        //                         a.FlagActivo == true &&
        //                         a.FlagEliminado == false &&
        //                         b.FlagActivo == true &&
        //                         b.FlagEliminado == false
        //                         select new
        //                         {
        //                             a.UsuarioId,
        //                             a.Codigo,
        //                             a.CorreoElectronico,
        //                             a.ApellidoPaterno,
        //                             a.ApellidoMaterno,
        //                             a.Nombres
        //                         });

        //            var lst = lista.ToList().Select(p => new Usuario()
        //            {
        //                UsuarioId = p.UsuarioId,
        //                CorreoElectronico = p.CorreoElectronico,
        //                ApellidoPaterno = p.ApellidoPaterno,
        //                ApellidoMaterno = p.ApellidoMaterno,
        //                Nombres = p.Nombres
        //            }).ToList(); 
        //            return lst;
        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorPeriodo
        //                  , "Error en el metodo:ListarUsuariosAprobadores."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override List<Usuario> ListarUsuariosVencidosObservados()
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            IRepositorio<Registro> reg = new EfRepositorio<Registro>(ctx);
        //            IRepositorio<Usuario> usu = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<GrupoTrabajoUsuario> grt = new EfRepositorio<GrupoTrabajoUsuario>(ctx);
        //            IRepositorio<RegistroEstadoEnvio> rege = new EfRepositorio<RegistroEstadoEnvio>(ctx);
        //            IRepositorio<Usuario> jefe = new EfRepositorio<Usuario>(ctx);

        //            var lista = (from a in grt.Table
        //                         join b in usu.Table on new { UsuarioId = (int)a.UsuarioId, UsuarioPadreId = a.UsuarioPadreId > 0 } equals new { b.UsuarioId, UsuarioPadreId = true }
        //                         join c in jefe.Table on a.UsuarioPadreId equals c.UsuarioId
        //                         join d in reg.Table on b.UsuarioId equals d.UsuarioId into p1
        //                         from q1 in p1.DefaultIfEmpty()
        //                         join e in rege.Table on q1.RegistroId equals e.RegistroId into p2
        //                         from q2 in p2.DefaultIfEmpty()
        //                         where
        //                         q2.EstadoEnvio == (int)TipoEnvio.Vencido
        //                         select new
        //                         {
        //                             b.UsuarioId,
        //                             b.ApellidoPaterno,
        //                             b.ApellidoMaterno,
        //                             b.Nombres,
        //                             b.CorreoElectronico,
        //                             JefeId = c.UsuarioId,
        //                             ApellidoPaternoJefe = c.ApellidoPaterno,
        //                             ApellidoMaternoJefe = c.ApellidoMaterno,
        //                             NombresJefe = c.Nombres,
        //                             CorreoElectronicoJefe = c.CorreoElectronico,
        //                             EstadoEnvio = q2 == null ? default(int?) : q2.EstadoEnvio,
        //                             CicloEvaluacion = q2 == null ? default(int?) : q2.CicloEvaluacion,
        //                             RegistroEstadoEnvioId = q2 == null ? default(int?) : q2.RegistroEstadoEnvioId,

        //                         });

        //            var listaVencidasNuevas = lista.ToList().Where(p => p.CicloEvaluacion == 1).GroupBy(m => new
        //            {
        //                m.UsuarioId,
        //                m.ApellidoPaterno,
        //                m.ApellidoMaterno,
        //                m.Nombres,
        //                m.CorreoElectronico,
        //                m.JefeId,
        //                m.ApellidoPaternoJefe,
        //                m.ApellidoMaternoJefe,
        //                m.NombresJefe,
        //                m.CorreoElectronicoJefe
        //            }).Select(w => new Usuario()
        //            {
        //                UsuarioId = w.Key.UsuarioId,
        //                ApellidoPaterno = w.Key.ApellidoPaterno,
        //                ApellidoMaterno = w.Key.ApellidoMaterno,
        //                Nombres = w.Key.Nombres,
        //                CorreoElectronico = w.Key.CorreoElectronico,
        //                JefeId = w.Key.JefeId,
        //                TotalVencidasNuevas = w.Count()
        //            }).ToList();

        //            var listaVencidasObservadas = lista.ToList().Where(p => p.CicloEvaluacion > 1).GroupBy(m => new
        //            {
        //                m.UsuarioId,
        //                m.ApellidoPaterno,
        //                m.ApellidoMaterno,
        //                m.Nombres,
        //                m.CorreoElectronico,
        //                m.JefeId,
        //                m.ApellidoPaternoJefe,
        //                m.ApellidoMaternoJefe,
        //                m.NombresJefe,
        //                m.CorreoElectronicoJefe
        //            }).Select(w => new Usuario()
        //            {
        //                UsuarioId = w.Key.UsuarioId,
        //                ApellidoPaterno = w.Key.ApellidoPaterno,
        //                ApellidoMaterno = w.Key.ApellidoMaterno,
        //                Nombres = w.Key.Nombres,
        //                CorreoElectronico = w.Key.CorreoElectronico,
        //                JefeId = w.Key.JefeId,
        //                TotalVencidasNuevas = w.Count()
        //            }).ToList();


        //            listaVencidasNuevas.AddRange(listaVencidasObservadas);

        //            return listaVencidasNuevas;
        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorPeriodo
        //                  , "Error en el metodo:ListarUsuariosVencidosObservados."
        //                  , new object[] { null });
        //        }
        //    }
        //}

        //public override List<Usuario> ListarPeriodoPorVencer()
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {


        //            IRepositorio<Periodo> per = new EfRepositorio<Periodo>(ctx);
        //            IRepositorio<Registro> reg = new EfRepositorio<Registro>(ctx);
        //            IRepositorio<Usuario> usu = new EfRepositorio<Usuario>(ctx);
        //            IRepositorio<UsuarioPerfil> upe = new EfRepositorio<UsuarioPerfil>(ctx);
        //            var fechaActualTmp = DateTime.Now;
        //            var fechaActual = new DateTime(fechaActualTmp.Year, fechaActualTmp.Month, fechaActualTmp.Day);

        //            //var listaPorVencer = (from a in per.Table
        //            //                      join b in reg.Table on a.PeriodoId equals b.PeriodoId
        //            //                      join c in usu.Table on b.UsuarioId equals c.UsuarioId
        //            //                      where b.EstadoRegistroHoraId == (int)EstadoRegistroHoras.Nuevo ||
        //            //                      b.EstadoRegistroHoraId == (int)EstadoRegistroHoras.Registrado ||
        //            //                      b.EstadoRegistroHoraId == (int)EstadoRegistroHoras.Observado ||
        //            //                      b.EstadoRegistroHoraId == (int)EstadoRegistroHoras.PendienteAprobación
        //            //                      && fechaActual >= a.FechaInicio && fechaActual <= a.FechaFin

        //            var listaPorVencer = (from a in usu.Table
        //                                  join b in upe.Table on a.UsuarioId equals b.UsuarioId
        //                                  where a.FlagActivo == true &&
        //                                  a.FlagEliminado == false &&
        //                                  b.FlagActivo == true &&
        //                                  b.FlagEliminado == false &&
        //                                  b.PerfilId == (int)Perfiles.Usuario
        //                                  select new
        //                                  {
        //                                      a.Nombres,
        //                                      a.ApellidoPaterno,
        //                                      a.ApellidoMaterno,
        //                                      a.CorreoElectronico
        //                                  }).ToList().Select(m => new Usuario()
        //                                  {
        //                                      Nombres = m.Nombres,
        //                                      ApellidoPaterno = m.ApellidoPaterno,
        //                                      ApellidoMaterno = m.ApellidoMaterno,
        //                                      CorreoElectronico = m.CorreoElectronico
        //                                  }).ToList();
        //            return listaPorVencer;
        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new CosapiException(ExceptionIds.ErrorPeriodo
        //                  , "Error en el metodo:ListarPeriodoPorVencer."
        //                  , new object[] { null });
        //        }
        //    }
        //}
    }
}
