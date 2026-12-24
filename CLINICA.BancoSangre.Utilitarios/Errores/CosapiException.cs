using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Utilitarios
{
    /// <summary>
    /// Enumeración que contiene los ids de los tipos de ApplicationDataUtilException que puede lanzar
    /// </summary>
    public enum ExceptionIds : int
    {
         
        ErrorConfiguracion=1,
        ErrorCategoria = 2,
        ErrorActividad = 3,
        ErrorArea = 4,
        ErrorCargo = 5,
        ErrorPerfil = 6,
        ErrorUsuario = 7,
        ErrorProyecto = 8,
        ErrorUnidad = 9,
        ErrorParametro = 11,
        ErrorGrupoTrabajo = 10,
        ErrorConfigurarFeriado = 12,
        ErrorFeriadoProyecto = 13,
        ErrorNotificacion = 14,
        ErrorPeriodo = 15,
        ErrorRegistroHoras = 16,
        ErrorCliente = 17,
        ErrorAutorizacion = 18,
        ErrorPostulante = 19,
        ErrorMedico = 20,
        ErrorReceptor = 21,
        ErrorBSAnalisis = 22,
        ErrorAlmacenHemo = 23,
        ErrorHemocomponente = 24,
        ErrorInstitucion = 25,
        ErrorTipoEliminacionH = 25,
        ErrorLoteCandidato = 26,
        ErrorLoteDonante = 27,
        ErrorLoteTemporal = 28
    }
    [Serializable]
    public class ClinicaException : Exception
    {
        /// <summary>
        /// Obtiene o establece el id del ExceptionIds lanzado
        /// </summary>
        public ExceptionIds Id { get; set; }

        /// <summary>
        /// Obtiene o establece el arreglo de datos adicionales que se pueden agregar al detalle de la excepción
        /// </summary>
        public object[] Datos { get; set; }

        /// <summary>
        /// Constructor de la clase
        /// </summary>
        public ClinicaException() { }

        /// <summary>
        /// Constructor de la clase
        /// </summary>
        /// <param name="id">Tipo de excepción</param>
        /// <param name="message">Mensaje informativo de la excepción</param>
        /// <param name="datos">Datos adicionales de la excepción</param>
        public ClinicaException(ExceptionIds id, string message, object[] datos) : this(id, message, datos, null) { }

        /// <summary>
        /// Constructor de la clase
        /// </summary>
        /// <param name="id">Tipo de excepción</param>
        /// <param name="message">Mensaje informativo de la excepción</param>
        /// <param name="datos">Datos adicionales de la excepción</param>
        /// <param name="inner">Excepción base generada</param>
        public ClinicaException(ExceptionIds id, string message, object[] datos, Exception inner)
            : base(message, inner)
        {
            Id = id;
            Datos = datos;
        }

        /// <summary>
        /// Constructor de la clase
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        protected ClinicaException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }
}
