using CLINICA.BancoSangre.Entidades;
using System;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class DashboardSvc : ServiceProvider
    {
        public abstract DashboardSummary ObtenerResumen(DateTime desde, DateTime hasta);
        public abstract DashboardStockSummary ObtenerExistenciasPorGrupo(int? hemocomponenteId, DateTime fechaConsulta);
        public abstract Dictionary<string, int> ObtenerResumenMantenimiento();
    }
}
