using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Usuario")]
    public  class Usuario : EntidadBase
    {
        public int UsuarioId { get; set; }

        public int? CentroSaludId { get; set; }

        [ForeignKey("CentroSaludId")]
        public virtual CentroSalud CentroSalud { get; set; }

        public int? EspecialidadId { get; set; }

        [ForeignKey("EspecialidadId")]
        public virtual Especialidad Especialidad { get; set; }

        [Required]
        [MaxLength(20)]
        [Column(TypeName = "varchar")]

        public string Codigo { get; set; }

        [MaxLength(50)]
        [Column(TypeName = "varchar")]
        public string Password { get; set; }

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

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar")]
        public string CorreoElectronico { get; set; }

        [Required]
        [MaxLength(40)]
        [Column(TypeName = "varchar")]
        public string Username { get; set; }
         
        [NotMapped]
        public string CargoNombre { get; set; }
        [NotMapped]
        public List<Perfil> ListaPerfiles { get; set; }
        public DateTime? FechaIngreso { get; set; }


        public int? CargoId { get; set; }

        [ForeignKey("CargoId")]
        public virtual Cargo Cargo { get; set; }


        [NotMapped]
        public List<int> ListaIdsPerfiles { get; set; }

        [NotMapped]
        public string FechaIngresoStr
        {
            get { return this.FechaIngreso.HasValue ? this.FechaIngreso.Value.ToString("dd/MM/yyyy") : ""; }
        }

        //[Required]
        public DateTime? FechaCese { get; set; }
        
        [MaxLength(40)]
        [Column(TypeName = "varchar")]
        public string UsuarioInterface { get; set; }

        [NotMapped]
        public string FechaCeseStr
        {
            get { return this.FechaCese.HasValue ? this.FechaCese.Value.ToString("dd/MM/yyyy") : ""; }
        }
        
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

        [NotMapped]
        public string PerfilesCadena { get; set; }

        public bool UsuarioAplicacion { get; set; }

    }

    public class UsuarioLogin {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
