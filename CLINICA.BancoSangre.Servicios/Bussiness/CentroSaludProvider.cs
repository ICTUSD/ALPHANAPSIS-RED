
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
    public class CentroSaludProvider : CentroSaludSvc
    {
        public override List<CentroSalud> ListarCentroSalud(string codigo, string nombre, int? tipoCentroSaludId, bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<CentroSalud> rep = new EfRepositorio<CentroSalud>(ctx);
                    IRepositorio<TipoCentroSalud> rep2 = new EfRepositorio<TipoCentroSalud>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep2.Table on a.TipoCentroSaludId equals b.TipoCentroSaludId
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where (estado==null || a.FlagActivo == estado)
                                 && a.FlagEliminado == false
                                 && (string.IsNullOrEmpty(nombre) && string.IsNullOrEmpty(codigo)
                                     || (!string.IsNullOrEmpty(nombre) && a.Nombre.ToUpper().Contains(nombre.ToUpper()))
                                     || (!string.IsNullOrEmpty(codigo) && (c.Prefijo + c.Ceros + c.Valor.ToString()).ToUpper().Contains(codigo.ToUpper())))
                                 && (tipoCentroSaludId==null || a.TipoCentroSaludId == tipoCentroSaludId)
                                 orderby a.Nombre ascending
                                 select new
                                 {
                                     a.CentroSaludId,
                                     a.Nombre,
                                     a.Direccion,
                                     a.Telefono,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.TipoCentroSaludId,
                                     NombreTipoCentroSalud=b.Nombre,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });

                    nroTotalRegistros = lista.Count(); 
                    lista = lista.Skip((page - 1) * rows).Take(rows);

                    var listaFinal = (from a in lista.ToList()
                                      select new CentroSalud()
                                      {
                                           CentroSaludId=a.CentroSaludId,
                                          Nombre=a.Nombre,
                                          Direccion=a.Direccion,
                                          Telefono=a.Telefono,
                                          FlagActivo=a.FlagActivo,
                                          FlagEliminado=a.FlagEliminado,
                                          TipoCentroSaludId=a.TipoCentroSaludId,
                                          TipoCentroSalud = new TipoCentroSalud() {
                                              TipoCentroSaludId = a.TipoCentroSaludId,
                                              Nombre = a.NombreTipoCentroSalud
                                          },
                                       Correlativo = new Correlativo() {
                                           CorrelativoId = a.CorrelativoId,
                                           Prefijo = a.Prefijo,
                                           Ceros= a.Ceros,
                                           Valor = a.Valor
                                       }
                                      }).ToList();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ListarCentroSalud."
                          , new object[] { null });
                }
            }
        }
        public override CentroSalud ObtenerCentroSalud(int id)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<CentroSalud> rep = new EfRepositorio<CentroSalud>(ctx);
                    IRepositorio<TipoCentroSalud> rep2 = new EfRepositorio<TipoCentroSalud>(ctx);
                    IRepositorio<Correlativo> rep3 = new EfRepositorio<Correlativo>(ctx);

                    var lista = (from a in rep.Table
                                 join b in rep2.Table on a.TipoCentroSaludId equals b.TipoCentroSaludId
                                 join c in rep3.Table on a.CorrelativoId equals c.CorrelativoId
                                 where  a.CentroSaludId == id
                                 select new
                                 {
                                     a.CentroSaludId,
                                     a.Nombre,
                                     a.Direccion,
                                     a.Telefono,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     b.TipoCentroSaludId,
                                     NombreTipoCentroSalud = b.Nombre,
                                     c.CorrelativoId,
                                     c.Prefijo,
                                     c.Ceros,
                                     c.Valor
                                 });
                     
                    var listaFinal = (from a in lista.ToList()
                                      select new CentroSalud()
                                      {
                                          CentroSaludId = a.CentroSaludId,
                                          Nombre = a.Nombre,
                                          Direccion = a.Direccion,
                                          Telefono = a.Telefono,
                                          FlagActivo = a.FlagActivo,
                                          FlagEliminado = a.FlagEliminado,
                                          TipoCentroSaludId = a.TipoCentroSaludId,
                                          TipoCentroSalud = new TipoCentroSalud()
                                          {
                                              TipoCentroSaludId = a.TipoCentroSaludId,
                                              Nombre = a.NombreTipoCentroSalud
                                          },
                                          Correlativo = new Correlativo()
                                          {
                                              CorrelativoId = a.CorrelativoId,
                                              Prefijo = a.Prefijo,
                                              Ceros = a.Ceros,
                                              Valor = a.Valor
                                          }
                                      }).FirstOrDefault();

                    return listaFinal;

                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:ObtenerCentroSalud."
                          , new object[] { null });
                }
            }
        }
        public override void RegistrarCentroSalud(CentroSalud objCentroSalud)
        { 
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<CentroSalud> rep = new EfRepositorio<CentroSalud>(ctx);

                    if (objCentroSalud.CentroSaludId == 0)
                    {
                        rep.Insert(objCentroSalud);

                    }
                    else {
                        var centro = rep.GetById(objCentroSalud.CentroSaludId);
                        centro.Nombre = objCentroSalud.Nombre;
                        centro.Direccion = objCentroSalud.Direccion;
                        centro.Telefono = objCentroSalud.Telefono;
                        centro.TipoCentroSaludId = objCentroSalud.TipoCentroSaludId;
                        centro.FechaModificacion = objCentroSalud.FechaModificacion;
                        centro.ModificadoPor = objCentroSalud.ModificadoPor;
                        rep.Update(centro);                       
                    }                     
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:RegistrarCentroSalud."
                          , new object[] { null });
                }
            }
        }
        public override void EliminarCentroSalud(int id, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<CentroSalud> rep = new EfRepositorio<CentroSalud>(ctx);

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
                          , "Error en el metodo:EliminarCentroSalud."
                          , new object[] { null });
                }

            }
        }
        public override void CambiarEstadoCentroSalud(int id, bool estado, string usuario)
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<CentroSalud> rep = new EfRepositorio<CentroSalud>(ctx);

                    var obj = rep.GetById(id);

                    obj.FlagActivo = estado;
                    obj.ModificadoPor = usuario;
                    obj.FechaModificacion = DateTime.Now;
                    rep.Update(obj);
                }
                catch (Exception ex)
                {
                    ExceptionManager.Instance.ManageException(ex);
                    throw new ClinicaException(ExceptionIds.ErrorUsuario
                          , "Error en el metodo:CambiarEstadoCentroSalud."
                          , new object[] { null });
                }

            }
        }
    }
}
