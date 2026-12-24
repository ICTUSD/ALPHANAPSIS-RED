using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Procedencia")]
    public class Procedencia : EntidadBase
    {
        public int ProcedenciaId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar")]
        public string Nombre { get; set; }

    }
}
