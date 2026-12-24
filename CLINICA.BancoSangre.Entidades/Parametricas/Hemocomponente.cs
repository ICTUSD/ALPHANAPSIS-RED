using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Hemocomponente")]
    public class Hemocomponente : EntidadBase
    {
        public int HemocomponenteId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar")]
        public string Nombre { get; set; }

        [ForeignKey("CorrelativoId")]
        public virtual Correlativo Correlativo { get; set; }

        public int? CorrelativoId { get; set; }

        public decimal? Valor { get; set; }
        public decimal? Importe { get; set; }
        public int? Vigencia { get; set; }
        public string Abreviatura { get; set; }
        public bool? Aferesis { get; set; }
        public bool? Crioprecipitado { get; set; }
        public bool? Plasma { get; set; }
        public bool? SalidaCompleta { get; set; }
        public bool? Compatibilidad { get; set; }
        public string VigenciaStr
        {
            get
            {
                return Vigencia == null ? "" : Vigencia.Value.ToString();
            }
        }
        [NotMapped]
        public DateTime? FechaVencimiento { get; set; }
        [NotMapped]
        public string FechaVencimientoStr
        {
            get
            {
                return (FechaVencimiento != null) ? FechaVencimiento.Value.ToString("dd/MM/yyyy") : "";
            }
        }
        [NotMapped]
        public int? TipoEntregaId { get; set; }
        [NotMapped]
        public string TipoEntregaStr
        {
            get
            {
                if (TipoEntregaId != null)
                {
                    var obj = new TipoEntrega();
                    if (TipoEntregaId == (int)TipoEntrega.Programada)
                        obj = TipoEntrega.Programada;
                    if (TipoEntregaId == (int)TipoEntrega.Urgente)
                        obj = TipoEntrega.Urgente;
                    if (TipoEntregaId == (int)TipoEntrega.MuyUrgente)
                        obj = TipoEntrega.MuyUrgente;

                    return Util.GetEnumDescription(obj);
                }
                return "";

            }
        }
    }
}
