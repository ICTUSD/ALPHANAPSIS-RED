using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("ReceptorConsultorio")]
    public class ReceptorConsultorio : EntidadBase
    {
        public int ReceptorConsultorioId { get; set; }

        [ForeignKey("ReceptorId")]
        public virtual Receptor Receptor { get; set; }
        public int ReceptorId { get; set; }

        [ForeignKey("MedicoId")]
        public virtual Medico Medico { get; set; }
        public int? MedicoId { get; set; }

        [ForeignKey("ConsultorioId")]
        public virtual Consultorio Consultorio { get; set; }
        public int? ConsultorioId { get; set; }
        [ForeignKey("ProcedenciaId")]
        public virtual Procedencia Procedencia { get; set; }
        public int? ProcedenciaId { get; set; }

        public int? Unidad { get; set; }
        public int? Donante { get; set; }

        public string Diagnostico { get; set; }

        public DateTime FechaConsulta { get; set; }

        public string FechaConsultaStr
        {
            get
            {
                return FechaConsulta.ToString("dd/MM/yyyy");
            }
        }

        public string NroCama { get; set; }

        [NotMapped]
        public DateTime? FechaConsPend { get; set; }
    }
}
