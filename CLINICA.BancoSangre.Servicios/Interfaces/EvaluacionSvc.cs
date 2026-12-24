using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;
using System;
namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class EvaluacionSvc : ServiceProvider
    {
        public abstract void ActualizarTipoEvaluacion(int evaluacionId, string usuarioActual, int? tipoEvaluacionId, DateTime? fechaTipoEvaluacion, string numeroLoteCandidato, string numeroLoteDonante, bool cambioLote);
        public abstract void ActualizarTipoEvaluacionEGB(int evaluacionId, string usuarioActual, int? tipoEvaluacionId, DateTime? fechaTipoEvaluacion, string numeroLoteCandidato, string numeroLoteDonante, bool cambioLote);
        //public abstract void ActualizarNumeroLoteDonante(int evaluacionId, string usuarioActual, string numeroLoteDonante);
        public abstract void EliminarEvaluacion(int evaluacionId, string usuarioActual);
        //public abstract Evaluacion ObtenerUltimaEvaluacion();
        public abstract Evaluacion ObtenerEvaluacion(int evaluacionId);
        public abstract Evaluacion ObtenerEvaluacion_x_Bolsa(string numeroBolsa);
        public abstract UltimaEvaluacionInfo ObtenerUltimaEvaluacion(int TipoDocumentoId, string NumeroDocumento);
        public abstract Evaluacion ObtenerDatosExclusion(int? evaluacionId);
        public abstract QryMensajeExclusion ObtenerMensajeExclusion(int posId);
        public abstract QryInfoExclusion ObtenerInfoExclusion(int tipoDoc, string nroDoc);
        public abstract DescarteDonacionInfo ObtenerDescarteDonacion(int evaluacionId);
        public abstract DescarteDonacionInfo ObtenerAlertaDescarteDonacion(int tipoDocumentoId, string numeroDocumento);
        public abstract void RegistrarDescarteDonacion(int evaluacionId, int nivelId, string observacion, string usuarioActual);
    }
}
