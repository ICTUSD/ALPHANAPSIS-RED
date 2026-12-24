using System.ComponentModel;

namespace CLINICA.BancoSangre.Utilitarios
{
    public enum PeriodoPregunta
    {
        Periodo2017 = 2017,
        Periodo2018 = 2018
    }

    public enum DiasSemana
    {
        LUN = 1,
        MAR = 2,
        MIE = 3,
        JUE = 4,
        VIE = 5,
        SAB = 6,
        DOM = 7,
    }
    public enum Perfiles
    {
        Administrador = 1,
        Usuario = 2
    }

    public enum TipoDocumentoVal
    {
        DNI = 1
    }

    public enum TipoEvaluacion
    {
        [Description("Candidato")]
        Candidato = 1,
        [Description("Donante")]
        Donante = 2
    }
    public enum TipoRAI
    {
        [Description("NEGATIVO")]
        Negativo = 1,
        [Description("POSITIVO")]
        Positivo = 2
    }

    public enum TipoCompatibilidad
    {
        [Description("Prueba Método LISS")]
        MetodoLISS = 1,
        [Description("Prueba Método Tubo")]
        MetodoTubo = 2,
        [Description("Sin Prueba Cruzada")]
        MetodoSinPrueba = 3
    }

    public enum TipoGestionCorrelativo
    {
        [Description("P")]
        Postulante = 1,
        [Description("R")]
        Receptor = 2,
        [Description("B")]
        Bolsa = 3
    }

    public enum EstadoEvaluacion
    {
        [Description("Eliminado")]
        Eliminado = 0,
        [Description("Apto")]
        Apto = 1,
        [Description("No Apto Temporal")]
        NoAptoTemporal = 2,
        [Description("No Apto Permanente")]
        NoAptoPermanente = 3,
        [Description("No Dona")]
        NoDona = 4
    }

    public enum NivelDescarteDonacion
    {
        [Description("Reacción Vasovagal Leve")]
        Leve = 1,
        [Description("Reacción Vasovagal Moderado")]
        Moderado = 2,
        [Description("Reacción Vasovagal Severo")]
        Severo = 3,
        [Description("Otros")]
        Otro = 4
    }

    public enum Almacen
    {
        Principal = 1
    }
    public enum TipoAlmacenMovimiento
    {
        Entrada = 1,
        Salida = 2,
        Elmininado = 3,
        Reingreso = 4,
        Ajuste = 5
    }
    public enum Sexo
    {
        Masculino = 1,
        Femenino = 2
    }
    public enum TipoReporte
    {
        CartaBS = 0,
        ReporteDonantes = 1,
        ReporteDonantesPorReceptor = 2,
        ReporteHemocomponente = 3,
        ReporteStockHemocomponente = 4,
        ReporteSalidaReceptor = 5,
        ReporteDevolucionReceptor = 6,
        ReporteTrazabilidadTamizaje = 7,
        CartaResultadoTamizaje = 8,
        CartaDescansoMedicoExtraccion = 9,
        ReporteHemocomponenteTransfusion = 10,
        ReporteTrazabilidadHemocomponente = 11,
        ReporteCondicionPostulante = 12,
        ReporteMuestrasEvaluadas = 13,
        ReporteReactividadMuestras = 14,
        ReporteUnidadesAptas = 15,
        ReporteUnidadesDespachadas = 16,
        ReporteUnidadesEliminadas = 17,
        ReporteCondicionPostulanteRes = 18,
        ReportePronHDonacionSangre = 19,
        ReporteConsultaDonantes = 20
    }
    public enum TipoCorrelativo : int
    {
        [Description("CS")]
        CENTRO_SALUD = 1,
        [Description("US")]
        USUARIO = 2,
        [Description("CA")]
        CARGO = 3,
        [Description("TP")]
        TIPO_POSTULANTE = 4,
        [Description("TD")]
        TIPO_DONANTE = 5,
        [Description("TR")]
        TIPO_REPOSICION = 6,
        [Description("TF")]
        TIPO_FILIACION = 7,
        [Description("TDC")]
        TIPO_DOCUMENTO = 8,
        [Description("TI")]
        TIPO_INSTRUCCION = 9,
        [Description("EC")]
        ESTADO_CIVIL = 10,
        [Description("FR")]
        FRECUENCIA = 11,
        [Description("SE")]
        SERVICIOS = 12,
        [Description("GR")]
        GRUPO = 13,
        [Description("FA")]
        FACTOR = 14,
        [Description("TDO")]
        TIPO_DONACION = 15,
        [Description("ES")]
        ESPECIALIDAD = 16,
        [Description("HE")]
        HEMOCOMPONENTE = 17,
        [Description("CO")]
        CONSULTORIO = 18,
        [Description("REC")]
        RECEPTOR = 19,
        [Description("MED")]
        MEDICO = 20,
        [Description("PRU")]
        PRUEBA = 21,
        [Description("IN")]
        INSTITUCION = 22,
        [Description("TEH")]
        TIPO_ELIMINACION = 23,
    }

    public enum TipoEntrega
    {
        [Description("Programada")]
        Programada = 1,
        [Description("Urgente")]
        Urgente = 2,
        [Description("Muy Urgente")]
        MuyUrgente = 3
    }

    public enum EstadoMaglumi
    {
        PENDIENTE = 0,
        ENVIADO = 1,
        CONRESPUESTA = 2
    }
}
