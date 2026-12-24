using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("OpcionUsuario")]
   public class OpcionUsuario : EntidadBase
    {
        public int OpcionUsuarioId { get; set; }
        public int? UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; }

        public int? OpcionId { get; set; }

        [ForeignKey("OpcionId")]
        public virtual Opcion Opcion { get; set; }
        [NotMapped]
        public bool State { get {
                return OpcionUsuarioId > 0;
            } }
    }
}
