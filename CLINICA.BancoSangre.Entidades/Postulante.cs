using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Postulante")]
    public class Postulante : EntidadBase
    {
        public int PostulanteId { get; set; }

        [ForeignKey("GrupoId")]
        public virtual Grupo Grupo { get; set; }
        public int? GrupoId { get; set; }
        [ForeignKey("FactorId")]
        public virtual Factor Factor { get; set; }
        public int? FactorId { get; set; }
        [ForeignKey("TipoDonacionId")]
        public virtual TipoDonacion TipoDonacion { get; set; }
        public int? TipoDonacionId { get; set; }
        public string CodigoPostulante { get; set; }
        //public string CodigoDonante { get; set; }
        [MaxLength(20)]
        [Column(TypeName = "varchar")]
        public string CodigoInterno { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string FechaNacimientoStr
        {
            get
            {
                if (FechaNacimiento.ToString("dd/MM/yyyy") != "01/01/0001")
                    return FechaNacimiento.ToString("dd/MM/yyyy");
                else
                    return "";
            }
        }
        public string Sexo { get; set; }
        public string SexoStr
        {
            get
            {

                return Sexo == "M" ? "Masculino" : (Sexo == "F" ? "Femenino" : "");

            }
        }
        public string LugarNacimiento { get; set; }
        public string LugarProcedencia { get; set; }
        public string CentroTrabajo { get; set; }
        [ForeignKey("EstadoCivilId")]
        public virtual EstadoCivil EstadoCivil { get; set; }
        public int? EstadoCivilId { get; set; }
        public string Domicilio { get; set; }
        public string LugarDomicilio { get; set; }
        public string LugarDomicilioStr { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string Ocupacion { get; set; }
        public int EntrevistadorId { get; set; }
        [NotMapped]
        public string NombreCompleto
        {
            get
            {
                return string.Format("{0} {1} {2}", Nombres, ApellidoPaterno, ApellidoMaterno).ToUpper();
            }
        }
        public string NumeroDocumento { get; set; }
        [ForeignKey("TipoDocumentoId")]
        public virtual TipoDocumento TipoDocumento { get; set; }
        public int? TipoDocumentoId { get; set; }
        public string LugarNacimientoStr { get; set; }
        public string LugarProcedenciaStr { get; set; }
        public bool? PuedeDonar { get; set; }
        public DateTime? FechaHastaCuandoNoPuedeDonar { get; set; }
        public string FechaHastaCuandoNoPuedeDonarStr
        {
            get
            {
                return FechaHastaCuandoNoPuedeDonar == null ? "" : FechaHastaCuandoNoPuedeDonar.Value.ToString("dd/MM/yyyy");
            }
        }
        public string Observacion { get; set; }
        public string Correo { get; set; }
        public string Viaje { get; set; }
        public string Permanencia { get; set; }
        [Column(TypeName = "DATE")]
        public DateTime? FechaViaje { get; set; }
        public string FechaViajeStr
        {
            get
            {
                return FechaViaje == null ? "" : FechaViaje.Value.ToString("dd/MM/yyyy");
            }
        }
        public string ObservacionViaje { get; set; }
        public string LugarDireccionStr { get; set; }
        public string LugarDireccion { get; set; }
        [NotMapped]
        public int TipoDonanteId { get; set; }
        [NotMapped]
        public string CodigoPostulanteManual { get; set; }
    }

    public class DataReniecGen
    {

        public string status { get; set; }
        public string message { get; set; }
        public string success { get; set; }
        public DataReniecUser data { get; set; }
    }
    public class DataReniecUser
    {

        public string numero { get; set; }
        public string nombres { get; set; }
        public string apellido_paterno { get; set; }
        public string apellido_materno { get; set; }
        public string departamento { get; set; }
        public string provincia { get; set; }
        public string distrito { get; set; }
        public string direccion { get; set; }
        public string ubigeo_reniec { get; set; }
        public string ubigeo_sunat { get; set; }
        public string fecha_nacimiento { get; set; }
        public string sexo { get; set; }
    }

    public class FindPostulante
    {
        public int PostulanteId { get; set; }
        public string CodigoPostulante { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public int? EstadoCivilId { get; set; }
        public int? TipoDocumentoId { get; set; }
        public string NumeroDocumento { get; set; }
        public string Sexo { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Domicilio { get; set; }
        public string LugarDireccion { get; set; }
        public string LugarDireccionStr { get; set; }
        public int? GrupoId { get; set; }
        public int? FactorId { get; set; }
        public int? TipoDonacionId { get; set; }
        public string LugarNacimiento { get; set; }
        public string LugarNacimientoStr { get; set; }
        public string LugarProcedencia { get; set; }
        public string LugarProcedenciaStr { get; set; }
        public string CentroTrabajo { get; set; }
        public string Ocupacion { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string Correo { get; set; }
        public string Viaje { get; set; }
        public DateTime? FechaViaje { get; set; }
        public string Permanencia { get; set; }
        public string ObservacionViaje { get; set; }
        public bool? PuedeDonar { get; set; }
        public string CreadoPor { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool FlagActivo { get; set; }
        public bool FlagEliminado { get; set; }
    }

}
