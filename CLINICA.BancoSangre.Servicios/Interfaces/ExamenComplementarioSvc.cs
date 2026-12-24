using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class ExamenComplementarioSvc : ServiceProvider
    {
        public abstract ExamenComplementario ObtenerExamenComplementario(int examenComplementarioId);


    }
}
