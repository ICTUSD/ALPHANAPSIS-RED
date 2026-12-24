using CLINICA.BancoSangre.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CLINICA.BancoSangre.Web
{
    /// <summary>
    /// Relaciona cada acción del sistema con la opción funcional que la habilita.
    /// La autorización se resuelve siempre en el servidor; ocultar menús o tarjetas
    /// es solamente una mejora de interfaz y no sustituye esta validación.
    /// </summary>
    public static class AutorizacionPermisos
    {
        internal const string RutaReceptor = "~/Receptor/ReceptorHD";
        internal const string RutaConsultaDonantes = "~/Postulante/ConsultaDonantes";
        internal const string RutaPostulanteAdm = "~/Postulante/PostulanteADMBS";
        internal const string RutaPostulanteRegistro = "~/Postulante/RegistroPostHD";
        internal const string RutaExtraccion = "~/BSAnalisis/ExtraccionHD";
        internal const string RutaFraccionamiento = "~/BSAnalisis/FraccionamientoHD";
        internal const string RutaAlmacenamiento = "~/BSAnalisis/AlmacenamientoHD";
        internal const string RutaTamizaje = "~/BSAnalisis/TamizajeHD";
        internal const string RutaTamizajeGlobal = "~/BSAnalisis/TamizajeGlobal";
        internal const string RutaCompatibilidad = "~/PruebaCompatibilidad/Index";
        internal const string RutaSalida = "~/BSAnalisis/SalidaHemocomponenteHD";
        internal const string RutaEliminacion = "~/BSAnalisis/EliminaHemocomponente";
        internal const string RutaReingreso = "~/BSAnalisis/ReingresoHemocomponente";
        internal const string RutaAlmacenamientoAdm = "~/BSAnalisis/AlmacenamientoAdminHD";
        internal const string RutaEliminarLote = "~/BSAnalisis/EliminarLoteDonante";
        internal const string RutaImpresionEtiquetas = "~/BSAnalisis/ImpresionEtiquetasLote";
        internal const string RutaSerologia = "~/BSAnalisis/SerologiaHD";
        internal const string RutaIngresoInstitucional = "~/Institucional/IngresoHemo";
        internal const string RutaEgresoInstitucional = "~/Institucional/EgresoHemo";
        internal const string RutaTrazabilidad = "~/Trazabilidad/TrazabilidadHD";
        internal const string RutaEstadisticaPronahebas = "~/Reportes/EstadisticaPronahebas";

        private static readonly Dictionary<string, string> RutasMantenimiento =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Usuario", "~/Mantenimiento/Usuario" },
                { "Cargo", "~/Mantenimiento/Cargo" },
                { "Consultorio", "~/Mantenimiento/Consultorio" },
                { "Especialidad", "~/Mantenimiento/Especialidad" },
                { "EstadoCivil", "~/Mantenimiento/EstadoCivil" },
                { "Factor", "~/Mantenimiento/Factor" },
                { "Frecuencia", "~/Mantenimiento/Frecuencia" },
                { "Grupo", "~/Mantenimiento/Grupo" },
                { "Servicio", "~/Mantenimiento/Servicios" },
                { "TipoDocumento", "~/Mantenimiento/TipoDocumento" },
                { "TipoDonacion", "~/Mantenimiento/TipoDonacion" },
                { "Medico", "~/Mantenimiento/Medico" },
                { "TipoFiliacion", "~/Mantenimiento/TipoFiliacion" },
                { "TipoInstruccion", "~/Mantenimiento/TipoInstruccion" },
                { "TipoPostulante", "~/Mantenimiento/TipoPostulante" },
                { "TipoReposicion", "~/Mantenimiento/TipoReposicion" },
                { "Hemocomponente", "~/Mantenimiento/Hemocomponentes" },
                { "Institucion", "~/Mantenimiento/Institucion" },
                { "TipoEliminacion", "~/Mantenimiento/TipoEliminacion" },
                { "Procedencia", "~/Mantenimiento/Procedencia" }
            };

        private static readonly Dictionary<string, string> RutasReportes =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "ListadoDonantes", "~/Reportes/ListadoDonantes" },
                { "ListarDonantes", "~/Reportes/ListadoDonantes" },
                { "ListadoPostulantesPorReceptor", "~/Reportes/ListadoPostulantesPorReceptor" },
                { "ListarDonantesPorReceptor", "~/Reportes/ListadoPostulantesPorReceptor" },
                { "ListadoHemoComponentesVencidos", "~/Reportes/ListadoHemoComponentesVencidos" },
                { "ListarHemoComponentesVencidos", "~/Reportes/ListadoHemoComponentesVencidos" },
                { "ListadoStockHemoComponentes", "~/Reportes/ListadoStockHemoComponentes" },
                { "ListarStockHemoComponentes", "~/Reportes/ListadoStockHemoComponentes" },
                { "ListadoReceptorSalida", "~/Reportes/ListadoReceptorSalida" },
                { "ListarSalidaReceptor", "~/Reportes/ListadoReceptorSalida" },
                { "ListadoReceptorDevolucion", "~/Reportes/ListadoReceptorDevolucion" },
                { "ListarDevolucionReceptor", "~/Reportes/ListadoReceptorDevolucion" },
                { "ListadoTrazabilidadTamizaje", "~/Reportes/ListadoTrazabilidadTamizaje" },
                { "ListarTrazabilidadTamizaje", "~/Reportes/ListadoTrazabilidadTamizaje" },
                { "ListadoHemocomponentesTransfundidos", "~/Reportes/ListadoHemocomponentesTransfundidos" },
                { "ListarHemocomponentesTransfundidos", "~/Reportes/ListadoHemocomponentesTransfundidos" },
                { "ListadoTrazabilidadHemocomponentes", "~/Reportes/ListadoTrazabilidadHemocomponentes" },
                { "ListarTrazabilidadHemocomponentes", "~/Reportes/ListadoTrazabilidadHemocomponentes" },
                { "ListadoCondicionPostulante", "~/Reportes/ListadoCondicionPostulante" },
                { "ListarCondicionPostulante", "~/Reportes/ListadoCondicionPostulante" },
                { "ListadoMuestrasEvaluadas", "~/Reportes/ListadoMuestrasEvaluadas" },
                { "ListarMuestrasEvaluadas", "~/Reportes/ListadoMuestrasEvaluadas" },
                { "ListadoReactividadMuestras", "~/Reportes/ListadoReactividadMuestras" },
                { "ListarReactividadMuestras", "~/Reportes/ListadoReactividadMuestras" },
                { "ListadoUnidadesAptas", "~/Reportes/ListadoUnidadesAptas" },
                { "ListarUnidadesAptas", "~/Reportes/ListadoUnidadesAptas" },
                { "ListadoUnidadesDespachadas", "~/Reportes/ListadoUnidadesDespachadas" },
                { "ListarUnidadesDespachadas", "~/Reportes/ListadoUnidadesDespachadas" },
                { "ListadoUnidadesEliminadas", "~/Reportes/ListadoUnidadesEliminadas" },
                { "ListarUnidadesEliminadas", "~/Reportes/ListadoUnidadesEliminadas" },
                { "EstadisticaPronahebas", RutaEstadisticaPronahebas },
                { "ObtenerEstadisticaPronahebas", RutaEstadisticaPronahebas },
                { "ObtenerTendenciaPronahebas", RutaEstadisticaPronahebas }
            };

        internal static bool EstaAutorizado(string controlador, string accion, IEnumerable<Opcion> opciones)
        {
            var rutas = new HashSet<string>(
                (opciones ?? Enumerable.Empty<Opcion>())
                    .Where(x => !String.IsNullOrWhiteSpace(x.Url))
                    .Select(x => NormalizarRuta(x.Url)),
                StringComparer.OrdinalIgnoreCase);

            controlador = controlador ?? String.Empty;
            accion = accion ?? String.Empty;

            if (controlador.Equals("Common", StringComparison.OrdinalIgnoreCase))
                return true;

            if (controlador.Equals("Mantenimiento", StringComparison.OrdinalIgnoreCase))
                return AutorizarMantenimiento(accion, rutas);
            if (controlador.Equals("Postulante", StringComparison.OrdinalIgnoreCase))
                return AutorizarPostulante(accion, rutas);
            if (controlador.Equals("Receptor", StringComparison.OrdinalIgnoreCase))
                return AutorizarReceptor(accion, rutas);
            if (controlador.Equals("Trazabilidad", StringComparison.OrdinalIgnoreCase))
            {
                if (accion.Equals("ObtenerDetalleLoteDonante", StringComparison.OrdinalIgnoreCase) ||
                    accion.Equals("ObtenerDetalleTamizaje", StringComparison.OrdinalIgnoreCase))
                    return Tiene(rutas, RutaTrazabilidad, RutaConsultaDonantes, RutaCompatibilidad, RutaReceptor, RutaPostulanteRegistro, RutaPostulanteAdm);
                return Tiene(rutas, RutaTrazabilidad);
            }
            if (controlador.Equals("PruebaCompatibilidad", StringComparison.OrdinalIgnoreCase))
                return Tiene(rutas, RutaCompatibilidad);
            if (controlador.Equals("Institucional", StringComparison.OrdinalIgnoreCase))
                return AutorizarInstitucional(accion, rutas);
            if (controlador.Equals("BSAnalisis", StringComparison.OrdinalIgnoreCase))
                return AutorizarBancoSangre(accion, rutas);
            if (controlador.Equals("Reportes", StringComparison.OrdinalIgnoreCase))
                return AutorizarReportes(accion, rutas);
            if (controlador.Equals("Reporte", StringComparison.OrdinalIgnoreCase))
                return Tiene(rutas, RutaPostulanteRegistro, RutaPostulanteAdm, RutaReceptor, RutaTrazabilidad);

            // Un controlador nuevo debe incorporarse expresamente a esta matriz.
            return false;
        }

        public static bool TieneRuta(IEnumerable<Opcion> opciones, string ruta)
        {
            var rutaNormalizada = NormalizarRuta(ruta);
            return (opciones ?? Enumerable.Empty<Opcion>())
                .Any(x => !String.IsNullOrWhiteSpace(x.Url) &&
                          NormalizarRuta(x.Url).Equals(rutaNormalizada, StringComparison.OrdinalIgnoreCase));
        }

        private static bool AutorizarMantenimiento(string accion, HashSet<string> rutas)
        {
            if (Es(accion, "Bienvenido", "ObtenerResumenDashboard"))
                return true;
            if (Es(accion, "ObtenerExistenciasPorGrupo"))
                return Tiene(rutas, RutaAlmacenamiento);
            if (Es(accion, "ObtenerUsuarioLogueado"))
                return true;
            if (Es(accion, "CentroMantenimiento", "Index", "ObtenerResumenMantenimiento"))
                return rutas.Any(x => x.StartsWith("~/Mantenimiento/", StringComparison.OrdinalIgnoreCase));
            if (Es(accion, "CambiarEstado", "CambiarContrasena"))
                return Tiene(rutas, "~/Mantenimiento/Usuario");

            foreach (var item in RutasMantenimiento.OrderByDescending(x => x.Key.Length))
            {
                if (accion.IndexOf(item.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                    return Tiene(rutas, item.Value);
            }
            return false;
        }

        private static bool AutorizarPostulante(string accion, HashSet<string> rutas)
        {
            if (Es(accion, "ConsultaDonantes", "ListarConsultaDonantes", "TrazabilidadDonanteDetalle", "ListarTrazabilidadDonante", "ListarHemocomponentesDonante", "ListarHistorialClinicoDonante"))
                return Tiene(rutas, RutaConsultaDonantes);
            if (accion.IndexOf("ADM", StringComparison.OrdinalIgnoreCase) >= 0)
                return Tiene(rutas, RutaPostulanteAdm);
            if (Es(accion, "Registro", "RegistroPost", "RegistroPostHD", "Registro2018", "PostulanteEGB", "ListarEvaluacionPostulante"))
                return Tiene(rutas, RutaPostulanteRegistro);

            return Tiene(rutas, RutaPostulanteRegistro, RutaPostulanteAdm);
        }

        private static bool AutorizarReceptor(string accion, HashSet<string> rutas)
        {
            if (accion.Equals("ReceptorHD", StringComparison.OrdinalIgnoreCase) ||
                accion.Equals("Index", StringComparison.OrdinalIgnoreCase))
                return Tiene(rutas, RutaReceptor);

            var esConsulta = accion.StartsWith("Listar", StringComparison.OrdinalIgnoreCase) ||
                             accion.StartsWith("Obtener", StringComparison.OrdinalIgnoreCase);

            return esConsulta
                ? Tiene(rutas, RutaReceptor, RutaTrazabilidad)
                : Tiene(rutas, RutaReceptor);
        }

        private static bool AutorizarInstitucional(string accion, HashSet<string> rutas)
        {
            if (accion.IndexOf("Ingreso", StringComparison.OrdinalIgnoreCase) >= 0)
                return Tiene(rutas, RutaIngresoInstitucional);
            if (accion.IndexOf("Egreso", StringComparison.OrdinalIgnoreCase) >= 0)
                return Tiene(rutas, RutaEgresoInstitucional);
            return false;
        }

        private static bool AutorizarReportes(string accion, HashSet<string> rutas)
        {
            string ruta;
            if (RutasReportes.TryGetValue(accion, out ruta))
                return Tiene(rutas, ruta);
            if (accion.Equals("Index", StringComparison.OrdinalIgnoreCase))
                return rutas.Any(x => x.StartsWith("~/Reportes/", StringComparison.OrdinalIgnoreCase));
            return false;
        }

        private static bool AutorizarBancoSangre(string accion, HashSet<string> rutas)
        {
            if (Es(accion, "Extraccion", "ExtraccionEGB", "ExtraccionHD", "ListarPruebaPostulante", "RegistrarPruebas",
                "ListarAnalisisPostulante", "RegistrarAnalisisExtraccion", "ObtenerCorrelativoLote", "ObtenerCorrelativoLoteHD",
                "ObtenerBarcodeNroLote", "ValidarNroLoteGenerado", "EliminarExtraccion"))
                return Tiene(rutas, RutaExtraccion);

            if (Es(accion, "Fraccionamiento", "FraccionamientoHD", "ListarFraccionamientoPostulante", "ListarHemoFraccionamiento",
                "RegistrarHemoFraccionamiento", "EliminarFraccionamientoHemo"))
                return Tiene(rutas, RutaFraccionamiento);

            if (Es(accion, "TamizajeGlobal", "ListarTamizajePostulanteGlobal"))
                return Tiene(rutas, RutaTamizajeGlobal);
            if (Es(accion, "Tamizaje", "TamizajeHD", "ListarTamizajePostulante", "RegistrarAnalisisTamizaje"))
                return Tiene(rutas, RutaTamizaje);

            if (Es(accion, "AlmacenamientoAdmin", "AlmacenamientoAdminHD", "ListarAlmacenamientoPostulanteAdm",
                "ListarHemoAdmAlmacenar", "RegistrarHemoAdmAlmacenamiento", "RegistrarHemoAdmAlmacenamientoHD"))
                return Tiene(rutas, RutaAlmacenamientoAdm);

            if (Es(accion, "ListarAlmacenamientoPostulante"))
                return Tiene(rutas, RutaAlmacenamiento, RutaAlmacenamientoAdm, RutaSerologia);

            if (Es(accion, "Almacenamiento", "AlmacenamientoHD", "ListarHemoAlmacenar",
                "RegistrarHemoAlmacenamiento", "RegistrarHemoAlmacenamientoHD", "RegistroCrioPrecipitado",
                "ListarHemoPlasmaAlmacenado", "ListarHemoCrioAlmacenar", "ValidarPlasmaAlmacenado", "RegistrarCrioAlmacen"))
                return Tiene(rutas, RutaAlmacenamiento);

            if (Es(accion, "ListarHemoAlmacenado", "ObetnerHemoAlmacenados"))
                return Tiene(rutas, RutaSalida, RutaEliminacion, RutaReingreso, RutaCompatibilidad, RutaEgresoInstitucional);

            if (Es(accion, "SalidaHemocomponente", "SalidaHemocomponenteHD",
                "AgregarHemoSalidaLista", "AgregarHemoSalida", "QuitarHemoSalida", "RegistrarHemoSalidaAlmacen",
                "ObtenerReceptorHospital", "ObtenerReceptorSalida", "ObtenerDatosProfesionalRecepcion",
                "FiltrarDiagnosticosSalida", "ValidarNroBolsaAptoDonante"))
                return Tiene(rutas, RutaSalida);

            if (Es(accion, "EliminaHemocomponente", "AgregarHemoElimina", "AgregarHemoEliminaLista", "QuitarHemoElimina",
                "RegistrarHemoEliminaAlmacenTotal", "RegistrarHemoEliminaAlmacen", "RegistrarHemoEliminaFracc",
                "RegistrarHemoFraccionado", "ObtenerHemoEliminado"))
                return Tiene(rutas, RutaEliminacion);

            if (Es(accion, "ReingresoHemocomponente", "AgregarHemoReingreso", "AgregarHemoReingresoLista", "QuitarHemoReingreso",
                "RegistrarHemoReingresoAlmacen"))
                return Tiene(rutas, RutaReingreso);

            if (Es(accion, "EliminarLoteDonante", "ListarEvaluacionDonante", "ValidarEvaluacionAlm", "EliminaEvaluacionLote"))
                return Tiene(rutas, RutaEliminarLote);
            if (Es(accion, "ImpresionEtiquetasLote", "ListarEtiquetasLote"))
                return Tiene(rutas, RutaImpresionEtiquetas);
            if (Es(accion, "SerologiaHD", "RegistrarSerologiaHD"))
                return Tiene(rutas, RutaSerologia);
            if (Es(accion, "RegistrarHemoEgresoInstitucion"))
                return Tiene(rutas, RutaEgresoInstitucional);
            if (Es(accion, "ObtenerHemoSalidaReceptor"))
                return Tiene(rutas, RutaSalida, RutaTrazabilidad);

            if (accion.StartsWith("ObtenerBarcode", StringComparison.OrdinalIgnoreCase) ||
                Es(accion, "RegistrarBarcode", "ObtenerAnalisis", "ObtenerAnalisisEvaluacion", "Index"))
            {
                return Tiene(rutas, RutaExtraccion, RutaFraccionamiento, RutaAlmacenamiento, RutaTamizaje,
                    RutaTamizajeGlobal, RutaSalida, RutaEliminacion, RutaReingreso, RutaAlmacenamientoAdm,
                    RutaEliminarLote, RutaImpresionEtiquetas, RutaSerologia, RutaIngresoInstitucional, RutaEgresoInstitucional,
                    RutaCompatibilidad, RutaPostulanteRegistro, RutaPostulanteAdm);
            }

            return false;
        }

        private static bool Tiene(HashSet<string> rutas, params string[] requeridas)
        {
            return requeridas.Any(ruta => rutas.Contains(NormalizarRuta(ruta)));
        }

        private static bool Es(string accion, params string[] nombres)
        {
            return nombres.Any(nombre => accion.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        private static string NormalizarRuta(string ruta)
        {
            if (String.IsNullOrWhiteSpace(ruta)) return String.Empty;

            var resultado = ruta.Trim().Replace('\\', '/');
            if (resultado.StartsWith("/", StringComparison.Ordinal))
                resultado = "~" + resultado;
            if (!resultado.StartsWith("~/", StringComparison.Ordinal))
                resultado = "~/" + resultado.TrimStart('~', '/');

            return resultado.TrimEnd('/');
        }
    }
}
