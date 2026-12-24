using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    public class ReporteEstadisticaPronH
    {
        public string FechaProceso { get; set; }
        public List<ReporteCuadro_I> ReporteCuadro_I { get; set; }
        public ReporteCuadro_II ReporteCuadro_II { get; set; }
        public ReporteCuadro_III ReporteCuadro_III { get; set; }
        public ReporteCuadro_IV ReporteCuadro_IV { get; set; }
        public ReporteCuadro_V ReporteCuadro_V { get; set; }
        public ReporteCuadro_VI ReporteCuadro_VI { get; set; }
        public ReporteCuadro_VII ReporteCuadro_VII { get; set; }
        public List<ReporteCuadro_VIII> ReporteCuadro_VIII { get; set; }
        public ReporteCuadro_XI ReporteCuadro_XI { get; set; }
        public List<ReporteCuadro_XII> ReporteCuadro_XII { get; set; }
        public List<ReporteCuadro_XIV> ReporteCuadro_XIV { get; set; }
        public List<ReporteTendenciaPronH> TendenciaMensual { get; set; }
        public ReporteResumenProcesoPronH ResumenProceso { get; set; }
    }

    public class ReporteTendenciaPronH
    {
        public int Orden { get; set; }
        public string Etiqueta { get; set; }
        public string Detalle { get; set; }
        public int PostulantesEvaluados { get; set; }
        public int DonacionesCompletas { get; set; }
    }

    public class ReporteResumenProcesoPronH
    {
        public int PostulantesEvaluados { get; set; }
        public int DonacionesCompletas { get; set; }
    }

    public class ReporteCuadro_I
    {
        public int CuadroId { get; set; }
        public string Descripcion { get; set; }
        public int PExcluidos { get; set; }
        public int PDiferidos { get; set; }
        public int DIncompleta { get; set; }
        public int DCompleta { get; set; }
        public int PTotales { get; set; }
        public bool FilaTotal { get; set; }

    }
    public class ReporteCuadro_II
    {        
        public int Voluntaria { get; set; }
        public int Reposicion { get; set; }
        public int Remunerado { get; set; }
        public int Total { get; set; }
    }
    public class ReporteCuadro_III
    {
        public int PesoBajo { get; set; }
        public int HemoBaja { get; set; }
        public int AfeccMedica { get; set; }
        public int AltoRiesgo { get; set; }
        public int HistViajes { get; set; }
        public int Otros { get; set; }
        public int Total { get; set; }

    }
    public class ReporteCuadro_IV
    {
        public int Hombres { get; set; }
        public int Mujeres { get; set; }
        public int Total { get; set; }

    }
    public class ReporteCuadro_V
    {
        public int EdadMenor18 { get; set; }
        public int EdadEntre18y24 { get; set; }
        public int EdadEntre25y44 { get; set; }
        public int EdadEntre45y64 { get; set; }
        public int EdadMayor65 { get; set; }

    }
    public class ReporteCuadro_VI
    {
        public int VoluntariaPriDon { get; set; }
        public int VoluntariaRep { get; set; }
        public int Reposicion { get; set; }
        public int Remunerado { get; set; }
        public int Total { get; set; }

    }
    public class ReporteCuadro_VII
    {
        public int VoluntariaPriDon { get; set; }
        public int VoluntariaRep { get; set; }
        public int Reposicion { get; set; }
        public int Remunerado { get; set; }
        public int Total { get; set; }

    }

    public class ReporteCuadro_VIII
    {
        public int VIHTAMI { get; set; }
        public int VIHREAC { get; set; }
        public int VIHGRIS { get; set; }
        public int HBSAGTAMI { get; set; }
        public int HBSAGREAC { get; set; }
        public int HBSAGGRIS { get; set; }
        public int HEPCTAMI { get; set; }
        public int HEPCREAC { get; set; }
        public int HEPCGRIS { get; set; }
        public int ANTIHBCTAMI { get; set; }
        public int ANTIHBCREAC { get; set; }
        public int ANTIHBCGRIS { get; set; }
        public int HTLVTAMI { get; set; }
        public int HTLVREAC { get; set; }
        public int HTLVGRIS { get; set; }
        public int SIFTAMI { get; set; }
        public int SIFREAC { get; set; }
        public int SIFGRIS { get; set; }
        public int CHAGASTAMI { get; set; }
        public int CHAGASREAC { get; set; }
        public int CHAGASGRIS { get; set; }
        public int OTROSTAMI { get; set; }
        public int OTROSREAC { get; set; }
        public int OTROSGRIS { get; set; }
        public int UNIDNOREAC { get; set; }
        public int UNIDREAC { get; set; }
        public bool FilaTotal { get; set; }

    }

    public class ReporteCuadro_XI
    {
        public int UnidColectadas { get; set; }
        public int NOAptas { get; set; }
        public int NOFracc { get; set; }
        public int Fraccionadas { get; set; }
        public int GlobulosRojos { get; set; }
        public int PlasmaFresco { get; set; }
        public int CrioPrecipitado { get; set; }
        public int Plaquetas { get; set; }
        public int PlaquetaAferesis { get; set; }
        public int GlobRojAferesis { get; set; }
        public int PlasmaAferesis { get; set; }
        public int TotalHemo { get; set; }

    }

    public class ReporteCuadro_XII
    {
        public string Descripcion { get; set; }
        public int NroPaciente { get; set; }
        public int SangreTotal { get; set; }
        public int GR { get; set; }
        public int PLASMA { get; set; }
        public int CRIO { get; set; }
        public int PLQ { get; set; }
        public int AFEPLQ { get; set; }
        public int AFEGR { get; set; }
        public bool FilaTotal { get; set; }
        public int Total { get; set; }

    }

    public class ReporteCuadro_XIV
    {
        public int SangreTotal { get; set; }
        public int GR { get; set; }
        public int PLASMA { get; set; }
        public int CRIO { get; set; }
        public int PLQ { get; set; }
        public int AFEPLQ { get; set; }
        public int AFEGR { get; set; }
        public int Total { get; set; }

    }
}
