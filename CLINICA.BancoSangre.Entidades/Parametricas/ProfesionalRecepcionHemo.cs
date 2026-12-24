using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("ProfesionalRecepcionHemo")]
    public class ProfesionalRecepcionHemo : EntidadBase
    {
        public int ProfesionalRecepcionHemoId { get; set; }

        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public DateTime? FechaNacimiento { get; set; }

        [ForeignKey("TipoDocumentoId")]
        public virtual TipoDocumento TipoDocumento { get; set; }
        public int? TipoDocumentoId { get; set; }

        public string NroDocumento { get; set; }
        public string Sexo { get; set; }
    }
}
