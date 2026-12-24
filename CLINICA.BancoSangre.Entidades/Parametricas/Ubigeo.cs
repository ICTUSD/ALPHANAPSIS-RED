using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Ubigeo")]
    public class Ubigeo : EntidadBase
    {
        public int UbigeoId { get; set; }
        [MaxLength(6)]
        [Column(TypeName = "varchar")]
        public string Codigo { get; set; }
        [MaxLength(2)]
        [Column(TypeName = "varchar")]
        public string DepartamentoId { get; set; }
        [MaxLength(50)]
        [Column(TypeName = "varchar")]
        public string Departamento { get; set; }
        [MaxLength(2)]
        [Column(TypeName = "varchar")]
        public string ProvinciaId { get; set; }
        [MaxLength(50)]
        [Column(TypeName = "varchar")]
        public string Provincia { get; set; }
        [MaxLength(2)]
        [Column(TypeName = "varchar")]
        public string DistritoId { get; set; }
        [MaxLength(50)]
        [Column(TypeName = "varchar")]
        public string Distrito { get; set; }

        [NotMapped]
        public string DepartamentoProvinciaDistrito { get {
                return string.Format("{0} - {1} - {2}", Departamento, Provincia, Distrito);
            } }
        [NotMapped]
        public string DepartamentoProvincia
        {
            get
            {
                return string.Format("{0} - {1}", Departamento, Provincia);
            }
        }



    }
}
