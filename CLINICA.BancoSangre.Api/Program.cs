using System;
using System.Configuration;
using System.Diagnostics;

namespace CLINICA.BancoSangre.Api
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {

                Process[] procesos = Process.GetProcesses();
                //var existeProceso = false;
                var nombreProceso = ConfigurationManager.AppSettings["NombreProceso"];

                var resultado = System.Diagnostics.Process.GetProcessesByName(nombreProceso);
                foreach (var item in resultado)
                {
                    item.Kill();
                }

                //foreach (System.Diagnostics.Process proceso in procesos)
                //{

                //    if (proceso.ProcessName.Contains(nombreProceso))
                //        existeProceso = true;
                //}

                //if (!existeProceso)
                //{
                    //
                    var rutaProceso = ConfigurationManager.AppSettings["RutaProceso"] + nombreProceso + ".exe";
                    Process pStart = new Process();
                    ProcessStartInfo pStartInfo = new ProcessStartInfo(rutaProceso);
                    pStart.StartInfo = pStartInfo;
                    pStart.StartInfo.WindowStyle = ProcessWindowStyle.Minimized;
                    pStart.Start();

                //}
            }
            catch (Exception ex)
            {
                //LogUtility.LogMessage("No se pudo iniciar el proceso. Error: " +ex.Message, TipoServicio.ProcesoTodos);
            }
        }
    }
}
