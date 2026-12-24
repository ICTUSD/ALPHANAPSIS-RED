using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.Conector.Entidad
{
    [Table("BIntPostulante")]
    public class BIntPostulante : EntidadBase
    {
        public int BIntPostulanteId { get; set; }
        public string NumeroOrden { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string NroDocumento { get; set; }
        public string GrupoSanguineo { get; set; }        
        
        public int Edad { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string Sexo { get; set; }
        public int EstadoMaglumiId { get; set; }

        public string TramaEnvio { get; set; }
        public DateTime? FechaEnvio { get; set; }

        public string TramaResultado { get; set; }

        public DateTime? FechaProcesamiento { get; set; }
        public int? EstadoInterfaz { get; set; }

        [NotMapped]
        public List<BIntPrueba> BIntPrueba { get; set; }
    }
}
