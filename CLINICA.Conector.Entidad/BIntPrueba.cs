using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.Conector.Entidad
{
    [Table("BIntPrueba")]
    public class BIntPrueba : EntidadBase
    {
        public int BIntPruebaId { get; set; }

        public int BIntPostulanteId { get; set; }
        [ForeignKey("BIntPostulanteId")]
        public virtual BIntPostulante BIntPostulante { get; set; }

        public string Descripcion { get; set; }
        public string CodigoUnico { get; set; }
        public int CodigoUnicoExamen { get; set; }

        public string ResultadoPrueba { get; set; }        
        public decimal Valor { get; set; }
        public string ValorReferencia { get; set; }
        public string Unidad { get; set; }
        public int EstadoMaglumiId { get; set; }
        public string FechaProcesaMaglumi { get; set; }

        public DateTime? FechaProcesamiento { get; set; }
        public int? EstadoInterfaz { get; set; }
        
    }
}
