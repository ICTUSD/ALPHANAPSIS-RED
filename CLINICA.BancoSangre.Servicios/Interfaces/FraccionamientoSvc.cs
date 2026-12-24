using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic; 

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
   public abstract class FraccionamientoSvc : ServiceProvider
    {
        public abstract List<BSFraccionamiento> ListarFraccionamiento();
        public abstract List<int> ListarAniosFraccionamiento();
        public abstract List<int> ListarMesesFraccionamiento(int? anio);
        public abstract List<BSFraccionamiento> ListarFraccionamiento(int? HemocomponenteId,string estado, int? anio, int? mes, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
    }
}
