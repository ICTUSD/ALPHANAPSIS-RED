using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("UsuarioPerfil")]
    public class UsuarioPerfil : EntidadBase
    {
        public int UsuarioPerfilId { get; set; }

        public int UsuarioId { get; set; }
        public int PerfilId { get; set; }

        [ForeignKey("PerfilId")]
        public virtual Perfil Perfil { get; set; }

        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; }

        [ForeignKey("CorrelativoId")]
        public virtual Correlativo Correlativo { get; set; }

        public int? CorrelativoId { get; set; }
    }
}
