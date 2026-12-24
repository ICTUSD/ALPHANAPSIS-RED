using CLINICA.BancoSangre.Entidades;
using System;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class ReceptorSvc : ServiceProvider
    {
        public abstract List<Receptor> ListarReceptor(string query);
        public abstract List<Receptor> ListarReceptorPruebaCompatibilidad(int? receptorId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<Receptor> ListarReceptor(string codigo, string codigoInterno, string nombres, string histClinica, int? idMedico, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Receptor ObtenerReceptor(int id);
        public abstract FindReceptor DatosReceptor(int tipoDocumento, string nroDoc);
        public abstract Receptor ObtenerReceptorHospital();
        public abstract Receptor ObtenerReceptorSalida(string nroBolsaHemo);
        public abstract ReceptorConsultorio ObtenerReceptorConsultorio(int id);
        public abstract List<ReceptorConsultorio> ListarConsultaInterna(int id, int page, int rows, out int nroTotalRegistros);
        public abstract void RegistrarReceptor(Receptor receptor);
        public abstract void RegistrarReceptorConsultorio(ReceptorConsultorio receptorConsultorio);
        public abstract void EliminarReceptor(int id, string usuario);
        public abstract void CambiarEstadoReceptor(int id, bool estado, string usuario);
        public abstract bool ValidarCodigoReceptor(string codigo, int idReceptor);
        public abstract List<Receptor> FiltrarReceptor(string query);
        public abstract void RegistrarReceptorMovimiento(ReceptorMovimiento receptorMovimiento);
        public abstract void DevolucionReceptorMovimiento(int receptorId, int almacenRegId, string usuario);
        public abstract List<ReceptorMovimiento> ListarHistoricoSalida(int id, int page, int rows, out int nroTotalRegistros);
        public abstract List<ReceptorMovimiento> ListarHistoricoDevolucion(int id, int page, int rows, out int nroTotalRegistros);
        public abstract List<ReceptorMovimiento> ListarRepSalidaReceptor(int? anio, int? mes, int? receptorId, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<ReceptorMovimiento> ListarRepDevolucionReceptor(int? anio, int? mes, int? receptorId, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Receptor ValidarReceptor(int? tipoDocumento, string numeroDocumento);
        public abstract List<Evaluacion> ListarDonantes(int id, int page, int rows, out int nroTotalRegistros);
        public abstract Receptor ObtenerReceptorInstitucion(int id);
        public abstract void CambioReceptor(int receptorId, string newReceptor);
    }
}
