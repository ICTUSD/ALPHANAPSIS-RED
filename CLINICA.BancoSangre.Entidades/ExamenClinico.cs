using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("ExamenClinico")]
    public class ExamenClinico :EntidadBase
    {
        public int ExamenClinicoId { get; set; }
        

        public string Peso { get; set; }
        public string Talla { get; set; }
        public string PAmmhg { get; set; }
        public string Pulso { get; set; }
        public string EstadoAccesoVenoso { get; set; }
        public string Observaciones { get; set; }
        public int? ExaminadorId { get; set; }
        [ForeignKey("ExaminadorId")]
        public virtual Usuario Examinador { get; set; }

    }
}
