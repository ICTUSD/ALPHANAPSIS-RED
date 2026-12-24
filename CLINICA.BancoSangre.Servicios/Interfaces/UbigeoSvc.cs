using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class UbigeoSvc : ServiceProvider
    {
        public abstract List<Ubigeo> ListarDepartamentoProvinciaDistrito(string query);
        public abstract List<Ubigeo> ListarDepartamento();
        public abstract List<Ubigeo> ListarProvincia(string departamentoId);
        public abstract List<Ubigeo> ListarDistrito(string departamentoId, string provinciaId);

    }
}
