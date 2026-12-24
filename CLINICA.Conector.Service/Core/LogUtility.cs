using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Diagnostics;


namespace CLINICA.Conector.Service
{
    public class LogUtility
    {
        private static object @lock = new object();
        private static System.Threading.Mutex mute = new System.Threading.Mutex();

        private static string ObtenerCarpetaLog(TipoServicio tipoServicio)
        {
             
            return SettingsServicio.RutaCarpetaLogGeneral;

        }

        /// <summary>
        /// Registrar un mensaje en el log del servicio
        /// </summary>
        /// <param name="mensaje">Mensaje a registrar</param>
        /// <param name="ruta">Ruta del fichero de log</param>
        public static void LogMessage(string mensaje, TipoServicio tipoServicio)
        {
            var _RutaLog = ObtenerCarpetaLog(tipoServicio);

            string formato = "Fecha registro: {0} - Mensaje: {1}";
            try
            {
                mute.WaitOne();
                lock ((@lock))
                {
                    string archivoLog = string.Format("Service_{0}{1}{2}.txt", System.DateTime.Now.Year.ToString(), System.DateTime.Now.Month.ToString("00"), System.DateTime.Now.Day.ToString("00"));
                    string rutaArchivo = string.Concat(_RutaLog, archivoLog);

                    using (StreamWriter sw = new StreamWriter(rutaArchivo, true))
                    {
                        sw.WriteLine(string.Format(formato, DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), mensaje));
                        sw.WriteLine();
                        sw.Flush();
                        sw.Close();
                    }
                }

                mute.ReleaseMutex();
            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// Registrar una excepción en el log del servicio
        /// </summary>
        /// <param name="excepcion">Excepcion que se ha registrado en el servicio</param>        
        /// <param name="ruta">Ruta del fichero de log</param>
        public static void LogException(Exception excepcion, TipoServicio tipoServicio)
        {
            try
            {
                var _RutaLog = ObtenerCarpetaLog(tipoServicio);

                mute.WaitOne();
                lock ((@lock))
                {
                    string archivoLog = string.Format("Service_{0}{1}{2}.txt", System.DateTime.Now.Year.ToString(), System.DateTime.Now.Month.ToString("00"), System.DateTime.Now.Day.ToString("00"));
                    string rutaArchivo = string.Concat(_RutaLog, archivoLog);
                    FormatoMensaje mensajeError = new FormatoMensaje();

                    mensajeError.Titulo = string.Format("Ha surgido un error en el servicio");
                    mensajeError.Detalle = excepcion.Message;
                    mensajeError.Acciones = "Revisar el log de la aplicación.";
                    mensajeError.AgregarDatoAdicional("Fecha y hora del error", DateTime.Now.ToString("dd MMM HH:mm:ss"));
                    AgregarInformacionException(mensajeError, excepcion);
                    AgregarInformacionProceso(mensajeError);

                    using (StreamWriter sw = new StreamWriter(rutaArchivo, true))
                    {
                        sw.WriteLine(mensajeError.ToString());
                        sw.WriteLine();
                        sw.Flush();
                        sw.Close();
                    }
                }

                mute.ReleaseMutex();

            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// Agregar información del proceso al mensaje a registrar en el log.
        /// </summary>
        /// <param name="mensajeError">Mensaje de error que se esta procesando</param>
        private static void AgregarInformacionProceso(FormatoMensaje mensajeError)
        {
            mensajeError.AgregarDatoAdicional("Process Information.Process ID", System.Diagnostics.Process.GetCurrentProcess().Id.ToString());
            mensajeError.AgregarDatoAdicional("Process Information.Process Name", Process.GetCurrentProcess().ProcessName.ToString());
            mensajeError.AgregarDatoAdicional("Process Information.Account Name", System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString());

            mensajeError.AgregarDatoAdicional("Thread Information.Thread ID", System.Threading.Thread.CurrentThread.ManagedThreadId.ToString());
            mensajeError.AgregarDatoAdicional("Thread Information.Thread account name", System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString());
        }

        /// <summary>
        /// Agregar información de la excepción en el mensaje a registrar en el log.
        /// </summary>
        /// <param name="mensajeError">Mensaje de error que se esta procesando</param>
        /// <param name="excepcion">Excepcion que se ha generado</param>
        private static void AgregarInformacionException(FormatoMensaje mensajeError, Exception excepcion)
        {
            int contExcepcionInterna = 0;
            Exception excepcionInterna = default(Exception);
            string tituloExcepcionInterna = null;

            mensajeError.AgregarDatoAdicional("Exception.Type", excepcion.GetType().Name.ToString());
            mensajeError.AgregarDatoAdicional("Exception.Message", excepcion.Message);
            mensajeError.AgregarDatoAdicional("Exception.StackTrace", excepcion.StackTrace);
            mensajeError.AgregarDatoAdicional("Exception.Source", excepcion.Source);
            mensajeError.AgregarDatoAdicional("Exception.TargetSite", excepcion.TargetSite.Name);
            mensajeError.AgregarDatoAdicional("Exception.Date", DateTime.Now.Date.ToString("dd-MM-yyyy"));

            excepcionInterna = excepcion.InnerException;
            while (excepcionInterna != null)
            {
                contExcepcionInterna += 1;

                tituloExcepcionInterna = string.Format("Exception.InnerException{0}", contExcepcionInterna);

                mensajeError.AgregarDatoAdicional(tituloExcepcionInterna + ".Type", excepcion.InnerException.GetType().Name);
                mensajeError.AgregarDatoAdicional(tituloExcepcionInterna + ".Message", excepcion.InnerException.Message.ToString());
                mensajeError.AgregarDatoAdicional(tituloExcepcionInterna + ".StackTrace", excepcion.InnerException.StackTrace);
                mensajeError.AgregarDatoAdicional(tituloExcepcionInterna + ".Source", excepcion.InnerException.Source);
                mensajeError.AgregarDatoAdicional(tituloExcepcionInterna + ".TargetSite", excepcion.InnerException.TargetSite.Name);
                mensajeError.AgregarDatoAdicional(tituloExcepcionInterna + ".Date", DateTime.Now.Date.ToString("dd-MM-yyyy"));

                excepcionInterna = excepcionInterna.InnerException;
            }
        }
    }
}
