using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class ExamenClinicoSvc : ServiceProvider
    {
        public abstract ExamenClinico ObtenerExamenClinico(int examenClinicoId);


    }
}
