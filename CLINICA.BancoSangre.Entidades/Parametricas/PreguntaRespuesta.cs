using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("PreguntaRespuesta")]
    public class PreguntaRespuesta : EntidadBase
    {
        public int PreguntaRespuestaId { get; set; }

        
        [ForeignKey("PreguntaId")]
        public virtual Pregunta Pregunta { get; set; }
        public int? PreguntaId { get; set; }

        [ForeignKey("RespuestaId")]
        public virtual Respuesta Respuesta { get; set; }
        public int? RespuestaId { get; set; }

        [ForeignKey("PostulanteId")]
        public virtual Postulante Postulante { get; set; }
        public int? PostulanteId { get; set; }
    }
}
