using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Protocolo")]
   public class Protocolo : EntidadBase
    {
        public int ProtocoloId { get; set; }
        public int? PreguntaId { get; set; }
        [ForeignKey("PreguntaId")]
        public virtual Pregunta Pregunta { get; set; }
        public int? EvaluacionId { get; set; }
        [ForeignKey("EvaluacionId")]
        public virtual Evaluacion Evaluacion { get; set; }
        public string ValorRespuesta { get; set; }
        public string ValorRespuesta1 { get; set; }
        public string ValorRespuesta2 { get; set; }
        [NotMapped]
        public int? TipoRespuestaId { get; set; }
        
    }
}
