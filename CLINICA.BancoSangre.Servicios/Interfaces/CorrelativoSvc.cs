using CLINICA.BancoSangre.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract partial class CorrelativoSvc : ServiceProvider
    {
        public abstract Correlativo RegistrarCorrelativo(int tipoCorrelativo, string usuario);
        public abstract GestionCorrelativo ObtenerCorrelativo(int tipoGestionCorrelativoId, string usuario);
    }
}
