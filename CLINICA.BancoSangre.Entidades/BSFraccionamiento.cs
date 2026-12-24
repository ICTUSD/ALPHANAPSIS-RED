using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("BSFraccionamiento")]
    public class BSFraccionamiento : EntidadBase
    {
        public int BSFraccionamientoId { get; set; }
        public string NroBolsaHemo { get; set; }
        [ForeignKey("BSAnalisisId")]
        public virtual BSAnalisis BSAnalisis { get; set; }
        public int BSAnalisisId { get; set; }
        [ForeignKey("HemocomponenteId")]
        public virtual Hemocomponente Hemocomponente { get; set; }
        public int HemocomponenteId { get; set; }
        public decimal? Valor { get; set; }
        [Column(TypeName = "DATE")]
        public DateTime? FechaVencimiento { get; set; }
        [ForeignKey("UsuarioEliminaconId")]
        public virtual Usuario UsuarioEliminacion { get; set; }
        public int? UsuarioEliminaconId { get; set; }
        public DateTime? FechaEliminacion { get; set; }
        public int? TipoEliminacionHId { get; set; }
        public string MotivoEliminacion { get; set; }
        public bool? RegCrioPrec { get; set; }
        [NotMapped]
        public string FechaEliminacionStr
        {
            get
            {
                return (FechaEliminacion != null) ? FechaEliminacion.Value.ToString("dd/MM/yyyy") : "";
            }
        }
        [NotMapped]
        public TipoEliminacionH TipoEliminacionH { get; set; }
        [NotMapped]
        public string TipoEliminacion { get; set; }
        [NotMapped]
        public string NombreHemocomponente { get; set; }
        [NotMapped]
        public decimal? ValorHemocomponente { get; set; }
        [NotMapped]
        public string CodigoHemocomponente
        {
            get { return string.Format("{0}", this.HemocomponenteId.ToString().PadLeft(2, '0')); }
        }

        [NotMapped]
        public string NroBolsa { get; set; }
        [NotMapped]
        public int EvaluacionId { get; set; }
        [NotMapped]
        public int AlmacenRegistroId { get; set; }
        [NotMapped]
        public string FechaVencimientoStr
        {
            get
            {
                return (FechaVencimiento != null) ? FechaVencimiento.Value.ToString("dd/MM/yyyy") : "";
            }
        }
        [NotMapped]
        public string EstadoHemocomponenteStr
        {
            get
            {
                var fechaActual = DateTime.Now;
                fechaActual = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day);
                fechaActual = fechaActual.AddHours(23).AddMinutes(59);

                return FechaVencimiento == null ? "Vencido" : (FechaVencimiento.Value < fechaActual ? "Vencido" : "Vigente");
            }
        }
        [NotMapped]
        public string GrupoSanguineo { get; set; }
        [NotMapped]
        public string Factor { get; set; }
        [NotMapped]
        public string GFSimb { get; set; }
        [NotMapped]
        public bool? TamizajeApto { get; set; }
        [NotMapped]
        public string TamizajeResultado
        {
            get { return this.TamizajeApto.HasValue ? this.TamizajeApto == true ? "TAMIZAJE NO REACTIVO" : "TAMIZAJE REACTIVO" : ""; }
        }
        [NotMapped]
        public string NroLote { get; set; }       
        [NotMapped]
        public string SiglaHemocomponente { get; set; }
        [NotMapped]
        public string NombreAbreviadoPost { get; set; }
        [NotMapped]
        public DateTime? FechaExtraccion { get; set; }
        [NotMapped]
        public string FechaExtraccionStr
        {
            get
            {
                return FechaExtraccion.HasValue ? FechaExtraccion.Value.ToString("dd/MM/yyyy") : "";
            }
        }
        [NotMapped]
        public string NombrePostulante { get; set; }
        [NotMapped]
        public string NombreReceptor { get; set; }
        [NotMapped]
        public decimal? Stock { get; set; }
        [NotMapped]
        public TotalRegistros TotalRegistros { get; set; }
        [NotMapped]
        public string VDRLRPR { get; set; }
        [NotMapped]
        public string HBsAg { get; set; }
        [NotMapped]
        public string AntiChagas { get; set; }
        [NotMapped]
        public string AntiCoreVHB { get; set; }
        [NotMapped]
        public string AntiVIH { get; set; }
        [NotMapped]
        public string AntiVHC { get; set; }
        [NotMapped]
        public string AntiHTLV { get; set; }
        [NotMapped]
        public string FenotipoRH { get; set; }
        [NotMapped]
        public string SelloCalidad { get; set; }
        [NotMapped]
        public string SelloGeneral { get; set; }
        [NotMapped]
        public int? RAIId { get; set; }
    }

    public class CSVInterface
    {
        public string CodDonante { get; set; }
        public int HemoId { get; set; }
        public decimal Volumen { get; set; }
        public string Usuario { get; set; }
    }

    public class ListarFraccionamiento
    {
        public int EvaluacionId { get; set; }
        public int BSAnalisisId { get; set; }
        public int? BSFraccionamientoId { get; set; }
        public int HemocomponenteId { get; set; }
        public string CodigoHemocomponente { get; set; }
        public string NombreHemocomponente { get; set; }
        public decimal? ValorHemocomponente { get; set; }
        public decimal? Valor { get; set; }
        public string NroBolsaHemo { get; set; }
        public string FechaVencimiento { get; set; }
        public int? AlmacenRegistroId { get; set; }
        public int? TipoEliminacionHId { get; set; }
        public string DescripcionEli { get; set; }
    }

    public class ListarAlmacenamientoFracc
    {
        public int EvaluacionId { get; set; }
        public int BSAnalisisId { get; set; }
        public int? BSFraccionamientoId { get; set; }
        public int HemocomponenteId { get; set; }
        public string CodigoHemocomponente { get; set; }
        public string NombreHemocomponente { get; set; }
        public string NroBolsa { get; set; }
        public string NumeroLoteDonante { get; set; }
        public decimal? Valor { get; set; }
        public decimal? Stock { get; set; }
        public string NroBolsaHemo { get; set; }
        public string FechaExtraccion { get; set; }
        public string FechaVencimiento { get; set; }
        public int? AlmacenRegistroId { get; set; }
        public int? TipoEliminacionHId { get; set; }
        public string DescripcionEli { get; set; }
        public string SelloCalidad { get; set; }
    }

}
