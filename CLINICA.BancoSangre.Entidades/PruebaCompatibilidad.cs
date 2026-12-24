using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Entidades
{
    [Table("PruebaCompatibilidad")]
    public class PruebaCompatibilidad : EntidadBase
    {
        public int PruebaCompatibilidadId { set; get; }

        public int? ReceptorId { get; set; }
        [ForeignKey("ReceptorId")]
        public virtual Receptor Receptor { get; set; }

        public int? BSAnalisisId { get; set; }
        [ForeignKey("BSAnalisisId")]
        public virtual BSAnalisis BSAnalisis { get; set; }

        [ForeignKey("HemocomponenteId")]
        public virtual Hemocomponente Hemocomponente { get; set; }
        public int? HemocomponenteId { get; set; }

        public int TipoPruebaCompatibilidadId { get; set; }

        public int? TipoReaccionAdversaId { get; set; }
        [ForeignKey("TipoReaccionAdversaId")]
        public virtual TipoReaccionAdversa TipoReaccionAdversa { get; set; }

        [System.ComponentModel.DataAnnotations.MaxLength(1000)]
        public string ObservacionReaccionAdversa { get; set; }

        public int? ResposableId { get; set; }
        [ForeignKey("ResposableId")]
        public virtual Usuario Usuario { get; set; }

        public bool? TarjetaLiss { get; set; }
        public bool? Salina { get; set; }
        public bool? Termica { get; set; }
        public bool? Coombs { get; set; }

        public string ComentarioTarjetaLiss { get; set; }
        public string ComentarioSalina { get; set; }
        public string ComentarioTermica { get; set; }
        public string ComentarioCoombs { get; set; }

        public string ResultadoCompatibilidad
        {
            get
            {
                if (PruebaCompatibilidadId <= 0)
                    return "PENDIENTE";

                string Resultado = "";

                if (this.TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoLISS)
                    Resultado = this.TarjetaLiss.HasValue ? this.TarjetaLiss == true ? "COMPATIBLE" : "INCOMPATIBLE" : "INCOMPATIBLE";

                if (this.TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoTubo)
                {
                    bool dato = true;
                    if (this.Coombs == false || this.Coombs == null)
                        dato = false;
                    if (this.Termica == false || this.Termica == null)
                        dato = false;
                    if (this.Salina == false || this.Salina == null)
                        dato = false;
                    Resultado = dato == true ? "COMPATIBLE" : "INCOMPATIBLE";
                }

                if (this.TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoSinPrueba)
                    Resultado = "SIN PRUEBA";

                return Resultado;
            }
        }

        [NotMapped]
        public string NombreHemocomponente { get; set; }

        [NotMapped]
        public string NroLote { get; set; }

        // Documento del donante de la unidad evaluada. Se usa para enlazar una
        // prueba de compatibilidad con la trazabilidad integral de su lote.
        [NotMapped]
        public string DocumentoPostulante { get; set; }

        public string TipoPruebaCompatibilidadStr
        {
            get
            {
                if (PruebaCompatibilidadId <= 0)
                    return "Sin prueba registrada";

                var obj = new TipoCompatibilidad();
                if (TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoLISS)
                    obj = TipoCompatibilidad.MetodoLISS;
                if (TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoTubo)
                    obj = TipoCompatibilidad.MetodoTubo;
                if (TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoSinPrueba)
                    obj = TipoCompatibilidad.MetodoSinPrueba;

                return Util.GetEnumDescription(obj); //(int)TipoCompatibilidad.MetodoLISS ? "Prueba Método LISS" : (TipoPruebaCompatibilidadId == (int)TipoCompatibilidad.MetodoTubo ? "Prueba Método Tubo" : "");

            }
        }

        public string FechaCompatibilidadStr
        {
            get
            {
                return PruebaCompatibilidadId <= 0 ? "" : FechaCreacion.ToString("dd/MM/yyyy");
            }
        }

        [NotMapped]
        public string FechaCompatibilidadHoraStr
        {
            get
            {
                return PruebaCompatibilidadId <= 0 ? "" : FechaCreacion.ToString("dd/MM/yyyy HH:mm");
            }
        }

        [NotMapped]
        public string GrupoPost { get; set; }
        [NotMapped]
        public string FactorPost { get; set; }
        [NotMapped]
        public string NombreCompletoRecep { get; set; }

        [NotMapped]
        public string NombreCompletoReceptor { get; set; }

        [NotMapped]
        public string DocumentoReceptor { get; set; }

        [NotMapped]
        public string HistoriaClinicaReceptor { get; set; }

        [NotMapped]
        public string NombreResponsable { get; set; }

        [NotMapped]
        public string NombreReaccionAdversa { get; set; }

        public string NombreReceptorEtiqueta
        {
            get
            {

                return NombreCompletoRecep == null ? "" : NombreCompletoRecep.Length > 16 ? NombreCompletoRecep.Substring(0, 16).ToString() : NombreCompletoRecep;
            }
        }
        [NotMapped]
        public string GrupoRecep { get; set; }
        [NotMapped]
        public string FactorRecep { get; set; }
        [NotMapped]
        public string SiglaHemocomponente { get; set; }
        [NotMapped]
        public string NroBolsa { get; set; }
        [NotMapped]
        public string NroBolsaHemo { get; set; }
        [NotMapped]
        public string Volumen { get; set; }
        [NotMapped]
        public string NombreAbreviadoResp { get; set; }
    }

    public class ValidaLoteApto
    {
        public int Resultado { get; set; }
        public string Mensaje { get; set; }
    }
}
