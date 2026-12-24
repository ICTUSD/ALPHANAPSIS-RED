using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("AlmacenMovimiento")]
    public class AlmacenMovimiento : EntidadBase
    {
        public int AlmacenMovimientoId { get; set; }

        [ForeignKey("AlmacenRegistroId")]
        public virtual AlmacenRegistro AlmacenRegistro { get; set; }
        public int AlmacenRegistroId { get; set; }

        public decimal? Cantidad { get; set; }

        public int? TipoAlmacenMovimientoId { get; set; }

        public DateTime? FechaMovimiento { get; set; }

        public DateTime? FechaVencimiento { get; set; }

        [NotMapped]
        public string MotivoEliminacion { get; set; }

        public int? TipoEntregaId { get; set; }

        [ForeignKey("ConsultorioId")]
        public virtual Consultorio Consultorio { get; set; }
        public int? ConsultorioId { get; set; }
        public int? MedicoId { get; set; }
    }
}
