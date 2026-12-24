

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("GestionCorrelativo")]
    public class GestionCorrelativo : EntidadBase
    {
        public int GestionCorrelativoId { get; set; }
 
        [Required]
        [Column(TypeName = "INT")]
        public int TipoGestionCorrelativoId { get; set; }

        [Required]
        [Column(TypeName = "VARCHAR")]
        public string CodigoAplicacion { get; set; }
        [Required]
        [Column(TypeName = "VARCHAR")]
        public string Prefijo { get; set; }

        [Required]
        [Column(TypeName = "INT")]
        public int Anio { get; set; }
        [Required]
        [Column(TypeName = "INT")]
        public int Mes { get; set; }

        [Required]
        [Column(TypeName = "INT")]
        public int Valor { get; set; }

        [NotMapped]
        public string ValorStr
        {
            get
            {
               return Valor.ToString();
            }
        }
        [NotMapped]
        public string AnioStr
        {
            get
            {
                return Anio.ToString();
            }
        }

        [NotMapped]
        public string MesStr
        {
            get
            {
                return Mes.ToString().PadLeft(2,'0');
            }
        }

        [NotMapped]
        public string CodigoAutogenerado
        {
            get
            {
               return string.Format("{0}{1}{2}", AnioStr.Substring(2), MesStr, ValorStr);
            }
        }

    }
}
