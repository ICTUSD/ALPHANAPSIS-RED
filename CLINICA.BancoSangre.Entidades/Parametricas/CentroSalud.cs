using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{


    [Table("CentroSalud")]
    public class CentroSalud : EntidadBase
    {
        public int CentroSaludId { get; set; }

        public int? TipoCentroSaludId { get; set; }

        [ForeignKey("TipoCentroSaludId")]
        public virtual TipoCentroSalud TipoCentroSalud { get; set; }
         
        [ForeignKey("CorrelativoId")]
        public virtual Correlativo Correlativo { get; set; }

        public int? CorrelativoId { get; set; }


        [Required]
        [Column(TypeName = "VARCHAR")]
        [MaxLength(250)]
        public string Nombre { get; set; }

        [Required]
        [Column(TypeName = "VARCHAR")]
        [MaxLength(250)]
        public string Direccion { get; set; }


        [Column(TypeName = "VARCHAR")]
        [MaxLength(250)]
        public string Telefono { get; set; }

    }
}


