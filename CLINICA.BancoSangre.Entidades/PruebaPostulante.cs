using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("PruebaPostulante")]
    public class PruebaPostulante : EntidadBase
    {
        public int PruebaPostulanteId { get; set; }

        [ForeignKey("EvaluacionId")]
        public virtual Evaluacion Evaluacion { get; set; }
        public int? EvaluacionId { get; set; }

        [ForeignKey("PruebaId")]
        public virtual Prueba Prueba { get; set; }
        public int? PruebaId { get; set; }

    }
}
