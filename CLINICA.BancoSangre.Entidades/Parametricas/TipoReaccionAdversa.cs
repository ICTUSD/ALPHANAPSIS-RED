using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("TipoReaccionAdversa")]
    public class TipoReaccionAdversa : EntidadBase
    {
        public int TipoReaccionAdversaId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar")]
        public string Nombre { get; set; }
    }
}
