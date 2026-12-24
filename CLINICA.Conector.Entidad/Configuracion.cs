using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.Conector.Entidad
{
    [Table("Configuracion")]
    public class Configuracion : EntidadBase
    {
        public int ConfiguracionId { get; set; }

        [Required]
        [Column(TypeName = "VARCHAR")]
        [MaxLength(50)]
        public string Parametro { get; set; }

        [Required]
        [MaxLength(100)]
        public string Valor { get; set; }

        [Required]
        [Column(TypeName = "VARCHAR")]
        [MaxLength(250)]
        public string Descripcion { get; set; }

    }
}
