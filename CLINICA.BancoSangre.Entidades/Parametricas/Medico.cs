using CLINICA.BancoSangre.Utilitarios;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Medico")]
    public class Medico : EntidadBase
    {
        public int MedicoId { get; set; }


        [MaxLength(20)]
        [Column(TypeName = "varchar")]
        public string CodigoInterno { get; set; }

        [MaxLength(20)]
        [Column(TypeName = "varchar")]
        public string NroColegiatura { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar")]
        public string ApellidoPaterno { get; set; }

        [MaxLength(100)]
        [Column(TypeName = "varchar")]
        public string ApellidoMaterno { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar")]
        public string Nombres { get; set; }

        public int? EspecialidadId { get; set; }

        [ForeignKey("EspecialidadId")]
        public virtual Especialidad Especialidad { get; set; }

        [MaxLength(100)]
        [Column(TypeName = "varchar")]
        public string CorreoElectronico { get; set; }

        public int? CargoId { get; set; }

        [ForeignKey("CargoId")]
        public virtual Cargo Cargo { get; set; }
        public string Sexo { get; set; }
        public string SexoStr
        {
            get
            {

                return Sexo == "M" ? "Masculino" : (Sexo == "F" ? "Femenino" : "");

            }
        }
        public DateTime? FechaNacimiento { get; set; }
       
        public int? TipoDocumentoId { get; set; }
        public string NroDocumento { get; set; }
        [NotMapped]
        public string FechaNacimientoStr
        {
            get { return this.FechaNacimiento.HasValue ? this.FechaNacimiento.Value.ToString("dd/MM/yyyy") : null; }
        }
        [NotMapped]
        public string CargoNombre { get; set; }

        [NotMapped]
        public string NombreCompleto
        {

            get { return string.Format("{0} {1}, {2}", this.ApellidoPaterno, this.ApellidoMaterno, this.Nombres); }
        }

        [NotMapped]
        public string NombreCompletoAlt
        {

            get { return string.Format("{2} {0} {1}", this.ApellidoPaterno, this.ApellidoMaterno, this.Nombres); }

        }
       
        public string Codigo
        {
            get
            {
                var sufijo = Util.GetEnumDescription(TipoCorrelativo.MEDICO).ToString();

              
                 var cod = MedicoId == 0 ? "0000000" : MedicoId.ToString().PadLeft(7,'0');

                return string.Format("{0}{1}", sufijo, cod); ;
            }
        }
    }

    public class FindMedico
    {
        public string Codigo { get; set; }
        public int MedicoId { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public int? TipoDocumentoId { get; set; }
        public string NroDocumento { get; set; }
        public string Sexo { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int? EspecialidadId { get; set; }
        public int? CargoId { get; set; }
        public string CorreoElectronico { get; set; }
        public string NroColegiatura { get; set; }

    }
}
