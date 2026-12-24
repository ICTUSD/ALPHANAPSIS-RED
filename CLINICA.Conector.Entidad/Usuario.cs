using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.Conector.Entidad
{
    [Table("Usuario")]
    public class Usuario : EntidadBase
    {
        public int UsuarioId { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Documento { get; set; }
        public string NumeroOrden { get; set; }
        public int Edad { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Sexo { get; set; }
        public string TramaEnvio { get; set; }
        public string TramaResultado { get; set; }        
       
        [NotMapped]
        public List<Prueba> Pruebas { get; set; }
    }
}
