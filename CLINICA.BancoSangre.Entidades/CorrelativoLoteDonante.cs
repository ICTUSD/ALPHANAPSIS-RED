using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("CorrelativoLoteDonante")]
    public class CorrelativoLoteDonante : EntidadBase
    {
        public int CorrelativoLoteDonanteId { get; set; }
        public int Valor { get; set; }
        [Required]
        [Column(TypeName = "DATE")]
        public DateTime Fecha { get; set; }

        public int? TipoDonanteId { get; set; }
    }
}
