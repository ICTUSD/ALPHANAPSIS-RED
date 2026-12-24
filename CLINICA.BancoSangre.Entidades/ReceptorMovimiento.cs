using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("ReceptorMovimiento")]
    public class ReceptorMovimiento : EntidadBase
    {
        public int ReceptorMovimientoId { get; set; }

        [ForeignKey("ReceptorId")]
        public virtual Receptor Receptor { get; set; }
        public int? ReceptorId { get; set; }

        [ForeignKey("AlmacenMovimientoId")]
        public virtual AlmacenMovimiento AlmacenMovimiento { get; set; }
        public int? AlmacenMovimientoId { get; set; }

        [ForeignKey("BSFraccionamientoId")]
        public virtual BSFraccionamiento BSFraccionamiento { get; set; }
        public int? BSFraccionamientoId { get; set; }

        public bool? Devuelto { get; set; }

        public string Edad { get; set; }

        [ForeignKey("DXSAlidaHemoId")]
        public virtual DXSAlidaHemo DXSAlidaHemo { get; set; }
        public int? DXSAlidaHemoId { get; set; }

        public string Hemoglobina { get; set; }
        public string Hematocrito { get; set; }
        public string RecuentoPlaquetas { get; set; }
        public string TP { get; set; }
        public string TPT { get; set; }
        public string INR { get; set; }

        [ForeignKey("ProfesionalRecepcionHemoId")]
        public virtual ProfesionalRecepcionHemo ProfesionalRecepcionHemo { get; set; }
        public int? ProfesionalRecepcionHemoId { get; set; }

        [NotMapped]
        public string FechaMovimiento { get; set; }

        [NotMapped]
        public string NroLote { get; set; }

        [NotMapped]
        public string NroBolsa { get; set; }

        [NotMapped]
        public string NroBolsaHemo { get; set; }

        [NotMapped]
        public string HemoComponente { get; set; }

        [NotMapped]
        public Hemocomponente Hemocomponente { get; set; }

        [NotMapped]
        public decimal? Cantidad { get; set; }

        [NotMapped]
        public string NombrePostulante { get; set; }

        [NotMapped]
        public int? PostulanteId { get; set; }

        [NotMapped]
        public int? EvaluacionId { get; set; }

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
        public string FenotipoRH { get; set; }

        [NotMapped]
        public string CodigoEvaluacion { get; set; }

        [NotMapped]
        public string ParentescoPostulante { get; set; }

        [NotMapped]
        public string Consultorio { get; set; }

        [NotMapped]
        public string TamizajeAptoStr { get; set; }

        [NotMapped]
        public TotalRegistros TotalRegistros { get; set; }

    }
}
