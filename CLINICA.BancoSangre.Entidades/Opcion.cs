using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Opcion")]
   public class Opcion : EntidadBase
    {
        public int OpcionId { get; set; }        
        public string Etiqueta { get; set; }
        public string Url { get; set; }
        public int? ParentId { get; set; }
        public int? Orden { get; set; }
    }
}
