using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class ProtocoloSvc : ServiceProvider
    {
        public abstract List<Protocolo > ListarProtocolo(int evaluacionId);


    }
}
