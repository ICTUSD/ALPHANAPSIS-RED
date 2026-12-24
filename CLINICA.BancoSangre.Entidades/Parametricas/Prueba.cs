using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Prueba")]
    public class Prueba : EntidadBase
    {
        public int PruebaId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar")]
        public string Nombre { get; set; }

        [MaxLength(20)]
        [Column(TypeName = "varchar")]
        public string CodigoInterface { get; set; }

        [ForeignKey("CorrelativoId")]
        public virtual Correlativo Correlativo { get; set; }
        public int? CorrelativoId { get; set; }
        [NotMapped]
        public bool Flag { get; set; }

    }
}
