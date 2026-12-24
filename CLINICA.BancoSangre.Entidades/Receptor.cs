using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Receptor")]
    public class Receptor : EntidadBase
    {
        public int ReceptorId { get; set; }

        [ForeignKey("GrupoId")]
        public virtual Grupo Grupo { get; set; }
        public int? GrupoId { get; set; }

        [ForeignKey("FactorId")]
        public virtual Factor Factor { get; set; }
        public int? FactorId { get; set; }

        public string CodigoReceptor { get; set; }

        [MaxLength(20)]
        [Column(TypeName = "varchar")]
        public string CodigoInterno { get; set; }

        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Sexo { get; set; }
        public string SexoStr
        {
            get
            {

                return Sexo == "M" ? "Masculino" : (Sexo == "F" ? "Femenino" : "");

            }
        }
        public string NombreCompleto
        {
            get
            {
                return string.Format("{1} {2} {0}", Nombres, ApellidoPaterno, ApellidoMaterno).ToUpper();
            }
        }
        public DateTime? FechaNacimiento { get; set; }

        [ForeignKey("TipoDocumentoId")]
        public virtual TipoDocumento TipoDocumento { get; set; }
        public int? TipoDocumentoId { get; set; }
        public string NroDocumento { get; set; }

        public string NroHistoriaClinica { get; set; }

        [NotMapped]
        public string FechaNacimientoStr
        {
            get { return this.FechaNacimiento.HasValue ? this.FechaNacimiento.Value.ToString("dd/MM/yyyy") : null; }
        }
         
        [NotMapped]
        public string Responsable { get; set; }

        /// <summary>
        /// Representación compacta del grupo y factor sanguíneo para listados.
        /// No corresponde a una columna física de la tabla Receptor.
        /// </summary>
        [NotMapped]
        public string GrupoFactor { get; set; }

        public int? InstitucionId { get; set; }
        [ForeignKey("InstitucionId")]
        public virtual Institucion Institucion { get; set; }

        public int? ReceptorConsultorioId { get; set; }

        [NotMapped]
        public TotalRegistros TotalRegistros { get; set; }
        [NotMapped]
        public ReceptorConsultorio ReceptorConsultorio { get; set; }
        [NotMapped]
        public string Edad
        {
            get
            {
                if (this.FechaNacimiento.HasValue)
                {
                    DateTime fechaActual = DateTime.Today;

                    if (this.FechaNacimiento > fechaActual)
                    {
                        return "0";
                    }
                    else
                    {
                        int edad = fechaActual.Year - this.FechaNacimiento.Value.Year;


                        if (this.FechaNacimiento.Value.Month > fechaActual.Month)
                        {
                            --edad;
                        }

                        return edad.ToString();
                    }
                }
                else
                    return "";


            }
        }
    }

    public class FindReceptor
    {
        public string CodigoReceptor { get; set; }
        public int ReceptorId { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public int? TipoDocumentoId { get; set; }
        public string NroDocumento { get; set; }
        public string Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public int? GrupoId { get; set; }
        public int? FactorId { get; set; }
    }
}
