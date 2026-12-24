using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("CorrelativoLoteTemporal")]
    public class CorrelativoLoteTemporal : EntidadBase
    {
        public int CorrelativoLoteTemporalId { get; set; }
        public int Valor { get; set; }
        [Required]
        [Column(TypeName = "DATE")]
        public DateTime Fecha { get; set; }
    }
}
