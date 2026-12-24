using CLINICA.BancoSangre.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class AlmacenHemocomponenteSvc : ServiceProvider
    {
        public abstract void RegistrarHemoMovAlmacen(AlmacenRegistro almacenRegistro);

        public abstract void RegistrarHemoMovAlmacenAdm(AlmacenRegistro almacenRegistro);

        public abstract List<AlmacenRegistro> ListarStockHemocomponente(int? anio, int? mes, int? grupoId, int? hemoId, string estado, int page, int rows, string sidx, string sord, out int nroTotalRegistros);

    }
}
