using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("TipoCentroSalud")]
    public class TipoCentroSalud : EntidadBase
    {
        public int TipoCentroSaludId { get; set; }
        [Required]
        [Column(TypeName = "VARCHAR")]
        [MaxLength(250)]
        public string Nombre { get; set; }
    }
}
