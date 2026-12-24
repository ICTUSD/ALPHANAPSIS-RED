using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("TipoExclusion")]
    public class TipoExclusion : EntidadBase
    {
        public int TipoExclusionId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar")]
        public string Nombre { get; set; }
    }
}
