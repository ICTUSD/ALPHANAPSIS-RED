using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.Conector.Entidad
{
    public class EntidadBase
    {
        [Required]
        public bool FlagActivo { get; set; }
        [Required]
        public bool FlagEliminado { get; set; }
        [Required]
        [Column(TypeName = "VARCHAR")]
        [MaxLength(100)]
        public string CreadoPor { get; set; }
        [Required]
        public DateTime FechaCreacion { get; set; }

        [Column(TypeName = "VARCHAR")]
        [MaxLength(100)]
        public string ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }

        [NotMapped]
        public string Estado
        {
            get { return this.FlagActivo ? "Activo" : "Inactivo"; }
        }

        [NotMapped]
        public string FechaCreacionStr
        {
            get { return this.FechaCreacion.ToString("dd/MM/yyyy"); }
        }

        [NotMapped]
        public string FechaModificacionStr
        {
            get { return this.FechaModificacion.HasValue ? this.FechaModificacion.Value.ToString("dd/MM/yyyy") : this.FechaCreacion.ToString("dd/MM/yyyy"); }
        }

        [NotMapped]
        public string ModificadoPorStr
        {
            get { return this.ModificadoPor == null ? this.CreadoPor : this.ModificadoPor; }
        }
    }
}
