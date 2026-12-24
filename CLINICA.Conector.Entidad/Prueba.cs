using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.Conector.Entidad
{
    [Table("Prueba")]
    public class Prueba : EntidadBase
    {
        public int PruebaId { get; set; }
        public string Descripcion { get; set; }
        public string CodigoUnico { get; set; }
        public int CodigoUnicoExamen { get; set; }
        public string ResultadoPrueba { get; set; }
        public int EstadoMaglumiId { get; set; }
        public string FechaProcesaMaglumi { get; set; }
        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; }
    }
}
