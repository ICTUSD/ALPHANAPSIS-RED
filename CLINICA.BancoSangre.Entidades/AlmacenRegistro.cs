using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("AlmacenRegistro")]
    public class AlmacenRegistro : EntidadBase
    {
        public int AlmacenRegistroId { get; set; }

        [ForeignKey("EvaluacionId")]
        public virtual Evaluacion Evaluacion { get; set; }
        public int? EvaluacionId { get; set; }

        [ForeignKey("BSAnalisisId")]
        public virtual BSAnalisis BSAnalisis { get; set; }
        public int? BSAnalisisId { get; set; }

        public int? AlmacenId { get; set; }

        public decimal? Stock { get; set; }

        public DateTime? FechaIngreso { get; set; }

        [ForeignKey("BSFraccionamientoId")]
        public virtual BSFraccionamiento BSFraccionamiento { get; set; }
        public int BSFraccionamientoId { get; set; }

        public string MotivoEliminacion { get; set; }

        public string MotivoReingreso { get; set; }

        public string MotivoSalida { get; set; }

        [ForeignKey("UsuarioEliminaconId")]
        public virtual Usuario UsuarioEliminacion { get; set; }
        public int? UsuarioEliminaconId { get; set; }
        
        public DateTime? FechaEliminacion { get; set; }

        public int? TipoEliminacionHId { get; set; }
        public string SelloCalidad { get; set; }

        [NotMapped]
        public int HemocomponenteId { get; set; }

        [NotMapped]
        public bool SalidaCompleta { get; set; }

        [NotMapped]
        public string CodigoHemocomponente
        {
            get { return string.Format("{0}", this.HemocomponenteId.ToString().PadLeft(2, '0')); }
        }

        [NotMapped]
        public AlmacenMovimiento AlmacenMovimiento { get; set; }

        [NotMapped]
        public string NombreHemocomponente { get; set; }

        [NotMapped]
        public decimal? ValorAlmacen { get; set; }

        [NotMapped]
        public decimal? ValorMovimiento { get; set; }

        [NotMapped]
        public int ReceptorId { get; set; }

        [NotMapped]
        public Receptor Receptor { get; set; }

        [NotMapped]
        public Postulante Postulante { get; set; }

        [NotMapped]
        public string NroBolsa { get; set; }

        [NotMapped]
        public string Factor { get; set; }

        [NotMapped]
        public string Grupo { get; set; }

        [NotMapped]
        public string NroBolsaHemo { get; set; }

        [NotMapped]
        public string NroLote { get; set; }

        [NotMapped]
        public Hemocomponente Hemocomponente { get; set; }

        [NotMapped]
        public DateTime? FechaVencimiento { get; set; }

        public string FechaVencimientoStr
        {
            get
            {
                return FechaVencimiento.HasValue ? FechaVencimiento.Value.ToString("dd/MM/yyyy") : string.Empty;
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
        public int? InstitucionId { get; set; }

        [NotMapped]
        public int? TipoEntregaId { get; set; }

        [NotMapped]
        public int? ConsultorioId { get; set; }
        [NotMapped]
        public int? MedicoId { get; set; }

        [NotMapped]
        public string Colegiatura { get; set; }

        [NotMapped]
        public string Nombres { get; set; }
        [NotMapped]
        public string ApellidoPaterno { get; set; }
        [NotMapped]
        public string ApellidoMaterno { get; set; }
        [NotMapped]
        public int BSFraccPlasmaId { get; set; }
        [NotMapped]
        public int BSHemoPlasmaId { get; set; }

        [NotMapped]
        public int AlmRegPlasmaId { get; set; }

        [NotMapped]
        public string Edad { get; set; }

        // Datos clínicos y de recepción que se transfieren a ReceptorMovimiento
        // al registrar una salida. AlmacenRegistro no persiste estas propiedades.
        [NotMapped]
        public string DocumentoProfesionalRecepcion { get; set; }

        [NotMapped]
        public string NombresProfesionalRecepcion { get; set; }

        [NotMapped]
        public string ApellidoPaternoProfesionalRecepcion { get; set; }

        [NotMapped]
        public string ApellidoMaternoProfesionalRecepcion { get; set; }

        [NotMapped]
        public DateTime? FechaNacimientoProfesionalRecepcion { get; set; }

        [NotMapped]
        public string SexoProfesionalRecepcion { get; set; }

        [NotMapped]
        public string DiagnosticoSalida { get; set; }

        [NotMapped]
        public int? DXSAlidaHemoId { get; set; }

        [NotMapped]
        public string Hemoglobina { get; set; }

        [NotMapped]
        public string Hematocrito { get; set; }

        [NotMapped]
        public string RecuentoPlaquetas { get; set; }

        [NotMapped]
        public string TP { get; set; }

        [NotMapped]
        public string TPT { get; set; }

        [NotMapped]
        public string INR { get; set; }

        [NotMapped]
        public TotalRegistros TotalRegistros { get; set; }
        
    }
}
