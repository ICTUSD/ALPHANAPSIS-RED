using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("TipoDocumento")]
    public class TipoDocumento : EntidadBase
    {
        public int TipoDocumentoId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar")]
        public string Nombre { get; set; }

        [ForeignKey("CorrelativoId")]
        public virtual Correlativo Correlativo { get; set; }

        public int Longitud { get; set; }

        public int? CorrelativoId { get; set; }

    }
}
