using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class PreguntaSvc : ServiceProvider
    {
        public abstract List<PreguntaRespuesta> ListarPregunta(int Periodo);
    }
}
