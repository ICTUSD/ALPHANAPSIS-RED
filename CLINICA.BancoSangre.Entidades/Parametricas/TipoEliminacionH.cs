using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("TipoEliminacionH")]
    public class TipoEliminacionH : EntidadBase
    {
        public int TipoEliminacionHId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar")]
        public string Nombre { get; set; }

        [ForeignKey("CorrelativoId")]
        public virtual Correlativo Correlativo { get; set; }

        public int? CorrelativoId { get; set; }
    }

    public class ListarTipoEliminacion
    {
        public int TipoEliminacionHId { get; set; }
        public string Nombre { get; set; }
    }
}
