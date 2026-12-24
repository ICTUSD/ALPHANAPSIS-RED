using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class TipoExclusionProvider : TipoExclusionSvc
    {
        public override List<TipoExclusion> ListarTipoExclusion()
        {
            using (var ctx = new ModelBD())
            {
                try
                {
                    IRepositorio<TipoExclusion> repTipoExclusion = new EfRepositorio<TipoExclusion>(ctx);

                    var lista = (from a in repTipoExclusion.Table
                                 where a.FlagActivo == true
                                 && a.FlagEliminado == false
                                 orderby a.Nombre descending
                                 select new
                                 {
                                     a.TipoExclusionId,
                                     a.Nombre,
                                     a.FlagActivo,
                                     a.FlagEliminado,
                                     a.CreadoPor,
                                     a.FechaCreacion,
                                     a.ModificadoPor,
                                     a.FechaModificacion
                                 }).ToList().Select(a => new TipoExclusion()
                                 {
                                     TipoExclusionId = a.TipoExclusionId,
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
                    throw new ClinicaException(ExceptionIds.ErrorTipoEliminacionH
                          , "Error en el metodo:ListarTipoExclusion."
                          , new object[] { null });
                }
            }
        }
    }
}
