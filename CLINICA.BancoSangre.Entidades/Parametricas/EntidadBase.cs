using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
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

        public string NombreMes
        {
            get
            {
                var nombreMes = "";
                switch (FechaCreacion.Month)
                {
                    case 1:
                        nombreMes = "Enero";
                        break;
                    case 2:
                        nombreMes = "Febrero";
                        break;
                    case 3:
                        nombreMes = "Marzo";
                        break;
                    case 4:
                        nombreMes = "Abril";
                        break;
                    case 5:
                        nombreMes = "Mayo";
                        break;
                    case 6:
                        nombreMes = "Junio";
                        break;
                    case 7:
                        nombreMes = "Julio";
                        break;
                    case 8:
                        nombreMes = "Agosto";
                        break;
                    case 9:
                        nombreMes = "Setiembre";
                        break;
                    case 10:
                        nombreMes = "Octubre";
                        break;
                    case 11:
                        nombreMes = "Noviembre";
                        break;
                    case 12:
                        nombreMes = "Diciembre";
                        break;
                }
                return nombreMes;
            }
        }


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
        public string EstadoProyecto
        {
            get { return this.FlagActivo ? "Abierto" : "Cerrado"; }
        }
        [NotMapped]
        public string EstadoEliminado
        {
            get { return this.FlagEliminado ? "Eliminado" : "Activo"; }
        }

        [NotMapped]
        public string FechaCreacionStr
        {
            get { return this.FechaCreacion.ToString("dd/MM/yyyy"); }
        }

        [NotMapped]
        public string FechaCreacionHoraStr
        {
            get { return this.FechaCreacion.ToString("dd/MM/yyyy HH:MM"); }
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
