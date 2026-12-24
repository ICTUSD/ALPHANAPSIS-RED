using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Pregunta")]
    public class Pregunta : EntidadBase
    {
        public int PreguntaId { get; set; }

        [Required]
        [MaxLength(200)]
        [Column(TypeName = "varchar")]
        public string NroPregunta { get; set; }


        [Required]
        [MaxLength(200)]
        [Column(TypeName = "varchar")]
        public string Nombre { get; set; }
        [ForeignKey("TipoRespuestaId")]
        public virtual TipoRespuesta TipoRespuesta { get; set; }
        public int? TipoRespuestaId { get; set; }
        [NotMapped]
        public int CantidadRespuestas { get; set; }
        public int? NumeroColumnas { get; set; }
        public int PeriodoPregunta { get; set; }

    }
}
