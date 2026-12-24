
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
    public class UbigeoProvider : UbigeoSvc
    {
        public override List<Ubigeo> ListarDepartamentoProvinciaDistrito(string query)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Ubigeo> rep = new EfRepositorio<Ubigeo>(ctx);
                    var lista = (from a in rep.Table
                                 where (a.Departamento + a.Provincia + a.Distrito).ToUpper().Contains(query.Trim().ToUpper()) &&
                                 a.Distrito!=""
                                 orderby (a.Departamento + a.Provincia + a.Distrito) ascending
                                 select new
                                 {
                                     a.UbigeoId,
                                     a.Codigo,
                                     a.DepartamentoId,
                                     a.Departamento,
                                     a.Provincia,
                                     a.ProvinciaId,
                                     a.Distrito,
                                     a.DistritoId
                                 });


                    var listaFinal = lista.ToList().GroupBy(m => new
                    {
                        m.DepartamentoId,
                        m.Departamento,
                        m.ProvinciaId,
                        m.Provincia,
                        m.DistritoId,
                        m.Distrito,
                        m.UbigeoId,
                        m.Codigo

                    }).Select(p => new Ubigeo()
                    {
                        Departamento = p.Key.Departamento,
                        DepartamentoId = p.Key.DepartamentoId,
                        Provincia = p.Key.Provincia,
                        ProvinciaId = p.Key.ProvinciaId,
                        Distrito = p.Key.Distrito,
                        DistritoId = p.Key.DistritoId,
                        UbigeoId=p.Key.UbigeoId,
                        Codigo=p.Key.Codigo
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarDepartamentoProvinciaDistrito."
                          , new object[] { null });
                }
            }
        }
        public override List<Ubigeo> ListarDepartamento()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Ubigeo> rep = new EfRepositorio<Ubigeo>(ctx);
                    var lista = (from a in rep.Table
                                 orderby a.DepartamentoId ascending
                                 select new
                                 {
                                     a.UbigeoId,
                                     a.Codigo,
                                     a.DepartamentoId,
                                     a.Departamento
                                 });


                    var listaFinal = lista.ToList().GroupBy(m => new
                    {
                        m.DepartamentoId,
                        m.Departamento

                    }).Select(p => new Ubigeo()
                    {
                        Departamento = p.Key.Departamento,
                        DepartamentoId = p.Key.DepartamentoId
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarDepartamento."
                          , new object[] { null });
                }
            }
        }
        public override List<Ubigeo> ListarProvincia(string departamentoId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Ubigeo> rep = new EfRepositorio<Ubigeo>(ctx);
                    var lista = (from a in rep.Table
                                 where a.DepartamentoId == departamentoId
                                 orderby a.ProvinciaId ascending
                                 select new
                                 {
                                     a.UbigeoId,
                                     a.Codigo,
                                     a.ProvinciaId,
                                     a.Provincia
                                 });


                    var listaFinal = lista.ToList().GroupBy(m => new
                    {
                        m.ProvinciaId,
                        m.Provincia

                    }).Select(p => new Ubigeo()
                    {
                        Provincia = p.Key.Provincia,
                        ProvinciaId = p.Key.ProvinciaId
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarProvincia."
                          , new object[] { null });
                }
            }
        }
        public override List<Ubigeo> ListarDistrito(string departamentoId, string provinciaId)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<Ubigeo> rep = new EfRepositorio<Ubigeo>(ctx);
                    var lista = (from a in rep.Table
                                 where a.DepartamentoId == departamentoId &&
                                 a.ProvinciaId == provinciaId
                                 orderby a.DistritoId ascending
                                 select new
                                 {
                                     a.UbigeoId,
                                     a.Codigo,
                                     a.Distrito,
                                     a.DistritoId
                                 });


                    var listaFinal = lista.ToList().GroupBy(m => new
                    {
                        m.DistritoId,
                        m.Distrito

                    }).Select(p => new Ubigeo()
                    {
                        Distrito = p.Key.Distrito,
                        DistritoId = p.Key.DistritoId
                    }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarDistrito."
                          , new object[] { null });
                }
            }
        }
    }
}
