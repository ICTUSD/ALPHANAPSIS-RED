using System;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Entidades
{
    /// <summary>
    /// Resumen mínimo para los indicadores del panel principal.
    /// No contiene filas ni información personal.
    /// </summary>
    public class DashboardSummary
    {
        public int DonantesHoy { get; set; }
        // Unidades extraídas hoy que todavía requieren registrar tamizaje.
        public int TamizajesPendientes { get; set; }
        public int AlmacenamientosHoy { get; set; }
        public int ReceptoresHoy { get; set; }
        public int FraccionamientoHoy { get; set; }
        public int CompatibilidadesHoy { get; set; }
        public int PostulantesHoy { get; set; }
        // Registros de la bandeja de Extracción pendientes de tamizaje; se cuentan por unidad.
        public int ExtraccionesPendientes { get; set; }
        public int TrazabilidadHoy { get; set; }
        public int SalidasHoy { get; set; }

        public int BandejaEvaluacion { get; set; }
        public int BandejaLiberacion { get; set; }
        public int BandejaCompatibilidad { get; set; }
    }

    /// <summary>
    /// Disponibilidad vigente agrupada por grupo sanguíneo para el panel principal.
    /// </summary>
    public class DashboardStockSummary
    {
        public DashboardStockSummary()
        {
            Grupos = new List<DashboardStockGroup>();
            Hemocomponentes = new List<DashboardOption>();
        }

        public DateTime FechaConsulta { get; set; }
        public int? HemocomponenteId { get; set; }
        public List<DashboardStockGroup> Grupos { get; set; }
        public List<DashboardOption> Hemocomponentes { get; set; }
    }

    public class DashboardStockGroup
    {
        public string Etiqueta { get; set; }
        public decimal Cantidad { get; set; }
    }

    public class DashboardOption
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}
