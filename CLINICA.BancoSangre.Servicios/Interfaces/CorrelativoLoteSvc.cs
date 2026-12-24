using CLINICA.BancoSangre.Entidades;
using System.Collections.Generic;

namespace CLINICA.BancoSangre.Servicios.Interfaces
{
    public abstract class CorrelativoLoteSvc : ServiceProvider
    {
        public abstract CorrelativoLoteDonante ObtenerCorrelativoLoteDonante(string usuario);
        public abstract CorrelativoLoteDonante ObtenerCorrelativoLoteDonanteHD(string usuario, int? tipoDonanteId);
        public abstract CorrelativoLoteDonante ObtenerCorrelativoLoteDonante(string usuario, bool esCorrelativo, string codDonante);
        public abstract int ObtenerCorrelativoLoteDonante();
        public abstract int ObtenerCorrelativoLoteDonanteHD(int? tipoDonanteId);
        public abstract CorrelativoLoteCandidato ObtenerCorrelativoLoteCandidato(string usuario);
        public abstract CorrelativoLoteCandidato ObtenerCorrelativoLoteCandidatoHD(string usuario, int? tipoDonanteId);
        public abstract CorrelativoLoteCandidato ObtenerCorrelativoLoteCandidato(string usuario, bool esCorrelativo, string codCandidato);
        public abstract int ObtenerCorrelativoLoteCandidato();
        public abstract int ObtenerCorrelativoLoteCandidatoHD(int? tipoDonanteId);
        public abstract CorrelativoLoteTemporal ObtenerCorrelativoLoteTemporal(string usuario);
        public abstract int ObtenerCorrelativoLoteTemporal();
    }
}
