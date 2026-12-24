using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("CorrelativoLoteCandidato")]
 public   class CorrelativoLoteCandidato :  EntidadBase
    {
        public int CorrelativoLoteCandidatoId { get; set; }
        public int Valor { get; set; }
        [Required]
        [Column(TypeName = "DATE")]
        public DateTime Fecha { get; set; }

        public int? TipoDonanteId { get; set; }
    }
}
