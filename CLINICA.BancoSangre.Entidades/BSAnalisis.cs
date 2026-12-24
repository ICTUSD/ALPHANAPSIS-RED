using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("BSAnalisis")]
    public class BSAnalisis : EntidadBase
    {
        public int BSAnalisisId { get; set; }     

        public string NroBolsa { get; set; }        

        public bool? TamizajeAntiVIH { get; set; }

        public bool? TamizajeAntiHTLV { get; set; }

        public bool? TamizajeAntiVHC { get; set; }

        public bool? TamizajeAntiChagas { get; set; }

        public bool? TamizajeAntiCoreVHB { get; set; }

        public bool? TamizajeSifilis { get; set; }

        public bool? TamizajeHBSAg { get; set; }

        public bool? TamizajeApto { get; set; }               

        public string CodigoFabBolsa { get; set; }

        public bool Almacenado { get; set; }

        public int? NroHoras { get; set; }

        [Column(TypeName = "DATE")]
        public DateTime? FechaExpedicion { get; set; }        

        [ForeignKey("UsuarioTamizajeId")]
        public virtual Usuario UsuarioTamizaje { get; set; }
        public int? UsuarioTamizajeId { get; set; }

        [Column(TypeName = "DATE")]
        public DateTime? FechaTamizaje { get; set; }

        [NotMapped]
        public decimal MesesTranscurridos
        {
            get
            {
                return FechaTamizaje == null ? 0 : (DateTime.Now - FechaTamizaje.Value).Days / 30;
            }
        }


        [ForeignKey("UsuarioExtraccionId")]
        public virtual Usuario UsuarioExtraccion { get; set; }
        public int? UsuarioExtraccionId { get; set; }

        [Column(TypeName = "DATE")]
        public DateTime? FechaExtraccion { get; set; }

        [ForeignKey("UsuarioFraccionaId")]
        public virtual Usuario UsuarioFracciona { get; set; }
        public int? UsuarioFraccionaId { get; set; }

        [Column(TypeName = "DATE")]
        public DateTime? FechaFracciona { get; set; }

        [ForeignKey("UsuarioAlmacenaId")]
        public virtual Usuario UsuarioAlmacena { get; set; }
        public int? UsuarioAlmacenaId { get; set; }

        [Column(TypeName = "DATE")]
        public DateTime? FechaAlmacenado { get; set; }

        public int? EvaluacionId { get; set; }
        public int? UsuarioEliminacionId { get; set; }
        public DateTime? FechaEliminacion { get; set; }
        public int? TipoEliminacionEId { get; set; }
        public string MotivoEliminacion { get; set; }
        public string SelloCalidad { get; set; }
        public int? RAIId { get; set; }
        public string FechaTamizajeStr
        {
            get
            {
                return FechaTamizaje.HasValue ? FechaTamizaje.Value.ToString("dd/MM/yyyy") : string.Empty;
            }
        }

        public string TamizajeAptoStr
        {
            get
            {
                return TamizajeApto.HasValue ? (TamizajeApto.Value == true ? "APTO": "NO APTO") : string.Empty;
            }
        }

        public string TamizajeAntiVIHStr
        {
            get
            {
                return TamizajeAntiVIH.HasValue ? (TamizajeAntiVIH.Value == true ? "REACTIVO" : "NO REACTIVO") : string.Empty;
            }
        }

        public string TamizajeAntiHTLVStr
        {
            get
            {
                return TamizajeAntiHTLV.HasValue ? (TamizajeAntiHTLV.Value == true ? "REACTIVO" : "NO REACTIVO") : string.Empty;
            }
        }

        public string TamizajeAntiVHCStr
        {
            get
            {
                return TamizajeAntiVHC.HasValue ? (TamizajeAntiVHC.Value == true ? "REACTIVO" : "NO REACTIVO") : string.Empty;
            }
        }

        public string TamizajeAntiChagasStr
        {
            get
            {
                return TamizajeAntiChagas.HasValue ? (TamizajeAntiChagas.Value == true ? "REACTIVO" : "NO REACTIVO") : string.Empty;
            }
        }

        public string TamizajeAntiCoreVHBStr
        {
            get
            {
                return TamizajeAntiCoreVHB.HasValue ? (TamizajeAntiCoreVHB.Value == true ? "REACTIVO" : "NO REACTIVO") : string.Empty;
            }
        }

        public string TamizajeSifilisStr
        {
            get
            {
                return TamizajeSifilis.HasValue ? (TamizajeSifilis.Value == true ? "REACTIVO" : "NO REACTIVO") : string.Empty;
            }
        }

        public string TamizajeHBSAgStr
        {
            get
            {
                return TamizajeHBSAg.HasValue ? (TamizajeHBSAg.Value == true ? "REACTIVO" : "NO REACTIVO") : string.Empty;
            }
        }

        [NotMapped]
        public bool? Resultado { get; set; }

        public string ResultadoStr
        {
            get
            {
                return Resultado.HasValue ? (Resultado.Value == true ? "Reactivo" : "No Reactivo") : "NO APTO";
            }
        }

        [NotMapped]
        public string Prueba { get; set; }

        [NotMapped]
        public string FechaExtraccionStr
        {
            get
            {
                return FechaExtraccion.HasValue ? FechaExtraccion.Value.ToString("dd/MM/yyyy") : string.Empty;
            }
        }

        [NotMapped]
        public string FechaAlmacenadoStr
        {
            get
            {
                return FechaAlmacenado.HasValue ? FechaAlmacenado.Value.ToString("dd/MM/yyyy") : string.Empty;
            }
        }

        [NotMapped]
        public string FechaFraccionaStr
        {
            get
            {
                return FechaFracciona.HasValue ? FechaFracciona.Value.ToString("dd/MM/yyyy") : string.Empty;
            }
        }

        [NotMapped]
        public int PostulanteId { get; set; }       

        [NotMapped]
        public string NombreGrupo { get; set; }

        [NotMapped]
        public string NombreFactor { get; set; }

        [NotMapped]
        public string NombrePostulante { get; set; }
        
        [NotMapped]
        public string NumeroDocumento { get; set; }

        // Datos del donante que acompañan una unidad dentro de trazabilidad.
        // Se mantienen separados de NumeroDocumento para no mezclar el
        // documento del donante con otros documentos de los reportes.
        [NotMapped]
        public string DocumentoPostulante { get; set; }

        [NotMapped]
        public string SexoPostulante { get; set; }

        [NotMapped]
        public string FechaEvaluacionPostulante { get; set; }

        [NotMapped]
        public string EstadoEvaluacionPostulante { get; set; }

        [NotMapped]
        public string TipoDonacionPostulante { get; set; }

        [NotMapped]
        public string GrupoPostulante { get; set; }

        [NotMapped]
        public string NombreReceptor { get; set; }

        [NotMapped]
        public string NombreUserSalida { get; set; }

        [NotMapped]
        public DateTime? FechaHemoSalida { get; set; }

        [NotMapped]
        public string FechaHemoSalidaStr
        {
            get
            {
                return FechaHemoSalida.HasValue ? FechaHemoSalida.Value.ToString("dd/MM/yyyy") : string.Empty;
            }
        }

        [NotMapped]
        public string NroLote { get; set; }

        [NotMapped]
        public string AbreviaturaHemo { get; set; }

        [NotMapped]
        public string NombreHemocomponente { get; set; }

        [NotMapped]
        public DateTime? FechaVencimiento { get; set; }

        [NotMapped]
        public string FechaVencimientoStr
        {
            get
            {
                return FechaVencimiento.HasValue ? FechaVencimiento.Value.ToString("dd/MM/yyyy") : string.Empty;
            }
        }

        [NotMapped]
        public decimal? ValorAlmacen { get; set; }

        [NotMapped]
        public string SelloCalidadAlmacen { get; set; }

        [NotMapped]
        public Evaluacion Evaluacion { get; set; }

        [NotMapped]
        public Usuario UsuarioPruebaComp { get; set; }

        [NotMapped]
        public DateTime? FechaPruebaCom { get; set; }

        [NotMapped]
        public string FechaPruebaComStr
        {
            get
            {
                return FechaPruebaCom.HasValue ? FechaPruebaCom.Value.ToString("dd/MM/yyyy") : string.Empty;
            }
        }

        [NotMapped]
        public Postulante Postulante { get; set; }

        [NotMapped]
        public Consultorio Consultorio { get; set; }

        [NotMapped]
        public TotalRegistros TotalRegistros { get; set; }

        [NotMapped]
        public Hemocomponente Hemocomponente { get; set; }

        [NotMapped]
        public string FenotipoRH { get; set; }
        [NotMapped]
        public bool? CambioLote { get; set; }
        [NotMapped]
        public int? TipoDonanteId { get; set; }
    }

    /// <summary>
    /// Fila de lectura para el detalle de trazabilidad del donante. No representa
    /// una tabla: concentra la evaluación, el hemocomponente, el almacén y el
    /// eventual destino de una misma unidad sin perder etapas pendientes.
    /// </summary>
    public class TrazabilidadDonanteFila
    {
        public int PostulanteId { get; set; }
        public int EvaluacionId { get; set; }
        public int? ReceptorId { get; set; }
        public int? BSAnalisisId { get; set; }
        public string NombrePostulante { get; set; }
        public string ApellidoPaternoPostulante { get; set; }
        public string ApellidoMaternoPostulante { get; set; }
        public string NumeroLoteDonante { get; set; }
        public string NumeroLoteCandidato { get; set; }
        public int? EstadoEvaluacionId { get; set; }
        public int? TipoDonacionId { get; set; }
        public int? TipoDonanteId { get; set; }
        public int? TipoParentescoId { get; set; }
        public bool? AceptaDonar { get; set; }
        public string CodigoEvaluacion { get; set; }
        public string FenotipoRH { get; set; }
        public string NroBolsa { get; set; }
        public DateTime? FechaExtraccion { get; set; }
        public int? UsuarioExtraccionId { get; set; }
        public DateTime? FechaTamizaje { get; set; }
        public int? UsuarioTamizajeId { get; set; }
        public bool? TamizajeApto { get; set; }
        public DateTime? FechaFracciona { get; set; }
        public int? UsuarioFraccionaId { get; set; }
        public DateTime? FechaAlmacenado { get; set; }
        public int? UsuarioAlmacenaId { get; set; }
        public string AbreviaturaHemo { get; set; }
        public string NombreHemocomponente { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public decimal? ValorAlmacen { get; set; }
        public string SelloCalidadAlmacen { get; set; }
        public string NombreReceptor { get; set; }
        public string ApellidoPaternoReceptor { get; set; }
        public string ApellidoMaternoReceptor { get; set; }
        public DateTime? FechaSalida { get; set; }
        public string NombreSalida { get; set; }
        public string ApellidoPaternoSalida { get; set; }
        public string ApellidoMaternoSalida { get; set; }
        public int? UsuarioPruebaCompatibilidadId { get; set; }
        public DateTime? FechaPruebaCompatibilidad { get; set; }
    }

    public class ResultadoTamizaje
    {
        public string NombrePostulante { get; set; }
        public string NumeroDocumento { get; set; }
        public string TamizajeAntiVIHStr { get; set; }
        public string ResultHIV { get; set; }
        public string TamizajeAntiHTLVStr { get; set; }
        public string ResultHTLV { get; set; }
        public string TamizajeAntiVHCStr { get; set; }
        public string ResultVHC { get; set; }
        public string TamizajeAntiChagasStr { get; set; }
        public string ResultChagas { get; set; }
        public string TamizajeAntiCoreVHBStr { get; set; }
        public string ResultCoreVHB { get; set; }
        public string TamizajeSifilisStr { get; set; }
        public string ResultSifilis { get; set; }
        public string TamizajeHBSAgStr { get; set; }
        public string ResultHBSAg { get; set; }

    }
    public class TipoEliminacionE
    {
        public int TipoEliminacionEId { get; set; }
        public string Nombre { get; set; }

    }
    public class RAI
    {
        public int RAIId { get; set; }
        public string Nombre { get; set; }

    }
}
