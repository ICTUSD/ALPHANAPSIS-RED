using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class PostulanteSvc : ServiceProvider
    {
        public abstract Evaluacion RegistrarPostulante(Evaluacion evaluacion, List<Protocolo> protocolo, string usuarioActual);
        public abstract Evaluacion RegistrarPostulanteNo(Evaluacion evaluacion, List<Protocolo> protocolo, string usuarioActual);
        public abstract Postulante ObtenerPostulante(int postulanteId);
        public abstract List<Postulante> FiltrarPostulante(string query, int? tipoDocumento);
        public abstract FindPostulante DatosPostulante(int tipoDocumento, string nroDoc);
        public abstract List<Evaluacion> ListarEvaluacionPostulanteADM(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<Evaluacion> ListarEvaluacionPostulante(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<Evaluacion> ListarDonantes(string donante,int? anio, int? mes, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<QryConsultaDonates> ConsultaDonantes(string donante, int? anio, int? mes, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<HistorialClinicoDonante> ListarHistorialClinicoDonante(string numeroDocumento, int page, int rows, out int nroTotalRegistros);
        public abstract List<Evaluacion> ListarCondicionPostulante(int? anio, int? mes, int? dia, int? tipoDonacionId, int? estadoEvalId, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<Evaluacion> ListarMuestrasEvaluadas(int? anio, int? mes, int? dia, int? tipoDonacionId, bool? bMuestra, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<Evaluacion> ListarUnidadesAptas(int? anio, int? mes, int? dia, int? tipoDonacionId, bool? bPrimeraDonacion, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<Evaluacion> ListarDonantesPoReceptor(string receptor, int? anio, int? mes, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<int> ListarAniosEvaluacionesAptas();
        public abstract List<int> ListarMesesEvaluacionesAptas(int? anio);
        public abstract List<Evaluacion> ListarEvaluaciones();
        public abstract List<Evaluacion> ListarHistoricoDonacion(int id, int page, int rows, out int nroTotalRegistros);
        public abstract List<ListaEvaluacionHistorico> ListarHistoricoDonacionDet(int tipoDocId, string nroDoc, int page, int rows, out int nroTotalRegistros);
        public abstract List<ReportePostulantesxEdad> ReporteCodicionPostulante(int? anio, int? mes, int? dia);
        public abstract ReporteEstadisticaPronH ReporteEstadisticaPronH(int? anio, int? mes, int? dia);
        public abstract List<ReporteTendenciaPronH> ObtenerTendenciaPronahebas(int anio, int? mes, int? dia);
        public abstract List<ListaParentesco> ListarTipoParentesco();
    }
}
