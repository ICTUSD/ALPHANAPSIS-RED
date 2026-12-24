using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("TipoPostulante")]
    public class TipoPostulante : EntidadBase
    {
        public int TipoPostulanteId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar")]
        public string Nombre { get; set; }

        [ForeignKey("CorrelativoId")]
        public virtual Correlativo Correlativo { get; set; }

        public int? CorrelativoId { get; set; }

    }
}
