using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class TipoDocumentoSvc : ServiceProvider
    {
        
            public abstract List<TipoDocumento> ListarTipoDocumento(); 
        public abstract List<TipoDocumento> ListarTipoDocumento(string codigo, string nombre,   bool? estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract TipoDocumento ObtenerTipoDocumento(int id);
        public abstract void RegistrarTipoDocumento(TipoDocumento tipoDocumento);
        public abstract void EliminarTipoDocumento(int id, string usuario);
        public abstract void CambiarEstadoTipoDocumento(int id, bool estado, string usuario);
    }
}
