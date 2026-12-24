using CLINICA.BancoSangre.Datos;
using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CLINICA.BancoSangre.Servicios.Bussiness
{
    public class DashboardProvider : DashboardSvc
    {
        private static readonly string[] GruposSanguineos = { "O+", "O-", "A+", "A-", "B+", "B-", "AB+", "AB-" };

        public override Dictionary<string, int> ObtenerResumenMantenimiento()
        {
            using (var ctx = new ModelBD())
            {
                return new Dictionary<string, int>
                {
                    { "Usuario", ContarActivos<Usuario>(ctx) },
                    { "Cargo", ContarActivos<Cargo>(ctx) },
                    { "CentroSalud", ContarActivos<CentroSalud>(ctx) },
                    { "Consultorio", ContarActivos<Consultorio>(ctx) },
                    { "Especialidad", ContarActivos<Especialidad>(ctx) },
                    { "Servicios", ContarActivos<Servicio>(ctx) },
                    { "Medico", ContarActivos<Medico>(ctx) },
                    { "Institucion", ContarActivos<Institucion>(ctx) },
                    { "Procedencia", ContarActivos<Procedencia>(ctx) },
                    { "EstadoCivil", ContarActivos<EstadoCivil>(ctx) },
                    { "TipoDocumento", ContarActivos<TipoDocumento>(ctx) },
                    { "TipoInstruccion", ContarActivos<TipoInstruccion>(ctx) },
                    { "TipoFiliacion", ContarActivos<TipoFiliacion>(ctx) },
                    { "TipoPostulante", ContarActivos<TipoPostulante>(ctx) },
                    { "TipoDonante", ContarActivos<TipoDonante>(ctx) },
                    { "TipoDonacion", ContarActivos<TipoDonacion>(ctx) },
                    { "TipoReposicion", ContarActivos<TipoReposicion>(ctx) },
                    { "Grupo", ContarActivos<Grupo>(ctx) },
                    { "Factor", ContarActivos<Factor>(ctx) },
                    { "Frecuencia", ContarActivos<Frecuencia>(ctx) },
                    { "Hemocomponentes", ContarActivos<Hemocomponente>(ctx) },
                    { "Prueba", ContarActivos<Prueba>(ctx) },
                    { "TipoEliminacion", ContarActivos<TipoEliminacionH>(ctx) }
                };
            }
        }

        private static int ContarActivos<T>(ModelBD ctx) where T : EntidadBase
        {
            return ctx.Set<T>().Count(x => x.FlagActivo && !x.FlagEliminado);
        }

        /// <summary>
        /// Devuelve las unidades con stock disponible y vigencia activa, agrupadas
        /// por grupo y factor sanguíneo. Es una fotografía actual de almacén;
        /// no representa producción acumulada de un período PRONAHEBAS.
        /// </summary>
        public override DashboardStockSummary ObtenerExistenciasPorGrupo(int? hemocomponenteId, DateTime fechaConsulta)
        {
            using (var ctx = new ModelBD())
            {
                var limiteVigencia = fechaConsulta.Date.AddHours(23).AddMinutes(59);
                var registros = (from almacen in ctx.Set<AlmacenRegistro>()
                                 join fraccionamiento in ctx.Set<BSFraccionamiento>() on almacen.BSFraccionamientoId equals fraccionamiento.BSFraccionamientoId
                                 join evaluacion in ctx.Set<Evaluacion>() on almacen.EvaluacionId equals evaluacion.EvaluacionId
                                 join postulante in ctx.Set<Postulante>() on evaluacion.PostulanteId equals postulante.PostulanteId
                                 join grupo in ctx.Set<Grupo>() on postulante.GrupoId equals grupo.GrupoId
                                 join factor in ctx.Set<Factor>() on postulante.FactorId equals factor.FactorId
                                 where almacen.FlagActivo && !almacen.FlagEliminado &&
                                       evaluacion.FlagActivo && !evaluacion.FlagEliminado &&
                                       almacen.Stock.HasValue && almacen.Stock.Value > 0 &&
                                       almacen.BSAnalisisId == fraccionamiento.BSAnalisisId &&
                                       evaluacion.BSAnalisisId == fraccionamiento.BSAnalisisId &&
                                       fraccionamiento.FechaVencimiento.HasValue && fraccionamiento.FechaVencimiento.Value >= limiteVigencia &&
                                       (!hemocomponenteId.HasValue || fraccionamiento.HemocomponenteId == hemocomponenteId.Value)
                                 select new
                                 {
                                     Grupo = grupo.Nombre,
                                     Factor = factor.Nombre
                                 }).ToList();

                var totales = registros
                    .Select(x => new { Etiqueta = ObtenerEtiquetaGrupoSanguineo(x.Grupo, x.Factor), Cantidad = 1m })
                    .Where(x => !String.IsNullOrWhiteSpace(x.Etiqueta))
                    .GroupBy(x => x.Etiqueta, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(x => x.Key, x => x.Sum(item => item.Cantidad), StringComparer.OrdinalIgnoreCase);

                return new DashboardStockSummary
                {
                    FechaConsulta = fechaConsulta,
                    HemocomponenteId = hemocomponenteId,
                    Grupos = GruposSanguineos.Select(etiqueta => new DashboardStockGroup
                    {
                        Etiqueta = etiqueta,
                        Cantidad = totales.ContainsKey(etiqueta) ? totales[etiqueta] : 0
                    }).ToList(),
                    Hemocomponentes = ctx.Set<Hemocomponente>()
                        .Where(x => x.FlagActivo && !x.FlagEliminado)
                        .OrderBy(x => x.Nombre)
                        .Select(x => new DashboardOption { Id = x.HemocomponenteId, Nombre = x.Nombre })
                        .ToList()
                };
            }
        }

        private static string ObtenerEtiquetaGrupoSanguineo(string grupo, string factor)
        {
            var grupoNormalizado = (grupo ?? String.Empty).Trim().ToUpperInvariant().Replace("GRUPO", String.Empty).Trim();
            var factorNormalizado = (factor ?? String.Empty).Trim().ToUpperInvariant();
            string letraGrupo;

            if (grupoNormalizado.Contains("AB"))
            {
                letraGrupo = "AB";
            }
            else if (grupoNormalizado == "A" || grupoNormalizado.StartsWith("A "))
            {
                letraGrupo = "A";
            }
            else if (grupoNormalizado == "B" || grupoNormalizado.StartsWith("B "))
            {
                letraGrupo = "B";
            }
            else if (grupoNormalizado == "O" || grupoNormalizado == "0" || grupoNormalizado.StartsWith("O "))
            {
                letraGrupo = "O";
            }
            else
            {
                return String.Empty;
            }

            if (factorNormalizado.Contains("NEG") || factorNormalizado.Contains("-"))
            {
                return letraGrupo + "-";
            }

            return factorNormalizado.Contains("POS") || factorNormalizado.Contains("+") ? letraGrupo + "+" : String.Empty;
        }

        public override DashboardSummary ObtenerResumen(DateTime desde, DateTime hasta)
        {
            using (var ctx = new ModelBD())
            {
                var evaluaciones = ctx.Set<Evaluacion>().Where(x => x.FlagActivo && !x.FlagEliminado);
                var analisis = ctx.Set<BSAnalisis>().Where(x => x.FlagActivo && !x.FlagEliminado);

                var compatibilidadPendientes = ctx.Set<PruebaCompatibilidad>().Count(x =>
                    x.FlagActivo && !x.FlagEliminado &&
                    !x.TarjetaLiss.HasValue && !x.Salina.HasValue &&
                    !x.Termica.HasValue && !x.Coombs.HasValue);
                var receptoresHoy = ctx.Set<Receptor>().Count(x =>
                    x.FlagActivo && !x.FlagEliminado &&
                    x.FechaCreacion >= desde && x.FechaCreacion < hasta);

                return new DashboardSummary
                {
                    DonantesHoy = evaluaciones.Count(x =>
                        x.TipoEvaluacionId == (int)TipoEvaluacion.Donante &&
                        x.FechaCreacion >= desde && x.FechaCreacion < hasta),
                    // Misma bandeja de TamizajeHD, acotada a las extracciones del día.
                    TamizajesPendientes = evaluaciones.Count(x =>
                        x.PostulanteId.HasValue &&
                        x.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                        x.InstitucionId == null &&
                        x.MostrarTamizaje &&
                        x.BSAnalisisId.HasValue &&
                        analisis.Any(a =>
                            a.BSAnalisisId == x.BSAnalisisId.Value &&
                            a.FechaExtraccion.HasValue &&
                            a.FechaExtraccion.Value >= desde && a.FechaExtraccion.Value < hasta &&
                            !a.FechaTamizaje.HasValue)),
                    AlmacenamientosHoy = ctx.Set<AlmacenRegistro>()
                        .Where(x => x.FlagActivo && !x.FlagEliminado &&
                                    x.FechaCreacion >= desde && x.FechaCreacion < hasta &&
                                    x.BSAnalisisId.HasValue)
                        .Select(x => x.BSAnalisisId.Value)
                        .Distinct()
                        .Count(),
                    ReceptoresHoy = receptoresHoy,
                    FraccionamientoHoy = analisis.Count(x =>
                        x.FechaFracciona.HasValue &&
                        x.FechaFracciona.Value >= desde && x.FechaFracciona.Value < hasta),
                    CompatibilidadesHoy = ctx.Set<PruebaCompatibilidad>().Count(x =>
                        x.FlagActivo && !x.FlagEliminado &&
                        x.FechaCreacion >= desde && x.FechaCreacion < hasta),
                    PostulantesHoy = evaluaciones.Count(x =>
                        x.PostulanteId.HasValue &&
                        x.FechaCreacion >= desde && x.FechaCreacion < hasta),
                    // Misma bandeja de Extracción: unidades aptas del día que aún no tienen
                    // resultado de tamizaje. Se cuenta una unidad, no sus hemocomponentes.
                    ExtraccionesPendientes = evaluaciones.Count(x =>
                        x.PostulanteId.HasValue &&
                        x.EstadoEvaluacionId == (int)EstadoEvaluacion.Apto &&
                        x.TipoEvaluacionId == (int)TipoEvaluacion.Donante &&
                        x.MostrarExtraccion &&
                        x.FechaCreacion >= desde && x.FechaCreacion < hasta &&
                        (!x.BSAnalisisId.HasValue || !analisis.Any(a =>
                            a.BSAnalisisId == x.BSAnalisisId.Value &&
                            !a.TamizajeApto.HasValue))),
                    // La primera versión de Trazabilidad parte del flujo de receptores.
                    // Al independizarse el módulo, este indicador podrá usar su propia fuente.
                    TrazabilidadHoy = receptoresHoy,
                    SalidasHoy = ctx.Set<AlmacenMovimiento>().Count(x =>
                        x.FlagActivo && !x.FlagEliminado &&
                        x.TipoAlmacenMovimientoId == (int)TipoAlmacenMovimiento.Salida &&
                        x.FechaMovimiento.HasValue &&
                        x.FechaMovimiento.Value >= desde && x.FechaMovimiento.Value < hasta),
                    BandejaEvaluacion = evaluaciones.Count(x =>
                        x.PostulanteId.HasValue && x.EstadoEvaluacionId == null),
                    BandejaLiberacion = analisis.Count(x => x.TamizajeApto == true && !x.Almacenado),
                    BandejaCompatibilidad = compatibilidadPendientes
                };
            }
        }
    }
}
