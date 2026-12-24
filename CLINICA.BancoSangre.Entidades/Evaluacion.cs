using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("Evaluacion")]
    public class Evaluacion : EntidadBase
    {
        public int EvaluacionId { get; set; }
        public int? PostulanteId { get; set; }
        [ForeignKey("PostulanteId")]
        public virtual Postulante Postulante { get; set; }
        public int? ReceptorId { get; set; }
        [ForeignKey("ReceptorId")]
        public virtual Receptor Receptor { get; set; }
        public int? ReceptorConsultorioId { get; set; }
        [ForeignKey("ReceptorConsultorioId")]
        public virtual ReceptorConsultorio ReceptorConsultorio { get; set; }
        [ForeignKey("BSAnalisisId")]
        public virtual BSAnalisis BSAnalisis { get; set; }
        public int? BSAnalisisId { get; set; }
        public int? EstadoEvaluacionId { get; set; }
        public string EstadoEvaluacionStr
        {
            get
            {
                return this.EstadoEvaluacionId.HasValue ? Util.GetEnumDescription((EstadoEvaluacion)this.EstadoEvaluacionId) : "PENDIENTE";
            }
        }
        public string CodigoEvaluacion { get; set; }
        public int? ExamenClinicoId { get; set; }
        [ForeignKey("ExamenClinicoId")]
        public virtual ExamenClinico ExamenClinico { get; set; }
        public int? ExamenComplementarioId { get; set; }
        [ForeignKey("ExamenComplementarioId")]
        public virtual ExamenComplementario ExamenComplementario { get; set; }

        public string CodigoPostulante { get; set; }
        [NotMapped]
        public string NombreCompleto { get; set; }
        public string NombrePostulanteEtiqueta
        {
            get { return NombreCompleto == null ? "" : NombreCompleto.Length > 21 ? NombreCompleto.Substring(0, 21).ToString() : NombreCompleto; }
        }
        [NotMapped]
        public string NroBolsa { get; set; }
        [NotMapped]
        public string CodigoFabBolsa { get; set; }
        //[NotMapped]
        //public string NroLote { get; set; }
        [NotMapped]
        public bool? TamizajeApto { get; set; }
        [NotMapped]
        public string TamizajeResultado
        {
            get { return this.TamizajeApto.HasValue ? this.TamizajeApto == true ? "APTO" : "NO APTO" : "PENDIENTE"; }
        }
        [NotMapped]
        public int? AlmacenRegistroId { get; set; }
        [NotMapped]
        public bool Almacenado { get; set; }
        [NotMapped]
        public string CentroSalud { get; set; }
        [NotMapped]
        public bool FlagPruebas { get; set; }
        [NotMapped]
        public bool FlagFracciona { get; set; }
        [NotMapped]
        public string Fraccionado
        {
            get { return this.FlagFracciona ? "REALIZADO" : "PENDIENTE"; }
        }
        public DateTime? FechaNumeroLoteCandidato { get; set; }
        public string NumeroLoteCandidato { get; set; }
        public string NumeroLoteDonante { get; set; }
        public string NumeroLoteTemporal { get; set; }
        public int? TipoEvaluacionId { get; set; }
        public string TipoEvaluacion
        {
            get
            {
                return this.TipoEvaluacionId.HasValue ? Util.GetEnumDescription((TipoEvaluacion)this.TipoEvaluacionId) : "";
            }
        }
        public bool MostrarExtraccion { get; set; }
        public bool MostrarTamizaje { get; set; }
        [ForeignKey("TipoDonacionId")]
        public virtual TipoDonacion TipoDonacion { get; set; }
        public int? TipoDonacionId { get; set; }
        public bool? PrimeraDonacion { get; set; }
        public string PrimeraDonacionStr
        {
            get
            {
                return this.PrimeraDonacion.HasValue ? ((PrimeraDonacion.Value) ? "Primera Vez" : "Reiterativo") : "No Indica";
            }
        }
        [NotMapped]
        public string NombreGrupo { get; set; }
        [NotMapped]
        public int GrupoId { get; set; }
        [NotMapped]
        public int? GrupoRecepId { get; set; }
        [NotMapped]
        public string NombreFactor { get; set; }
        [NotMapped]
        public int FactorId { get; set; }
        [NotMapped]
        public int? FactorRecepId { get; set; }
        [NotMapped]
        public DateTime? FechaExtraccion { get; set; }
        [NotMapped]
        public DateTime? FechaVcto { get; set; }
        public int? EntrevistaDorId { get; set; }
        public DateTime? FechaEntrevista { get; set; }
        [ForeignKey("EntrevistaDorId")]
        public virtual Usuario EntrevistaDor { get; set; }
        public int? CalificadorId { get; set; }
        [ForeignKey("CalificadorId")]
        public virtual Usuario Calificador { get; set; }
        public DateTime? FechaCalificacion { get; set; }
        public int PeriodoFicha { get; set; }
        public string FechaCodBarra
        {
            get
            {
                var fecha = "";

                if (this.FechaExtraccion.HasValue)
                    fecha = FechaExtraccion.HasValue ? FechaExtraccion.Value.ToString("dd/MM/yyyy") : "";
                else
                    fecha = FechaNumeroLoteCandidato.HasValue ? FechaNumeroLoteCandidato.Value.ToString("dd/MM/yyyy") : "";

                //if (this.TipoEvaluacionId.HasValue)
                //{
                //    if ((int)BancoSangre.Utilitarios.TipoEvaluacion.Candidato == TipoEvaluacionId.Value)
                //        fecha = FechaNumeroLoteCandidato.HasValue ? FechaNumeroLoteCandidato.Value.ToString("dd/MM/yyyy") : "";
                //    if ((int)BancoSangre.Utilitarios.TipoEvaluacion.Donante == TipoEvaluacionId.Value)
                //        fecha = FechaExtraccion.HasValue ? FechaExtraccion.Value.ToString("dd/MM/yyyy") : "";
                //}

                return fecha;
            }
        }
        public string FechaCvtoStr
        {
            get
            {
                var fecha = "";

                if (this.FechaVcto.HasValue)
                    fecha = FechaVcto.Value.ToString("dd/MM/yyyy");

                return fecha;
            }
        }
        public string NroLoteCodBarra
        {
            get
            {
                var sufijo = Util.Get<string>("Sufijo.Candidato");
                var Nrolote = "";

                if (this.NumeroLoteDonante != null)
                    Nrolote = "Lote " + NumeroLoteDonante;
                else if (this.NumeroLoteCandidato != null)
                    Nrolote = (string.IsNullOrEmpty(sufijo) ? "CD" : sufijo) + NumeroLoteCandidato;

                //if (this.TipoEvaluacionId.HasValue)
                //{
                //    if ((int)BancoSangre.Utilitarios.TipoEvaluacion.Candidato == TipoEvaluacionId.Value)
                //        Nrolote = "CD " + NumeroLoteCandidato;
                //    if ((int)BancoSangre.Utilitarios.TipoEvaluacion.Donante == TipoEvaluacionId.Value)
                //        Nrolote = NumeroLoteDonante == null ? "" : "Lote " + NumeroLoteDonante;
                //}

                return Nrolote;
            }
        }
        public string NroLoteCodEquipo
        {
            get
            {
                var Nrolote = "";

                //if (this.NumeroLoteDonante != null)
                //    Nrolote = NumeroLoteDonante.  PadLeft(11, '0');
                //else
                //{
                //    if (this.NumeroLoteCandidato != null)
                //        Nrolote = NumeroLoteCandidato.PadLeft(11, '0');
                //}
                Nrolote = this.NroLoteBolsa;
                //if (this.TipoEvaluacionId.HasValue)
                //{
                //    if ((int)BancoSangre.Utilitarios.TipoEvaluacion.Candidato == TipoEvaluacionId.Value)
                //        Nrolote = "CD " + NumeroLoteCandidato;
                //    if ((int)BancoSangre.Utilitarios.TipoEvaluacion.Donante == TipoEvaluacionId.Value)
                //        Nrolote = NumeroLoteDonante == null ? "" : "Lote " + NumeroLoteDonante;
                //}

                return Nrolote;
            }
        }
        public string NroLote
        {
            get
            {
                var sufijo = Util.Get<string>("Sufijo.Candidato");
                var Nrolote = "";

                if (this.NumeroLoteDonante != null)
                    Nrolote = NumeroLoteDonante;
                else if (this.NumeroLoteCandidato != null)
                    Nrolote = (string.IsNullOrEmpty(sufijo) ? "" : sufijo) + NumeroLoteCandidato;

                return Nrolote;
            }
        }
        public int? InstitucionId { get; set; }
        [ForeignKey("InstitucionId")]
        public virtual Institucion Institucion { get; set; }
        public string CodigoPronahebas { get; set; }
        public int? NroPostulante { get; set; }
        public string NroPostulanteStr
        {
            get
            {
                var NroPost = "";

                //if (this.FechaCreacion != null && this.NroPostulante.HasValue)
                //    NroPost = this.FechaCreacion.Year.ToString() + "" +
                //                    this.FechaCreacion.Month.ToString().PadLeft(2, '0') + "" +
                //                    this.FechaCreacion.Day.ToString().PadLeft(2, '0') + "" + this.NroPostulante.ToString().PadLeft(3, '0');
                NroPost = this.CodigoPostulante;
                return NroPost;
            }
        }
        public string NroLoteBolsa { get; set; }
        [ForeignKey("TipoDonanteId")]
        public virtual TipoDonante TipoDonante { get; set; }
        public int? TipoDonanteId { get; set; }
        [ForeignKey("TipoExclusionId")]
        public virtual TipoExclusion TipoExclusion { get; set; }
        public int? TipoExclusionId { get; set; }
        public bool? PuedeDonar { get; set; }
        public DateTime? FechaHastaCuandoNoPuedeDonar { get; set; }
        public string FechaHastaCuandoNoPuedeDonarStr
        {
            get
            {
                return FechaHastaCuandoNoPuedeDonar == null ? "" : FechaHastaCuandoNoPuedeDonar.Value.ToString("dd/MM/yyyy");
            }
        }
        public string Observacion { get; set; }
        public bool? AceptaDonar { get; set; }
        public int? TipoParentescoId { get; set; }
        public int? DescarteDonacionNivelId { get; set; }
        public string DescarteDonacionObservacion { get; set; }
        public DateTime? DescarteDonacionFecha { get; set; }
        public string DescarteDonacionUsuario { get; set; }

        [NotMapped]
        public int TipoEliminacionEId { get; set; }
        [NotMapped]
        public TotalRegistros TotalRegistros { get; set; }
    }

    [NotMapped]
    public class TotalRegistros
    {
        public string Descripcion
        {
            get
            {
                return "TOTAL";
            }
        }

        public int NroRegistros { get; set; }

    }


    public class UltimaEvaluacion
    {

        public int NroDonaciones { get; set; }

    }

    public class UltimaEvaluacionInfo
    {
        public string Sexo { get; set; }
        public string FechaTamizaje { get; set; }
        public int MesesTranscurridos { get; set; }
        public string NroDonaciones { get; set; }

    }

    public class ListaParentesco
    {
        public int TipoParentescoId { get; set; }
        public string Nombre { get; set; }

    }

    /// <summary>
    /// Resumen clínico de las evaluaciones de un donante. Se utiliza únicamente
    /// para mostrar la trazabilidad, por lo que no representa una tabla física.
    /// </summary>
    public class HistorialClinicoDonante
    {
        public int EvaluacionId { get; set; }
        public string CodigoEvaluacion { get; set; }
        public string FechaEvaluacion { get; set; }
        public string Lote { get; set; }
        public string NombreReceptor { get; set; }
        public string HistoriaClinica { get; set; }
        public string CodigoReceptor { get; set; }
        public string TipoDocumentoReceptor { get; set; }
        public string DocumentoReceptor { get; set; }
        public string CodigoInternoReceptor { get; set; }
        public string GrupoFactorReceptor { get; set; }
        public string GrupoFactorDonante { get; set; }
        public string FenotipoRH { get; set; }
        public string SexoEdadReceptor { get; set; }
        public string ClaseDonante { get; set; }
        public string TipoDonacion { get; set; }
        public string Parentesco { get; set; }
        public string EstadoEvaluacion { get; set; }
        public string AceptaDonar { get; set; }
        public string TipoExclusion { get; set; }
        public string FechaRestriccion { get; set; }
        public string Observacion { get; set; }
        public string ResultadoTamizaje { get; set; }
        public int? NivelReaccionId { get; set; }
        public string ReaccionVasovagal { get; set; }
        public string ObservacionReaccion { get; set; }
        public string FechaReaccion { get; set; }
    }

    public class ListaEvaluacionHistorico
    {
        public int EvaluacionId { get; set; }
        public string NroLoteCodBarra { get; set; }
        public string FechaExtraccionStr { get; set; }
        public string EstadoEvaluacionStr { get; set; }
        public string TamizajeResultado { get; set; }

    }

    public class QryConsultaDonates
    {
        public string FechaEvaluacion { get; set; }
        public string Paciente { get; set; }
        public string Lote { get; set; }
        public string Donante { get; set; }
        public string Sexo { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string Edad { get; set; }
        public string GS { get; set; }
        public string Direccion { get; set; }
        public string TipoDonacion { get; set; }
        public string TipoParentesco { get; set; }
        public string Evaluacion { get; set; }
        public string FechaExlusion { get; set; }
        public string Exclusion { get; set; }
        public string Tamizaje { get; set; }
        public string Celular { get; set; }
        public TotalRegistros TotalRegistros { get; set; }
    }
    public class QryInfoExclusion
    {
        public int EstadoEva { get; set; }
        public bool PuedeDonar { get; set; }
        public string FechaExclusion { get; set; }
        public string Mensaje { get; set; }
    }

    public class DescarteDonacionInfo
    {
        public int EvaluacionId { get; set; }
        public int? NivelId { get; set; }
        public string Observacion { get; set; }
        public DateTime? Fecha { get; set; }
        public string Usuario { get; set; }
        public string NivelDescripcion
        {
            get
            {
                return NivelId.HasValue
                    ? Util.GetEnumDescription((NivelDescarteDonacion)NivelId.Value)
                    : string.Empty;
            }
        }
        public string FechaStr
        {
            get
            {
                return Fecha.HasValue ? Fecha.Value.ToString("dd/MM/yyyy HH:mm") : string.Empty;
            }
        }
    }
    public class QryMensajeExclusion
    {
        public string Mensaje { get; set; }
    }
}
