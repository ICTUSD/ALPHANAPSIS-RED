using System.ComponentModel.DataAnnotations.Schema;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("DXSAlidaHemo")]
    public class DXSAlidaHemo : EntidadBase
    {
        public int DXSAlidaHemoId { get; set; }

        public string Descripcion { get; set; }
    }
}
