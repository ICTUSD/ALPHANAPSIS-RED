using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("ExamenComplementario")]
    public class ExamenComplementario : EntidadBase
    {
        public int ExamenComplementarioId { get; set; }
          
        public string Hematocrito { get; set; }
        public string VDRLRPR { get; set; }
        public string AntiVIH { get; set; }
        public string HBsAg { get; set; }

        public string AntiCoreVHB { get; set; }
        public string AntiVHC { get; set; }


        public string AntiHTLV { get; set; }
        public string AntiChagas { get; set; }
        public string OtrosMalariaBartonella        { get; set; }

        public string GrupoSanguineo { get; set; }
        public string FactorRh { get; set; }
        public string VarianteDu { get; set; }
        public string FenotipoRh { get; set; }
        public int? ResponsableId { get; set; }
        [ForeignKey("ResponsableId")]
        public virtual Usuario Responsable { get; set; }


    }
}
