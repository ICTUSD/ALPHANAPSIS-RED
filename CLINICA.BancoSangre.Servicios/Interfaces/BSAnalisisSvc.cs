using CLINICA.BancoSangre.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class BSAnalisisSvc : ServiceProvider
    {
        #region General
        public abstract List<Evaluacion> ListarTamizajePostulante(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<Evaluacion> ListarTamizajePostulanteGlobal(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<Evaluacion> ListarAnalisisPostulante(int? anio, string nroLote, string nombre, string nroBolsa, string nroFabBolsa, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract Evaluacion ListarAnalisisPostulante(int? anio, string numeroBolsa);
        public abstract void RegistrarPruebaCompatibilidad(PruebaCompatibilidad prueba);
        public abstract void EliminarPruebaCompatibilidad(int id, string usuario);
        public abstract List<TipoReaccionAdversa> ListarTiposReaccionAdversa();
        public abstract void RegistrarReaccionAdversa(int pruebaCompatibilidadId, int tipoReaccionAdversaId, string observacionReaccionAdversa, string usuario);
        public abstract PruebaCompatibilidad ValidarPruebaCompatibilidad(int idReceptor, int idBsAnalisis, int idHemo);
        public abstract List<PruebaCompatibilidad> ListarPruebasCompatibilidad(int id, int page, int rows, out int nroTotalRegistros);
        public abstract List<PruebaCompatibilidad> ListarUltimasPruebasCompatibilidad(int? receptorId, string busquedaGeneral, int page, int rows, out int nroTotalRegistros);
        public abstract BSAnalisis ObtenerAnalisis(int id);
        public abstract List<TipoEliminacionE> ListarTipoEliminacionE();
        public abstract ValidaLoteApto ValidarLoteAptoDonante(int bsId);
        public abstract ValidaLoteApto ValidarNroBolsaAptoDonante(int bsAnio, string bsBolsa);
        #endregion

        #region Extraccion     
        public abstract void RegistrarExtraccion(BSAnalisis bsAnalisis);
        public abstract void RegistrarExtraccionEGB(BSAnalisis bsAnalisis);
        public abstract void RegistrarExtraccionHD(BSAnalisis bsAnalisis);
        public abstract void EliminarExtraccion(BSAnalisis bsAnalisis, int usuarioId);
        #endregion

        #region Fraccionamiento        
        public abstract List<ListarFraccionamiento> ListarHemoFraccionamiento(int idEval, int idBS, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract void RegistrarHemoFraccionamiento(List<BSFraccionamiento> bsFraccionamiento);
        public abstract void RegistrarHemoFraccionamiento(BSFraccionamiento bsFraccionamiento);
        public abstract void RegistrarHemoFraccionamientoUpd(BSFraccionamiento bsFraccionamiento);
        public abstract List<Evaluacion> ListarFraccionamientoPostulante(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract void ActualizarUsuarioFracciona(BSAnalisis bsAnalisis);
        public abstract void ActualizarFenotipoRH(int BSid, string FenotipoRH);
        public abstract void ActualizarFenotipoRHSelloCalidad(int BSid, string FenotipoRH, string SelloCalidad);
        public abstract void ActualizarFenotipoRHSelloCalidadRAI(int BSid, string FenotipoRH, string SelloCalidad, int? raiId);
        public abstract void ActualizarFenotipoRHRAI(int BSid, string FenotipoRH, int? raiId);
        public abstract void ActualizarFenotipoRHSelloCalidadALM(int BSid, string FenotipoRH, string SelloCalidad);
        public abstract void ActualizarFenotipoRHSelloCalidadRAIALM(int BSid, string FenotipoRH, string SelloCalidad, int? raiId);
        public abstract string ObtenerSelloCalidadAlmacenamiento(int BSid);
        public abstract void ActualizarSelloCalidadAlmacenamiento(int BSid, string SelloCalidad, string usuario);
        public abstract void EliminarFraccionamientoHemoNew(List<AlmacenRegistro> almacenRegistro, int usuarioId);
        #endregion

        #region Tamizaje 
        public abstract Evaluacion ObtenerAnalisisEvaluacion(int analisisId);
        public abstract void RegistrarAnalisisTamizaje(BSAnalisis bsAnalisis);
        public abstract ResultadoTamizaje ObtenerResultadoTamizaje(int bsAnalisisId);
        #endregion

        #region Almacenamiento Fraccionamiento
        public abstract List<Evaluacion> ListarAlmacenamientoPostulante(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<ListarAlmacenamientoFracc> ListarHemoAlmacenar(int idEval, int idBS, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract BSFraccionamiento ObtenerHemoFraccionamiento(int idEval, int idBS, int idBSFracc);
        #endregion

        #region Almacen Hemocomponente
        public abstract List<Evaluacion> ListarHemoAlmacenadoAdm(int? anio, string nroLote, string nombre, string nroBolsa, bool? estado, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<AlmacenRegistro> ListarHemoAlmacenado(int? anio, string nroBolsa, int page, int rows, string sidx, string sord, out int nroTotalRegistros);        
        public abstract List<BSFraccionamiento> ListarHemoAdmAlmacenar(int idEval, int idBS, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract AlmacenRegistro ObtenerHemoElimina(int? anio, string nroBolsa);
        public abstract AlmacenRegistro ObtenerHemoSalida(int? anio, string nroBolsa);
        public abstract List<AlmacenRegistro> ObtenerHemoSalidaLista(int? anio, string nroBolsa);
        public abstract List<AlmacenRegistro> ObtenerHemoAlmacenados(int? anio, string nroBolsa);
        public abstract void RegistrarAnalisisAlmacenado(BSAnalisis bsAnalisis);
        public abstract AlmacenRegistro ObtenerHemoSalidaReceptor(int evalId, int bsAnalisisId, int bsFraccId);
        public abstract void RegistrarEliminaFraccHemo(BSFraccionamiento bsFracc);
        public abstract void ActualizarLoteDonanteAlmacenado(string usuario, int? evaluacionId);
        public abstract AlmacenRegistro ObtenerHemoEliminado(int evalId, int bsAnalisisId, int bsFraccId);
        public abstract void AlmacenarFraccionamiento(List<BSFraccionamiento> bsFraccionamiento, int usuarioId, int tipoAlmcenMovId);
        public abstract void RegistrarEliminarHemoNew(List<AlmacenRegistro> almacenRegistro, int usuarioId, int tipoAlmcenMovId);
        public abstract void RegistrarSalidaHemoNew(List<AlmacenRegistro> almacenRegistro, int usuarioId, int tipoAlmcenMovId);
        public abstract List<DXSAlidaHemo> ListarDiagnosticosSalida(string query);
        #endregion

        #region CripPrecipitado
        public abstract List<AlmacenRegistro> ListarHemoPlasmaAlmacenado(int? anio, string nroBolsa, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<AlmacenRegistro> ListarHemoCrioAlmacenar(int? anio, string nroBolsa, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract AlmacenRegistro ValidarPlasmaAlmacenado(int? anio, string nroBolsa);
        public abstract void RegistrarCrioAlmacen(List<AlmacenRegistro> almacenRegistro);
        #endregion

        #region Reportes
        public abstract List<BSAnalisis> ListarTrazabilidadTamizaje(int? anio, int? mes, string nroLote, int? grupoId, int? HemocomponenteId, int? receptorId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<BSAnalisis> ListarHemocomponentesTransfundidos(int? anio, int? mes, string nroLote, int? grupoId, int? HemocomponenteId, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<BSAnalisis> ListarTrazabilidadHemocomponentes(int? anio, int? mes, string nroLote, int? grupoId, int? HemocomponenteId, int? receptorId, int? postulanteId, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<BSAnalisis> ListarTrazabilidadDonante(string numeroDocumento, string nroLote, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<BSAnalisis> ListarReactividadMuestras(int? anio, int? mes, int? dia, int? tipoDonacionId, bool? bMuestra, string tipoPrueba, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<BSAnalisis> ListarUnidadesDespachadas(int? anio, int? mes, int? dia, int? hemocomponenteId, int? tipoEntregaId, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract List<BSFraccionamiento> ListarUnidadesEliminadas(int? anio, int? mes, int? grupoId, int? factorId, int? tipoEliminacionId, int? hemocomponenteId, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        #endregion

        #region Modificar Lote Donante
        public abstract List<Evaluacion> ListarEvaluacionDonante(int periodo, string nombreCompleto, int? anio, string numeroLote, int? estadoEvaluacionId, DateTime? fecha, string busquedaGeneral, int page, int rows, string sidx, string sord, out int nroTotalRegistros);
        public abstract bool ValidarHemoAlmacenado(int evaluacionId);
        public abstract void EliminarEvaluacionLote(int evaluacionId);
        #endregion
        public abstract void CargarFreaccionamientoINT(List<CSVInterface> CargaFraccionamiento);
    }
}
